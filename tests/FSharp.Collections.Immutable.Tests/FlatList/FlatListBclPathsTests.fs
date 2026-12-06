namespace FSharp.Collections.Immutable.Tests

open System
open System.Collections.Generic
open System.Diagnostics
open System.Reflection
open System.Runtime.CompilerServices
open System.Runtime.ExceptionServices
open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// A check of `FlatList` against FSharp.Core for one element type: the generator of the elements and the length of the
/// arrays. The method is generic, so that one body runs for every type, with the element type unknown at compile time.
type private IElementCheck =
    abstract Run<'T when 'T : comparison> : next : (Random -> 'T) * length : int -> unit

/// A check that needs the equality of the element type alone: `obj` and `Nullable<float>` have no order in F#.
type private IEqualityCheck =
    abstract Run<'T when 'T : equality> : next : (Random -> 'T) * length : int -> unit

/// An enumeration of bytes, which the runtime searches as the bytes that it holds.
type private ByteEnum =
    | Low = 0uy
    | Middle = 127uy
    | High = 255uy

/// An enumeration of 16-bit integers: the one size of an enumeration that no other row has.
type private Int16Enum =
    | Min = -32768s
    | Zero = 0s
    | Max = 32767s

/// An enumeration of characters, which F# can declare. The other values come from the generator of the rows.
type private CharEnum =
    | Letter = 'a'
    | Nul = '\u0000'

/// An enumeration of 64-bit integers, whose values are not the names that it declares.
type private LongEnum =
    | Negative = -1L
    | Zero = 0L
    | Huge = 4611686018427387904L

/// An element with a floating-point field: F# finds `nan` unequal to every value, where the default equality of the BCL
/// finds it equal to itself.
type private Measured = { Value : float; Label : string }

/// A union with a floating-point case: F# finds a `nan` inside it unequal to every value.
type private Reading =
    | Measure of float
    | Count of int
    | Missing

/// A class that is not sealed, whose `IEquatable` implementation differs from its `Object.Equals`: F# calls
/// `Object.Equals` for such a type, and the default comparer of the BCL calls the `IEquatable` implementation.
type private ParityClass (value : int) =
    member _.Value = value

    override _.Equals (other : obj | null) =
        match other with
        | :? ParityClass as other -> other.Value % 2 = value % 2
        | _ -> false

    override _.GetHashCode () = value % 2

    interface IEquatable<ParityClass> with
        member _.Equals (other : ParityClass | null) =
            match other with
            | null -> false
            | other -> other.Value = value

/// An element that is ordered by its key alone: two elements with the same key are told apart by their tags, so the
/// order of the tied elements in a result tells which sorting algorithm ran.
[<CustomComparison; CustomEquality>]
type private Keyed = {
    Key : int
    Tag : int
} with

    override this.Equals (other : obj | null) =
        match other with
        | :? Keyed as other -> this.Key = other.Key
        | _ -> false

    override this.GetHashCode () = this.Key

    override this.ToString () = $"%d{this.Key}/%d{this.Tag}"

    interface IComparable with
        member this.CompareTo (other : obj | null) =
            match other with
            | :? Keyed as other -> compare this.Key other.Key
            | _ -> invalidArg (nameof other) "A Keyed is expected"

/// An element whose comparison and equality always throw, to tell where the exception of a comparison ends up.
[<CustomComparison; CustomEquality>]
type private Faulty = {
    Id : int
} with

    override this.Equals (_ : obj | null) : bool = raise (KeyNotFoundException "equality")

    override this.GetHashCode () = this.Id

    interface IComparable with
        member this.CompareTo (_ : obj | null) : int = raise (KeyNotFoundException "comparison")

/// An element that is smaller than every element that it is compared with, itself included: the sort of the BCL finds
/// that the comparison is inconsistent.
[<CustomComparison; CustomEquality>]
type private Inconsistent = {
    Id : int
} with

    override this.Equals (other : obj | null) =
        match other with
        | :? Inconsistent as other -> this.Id = other.Id
        | _ -> false

    override this.GetHashCode () = this.Id

    interface IComparable with
        member this.CompareTo (_ : obj | null) : int = -1

module private Checks =

    // The characters that a comparison of a culture composes or ignores, written as numbers: the formatter of the sources
    // turns an escape into the character itself, and several of them cannot be seen in a source file.
    let eAcute = string (char 0x00E9)
    let combiningAcute = string (char 0x0301)
    let softHyphen = string (char 0x00AD)
    let zeroWidthSpace = string (char 0x200B)
    let nul = string (char 0)

    /// Tells whether two elements are the same value, without boxing them. Floating-point numbers are compared by their
    /// bits and decimals by their scale as well, where `Equals` finds `nan` equal to `nan` and `0.0` equal to `-0.0`, and
    /// does not tell `1.0m` from `1.00m`. The elements of a key that tie are told apart by their tags.
    let same<'T> (expected : 'T) (actual : 'T) : bool =
        let mutable left = expected
        let mutable right = actual

        if Type.(=) (typeof<'T>, typeof<float>) then
            BitConverter.DoubleToInt64Bits (Unsafe.As<'T, float> &left) =
                BitConverter.DoubleToInt64Bits (Unsafe.As<'T, float> &right)
        elif Type.(=) (typeof<'T>, typeof<float32>) then
            BitConverter.SingleToInt32Bits (Unsafe.As<'T, float32> &left) =
                BitConverter.SingleToInt32Bits (Unsafe.As<'T, float32> &right)
        elif Type.(=) (typeof<'T>, typeof<decimal>) then
            let first = Unsafe.As<'T, decimal> &left
            let second = Unsafe.As<'T, decimal> &right
            first = second && first.Scale = second.Scale
        elif Type.(=) (typeof<'T>, typeof<Keyed>) then
            let first = Unsafe.As<'T, Keyed> &left
            let second = Unsafe.As<'T, Keyed> &right
            first.Key = second.Key && first.Tag = second.Tag
        else
            EqualityComparer<'T>.Default.Equals(expected, actual)

    /// A search that compares the elements through the generic equality, as `FlatList.contains` did before it searched with
    /// the BCL. `Array.contains` is inline, and a generic function does not specialize it, so that the call must not be
    /// inlined into a caller that knows the type either.
    [<MethodImpl(MethodImplOptions.NoInlining)>]
    let genericContains<'T when 'T : equality> (value : 'T) (items : 'T array) = Array.contains value items

    /// The shortest time in seconds that an action takes in a number of runs, after one run that compiles the code.
    let bestTime (runs : int) (action : unit -> bool) : float =
        action () |> ignore
        let mutable best = Int64.MaxValue

        for _ in 1..runs do
            let started = Stopwatch.GetTimestamp ()
            action () |> ignore
            best <- min best (Stopwatch.GetTimestamp () - started)

        float best / float Stopwatch.Frequency

    /// How many times faster `FlatList.contains` is than the generic equality in a search that finds nothing in an array
    /// of a million elements: the search reads each element.
    let searchSpeedup (items : 'T array) (absent : 'T) =
        let list = FlatList.ofArray items
        Assert.IsFalse (FlatList.contains absent list, "FlatList.contains must not find the absent element")
        Assert.IsFalse (genericContains absent items, "The generic search must not find the absent element")
        let flatList = bestTime 7 (fun () -> FlatList.contains absent list)
        let generic = bestTime 7 (fun () -> genericContains absent items)
        generic / flatList

    /// Shows an element for the message of a failure. A floating-point number is shown with its bits, because two nans of
    /// different bits print alike.
    let describe (value : 'T) =
        match box value with
        | :? float as number -> $"%s{string number} (bits %X{BitConverter.DoubleToInt64Bits number})"
        | :? float32 as number -> $"%s{string number} (bits %X{BitConverter.SingleToInt32Bits number})"
        | _ -> $"%A{value}"

    /// Asserts that two elements are the same value, as `same` tells, with a message that shows both.
    let assertSame (expected : 'T) (actual : 'T) (message : string) =
        if not (same expected actual) then
            Assert.Fail $"%s{message}: expected <%s{describe expected}>, but was <%s{describe actual}>"

    /// Asserts that two arrays have the same elements in the same order. The comparison runs for every element and the
    /// message is built for the one that differs only: the arrays of the calls of a projection have thousands of elements.
    let assertSameArrays (expected : 'T array) (actual : 'T array) (message : string) =
        Assert.HasCount (expected.Length, actual, $"%s{message}: the length")

        for index in 0 .. expected.Length - 1 do
            if not (same expected[index] actual[index]) then
                assertSame expected[index] actual[index] $"%s{message}: the element at %d{index}"

    /// The positions around both ends of an array of a length: the elements next to the edges of the vector widths and
    /// of the tail, where the search of the BCL changes its way.
    let edgePositions (length : int) = seq {
        yield! seq { 0 .. min 70 length - 1 }
        yield! seq { max 71 (length - 70) .. length - 1 }
    }

    /// The values that `contains` is asked for: every element, so that the search is asked for every position of every
    /// array, and fresh values, which are mostly absent.
    let probes (random : Random) (next : Random -> 'T) (source : 'T array) =
        seq {
            yield! source
            yield! Seq.init 12 (fun _ -> next random)
        }
        |> Seq.toArray

    /// Tells whether the element type is one of the integer types, whose greatest and smallest element the BCL may find:
    /// the arrays with one element that differs from the others, which `outliers` builds, matter for these types alone.
    let isIntegerExtreme<'T> () =
        [|
            typeof<sbyte>
            typeof<byte>
            typeof<int16>
            typeof<uint16>
            typeof<int>
            typeof<uint32>
            typeof<int64>
            typeof<uint64>
            typeof<nativeint>
            typeof<unativeint>
        |]
        |> Array.exists (fun candidate -> Type.(=) (candidate, typeof<'T>))

    /// The arrays that hold one element that differs from all the others, at the positions around the edges: the
    /// greatest element among the smallest ones, and the smallest among the greatest ones.
    let outliers (source : 'T array) =
        let low = Array.min source
        let high = Array.max source

        seq {
            for position in edgePositions source.Length do
                let greatest = Array.create source.Length low
                greatest[position] <- high
                let smallest = Array.create source.Length high
                smallest[position] <- low
                struct (greatest, smallest)
        }

    /// Asserts that `contains`, `max` and `min` give what the FSharp.Core functions give, at a type that is known here:
    /// the calls are compiled for it, and the compiler selects the code of the element type.
    let inline agree (source : 'T array) (absent : 'T) =
        let list = FlatList.ofArray source
        let name = typeof<'T>.Name

        Assert.AreEqual<bool>(
            Array.contains absent source,
            FlatList.contains absent list,
            $"FlatList.contains must not find a value that is absent in %s{name}, length %d{source.Length}"
        )

        for item in source do
            Assert.IsTrue (
                FlatList.contains item list,
                $"FlatList.contains must find an element of %s{name}, length %d{source.Length}"
            )

        if source.Length > 0 then
            assertSame
                (Array.max source)
                (FlatList.max list)
                $"FlatList.max must return what Array.max returns in %s{name}, length %d{source.Length}"

            assertSame
                (Array.min source)
                (FlatList.min list)
                $"FlatList.min must return what Array.min returns in %s{name}, length %d{source.Length}"

    let contains = {
        new IElementCheck with
            member _.Run<'T when 'T : comparison> (next : Random -> 'T, length : int) =
                let random = Random (length * 7919 + 1)

                for _ in 1..3 do
                    let source = Array.init length (fun _ -> next random)
                    let list = FlatList.ofArray source

                    for probe in probes random next source do
                        Assert.AreEqual<bool>(
                            Array.contains probe source,
                            FlatList.contains probe list,
                            $"FlatList.contains must find what Array.contains finds in %s{typeof<'T>.Name}, length %d{length}"
                        )
    }

    /// The check of `contains` for the element types that have equality and no order.
    let containsEquality = {
        new IEqualityCheck with
            member _.Run<'T when 'T : equality> (next : Random -> 'T, length : int) =
                let random = Random (length * 7919 + 9)

                for _ in 1..3 do
                    let source = Array.init length (fun _ -> next random)
                    let list = FlatList.ofArray source

                    for probe in probes random next source do
                        Assert.AreEqual<bool>(
                            Array.contains probe source,
                            FlatList.contains probe list,
                            $"FlatList.contains must find what Array.contains finds in %s{typeof<'T>.Name}, length %d{length}"
                        )
    }

    /// Asserts that `contains` finds the one element that differs from all the others wherever it sits: a search that
    /// skips a stretch of a long array finds no element in it, and the elements of a small domain are all in the first
    /// and the last positions, where the other rows look.
    let needles = {
        new IElementCheck with
            member _.Run<'T when 'T : comparison> (next : Random -> 'T, length : int) =
                let random = Random (length * 7919 + 10)
                let filler = next random

                match
                    Seq.init 200 (fun _ -> next random)
                    |> Seq.tryFind (fun candidate -> candidate <> filler)
                with
                | None -> ()
                | Some needle ->
                    for position in 0 .. length - 1 do
                        let source = Array.create length filler
                        source[position] <- needle

                        Assert.AreEqual<bool>(
                            Array.contains needle source,
                            FlatList.contains needle (FlatList.ofArray source),
                            $"FlatList.contains must find the one element that differs in %s{typeof<'T>.Name}, length %d{length}, position %d{position}"
                        )
    }

    /// Asserts that `max` (`isMax`) or `min` returns what the FSharp.Core function returns, and throws what it throws for
    /// an empty flat list.
    let extreme (isMax : bool) = {
        new IElementCheck with
            member _.Run<'T when 'T : comparison> (next : Random -> 'T, length : int) =
                let name = if isMax then "max" else "min"
                let random = Random (length * 7919 + (if isMax then 2 else 3))
                let expected (items : 'T array) = if isMax then Array.max items else Array.min items
                let actual (items : FlatList<'T>) = if isMax then FlatList.max items else FlatList.min items

                if length = 0 then
                    ExceptionAssert.Same (
                        id,
                        (fun () -> expected Array.empty<'T> |> ignore),
                        (fun () -> actual FlatList.empty<'T> |> ignore),
                        $"FlatList.%s{name} of an empty %s{typeof<'T>.Name} flat list must throw as Array.%s{name} does"
                    )
                else
                    let message =
                        $"FlatList.%s{name} must return what Array.%s{name} returns in %s{typeof<'T>.Name}, length %d{length}"

                    for _ in 1..4 do
                        let source = Array.init length (fun _ -> next random)
                        assertSame (expected source) (actual (FlatList.ofArray source)) message

                        if isIntegerExtreme<'T>() then
                            for struct (greatest, smallest) in outliers source do
                                let outlier = if isMax then greatest else smallest
                                assertSame (expected outlier) (actual (FlatList.ofArray outlier)) message
    }

    let maxOf = extreme true

    let minOf = extreme false

    /// Asserts that `maxBy` and `minBy` return what the FSharp.Core functions return for the elements as their own keys,
    /// and that the projection runs for the same elements in the same order.
    let selectedBy = {
        new IElementCheck with
            member _.Run<'T when 'T : comparison> (next : Random -> 'T, length : int) =
                let random = Random (length * 7919 + 4)
                let source = Array.init length (fun _ -> next random)
                let list = FlatList.ofArray source
                let name = typeof<'T>.Name

                if length = 0 then
                    ExceptionAssert.Same (
                        id,
                        (fun () -> Array.maxBy id Array.empty<'T> |> ignore),
                        (fun () -> FlatList.maxBy id FlatList.empty<'T> |> ignore),
                        $"FlatList.maxBy of an empty %s{name} flat list must throw as Array.maxBy does"
                    )

                    ExceptionAssert.Same (
                        id,
                        (fun () -> Array.minBy id Array.empty<'T> |> ignore),
                        (fun () -> FlatList.minBy id FlatList.empty<'T> |> ignore),
                        $"FlatList.minBy of an empty %s{name} flat list must throw as Array.minBy does"
                    )
                else
                    let recorded (selector : ('T -> 'T) -> 'T) =
                        let calls = ResizeArray<'T>()

                        let result =
                            selector (fun item ->
                                calls.Add item
                                item
                            )

                        struct (result, calls.ToArray ())

                    let struct (expectedMax, expectedMaxCalls) = recorded (fun projection -> Array.maxBy projection source)
                    let struct (actualMax, actualMaxCalls) = recorded (fun projection -> FlatList.maxBy projection list)

                    assertSame
                        expectedMax
                        actualMax
                        $"FlatList.maxBy must return what Array.maxBy returns in %s{name}, length %d{length}"

                    assertSameArrays
                        expectedMaxCalls
                        actualMaxCalls
                        $"FlatList.maxBy must project the elements as Array.maxBy does in %s{name}, length %d{length}"

                    let struct (expectedMin, expectedMinCalls) = recorded (fun projection -> Array.minBy projection source)
                    let struct (actualMin, actualMinCalls) = recorded (fun projection -> FlatList.minBy projection list)

                    assertSame
                        expectedMin
                        actualMin
                        $"FlatList.minBy must return what Array.minBy returns in %s{name}, length %d{length}"

                    assertSameArrays
                        expectedMinCalls
                        actualMinCalls
                        $"FlatList.minBy must project the elements as Array.minBy does in %s{name}, length %d{length}"
    }

    /// Asserts that `Parallel.max`, `min`, `maxBy` and `minBy` return what the `Array.Parallel` functions return.
    let parallelExtremes = {
        new IElementCheck with
            member _.Run<'T when 'T : comparison> (next : Random -> 'T, length : int) =
                let random = Random (length * 7919 + 8)
                let source = Array.init length (fun _ -> next random)
                let list = FlatList.ofArray source
                let name = typeof<'T>.Name

                if length = 0 then
                    ExceptionAssert.Same (
                        id,
                        (fun () -> Array.Parallel.max Array.empty<'T> |> ignore),
                        (fun () -> FlatList.Parallel.max FlatList.empty<'T> |> ignore),
                        $"FlatList.Parallel.max of an empty %s{name} flat list must throw as Array.Parallel.max does"
                    )

                    ExceptionAssert.Same (
                        id,
                        (fun () -> Array.Parallel.minBy id Array.empty<'T> |> ignore),
                        (fun () -> FlatList.Parallel.minBy id FlatList.empty<'T> |> ignore),
                        $"FlatList.Parallel.minBy of an empty %s{name} flat list must throw as Array.Parallel.minBy does"
                    )
                else
                    assertSame
                        (Array.Parallel.max source)
                        (FlatList.Parallel.max list)
                        $"FlatList.Parallel.max must return what Array.Parallel.max returns in %s{name}, length %d{length}"

                    assertSame
                        (Array.Parallel.min source)
                        (FlatList.Parallel.min list)
                        $"FlatList.Parallel.min must return what Array.Parallel.min returns in %s{name}, length %d{length}"

                    assertSame
                        (Array.Parallel.maxBy id source)
                        (FlatList.Parallel.maxBy id list)
                        $"FlatList.Parallel.maxBy must return what Array.Parallel.maxBy returns in %s{name}, length %d{length}"

                    assertSame
                        (Array.Parallel.minBy id source)
                        (FlatList.Parallel.minBy id list)
                        $"FlatList.Parallel.minBy must return what Array.Parallel.minBy returns in %s{name}, length %d{length}"
    }

    /// Asserts that `sortDescending` returns what `Array.sortDescending` returns, and leaves its input as it was.
    let sortedDescending = {
        new IElementCheck with
            member _.Run<'T when 'T : comparison> (next : Random -> 'T, length : int) =
                let random = Random (length * 7919 + 6)

                for _ in 1..4 do
                    let source = Array.init length (fun _ -> next random)
                    let copy = Array.copy source
                    let list = FlatList.ofArray source

                    assertSameArrays
                        (Array.sortDescending source)
                        (FlatList.toArray (FlatList.sortDescending list))
                        $"FlatList.sortDescending must return what Array.sortDescending returns in %s{typeof<'T>.Name}, length %d{length}"

                    assertSameArrays
                        copy
                        (FlatList.toArray list)
                        $"FlatList.sortDescending must not change its input in %s{typeof<'T>.Name}, length %d{length}"
    }

    /// Asserts that `sortByDescending` returns what `Array.sortByDescending` returns for the elements as their own keys,
    /// calls the projection for the same elements in the same order, and leaves its input as it was.
    let sortedByDescending = {
        new IElementCheck with
            member _.Run<'T when 'T : comparison> (next : Random -> 'T, length : int) =
                let random = Random (length * 7919 + 7)

                for _ in 1..4 do
                    let source = Array.init length (fun _ -> next random)
                    let copy = Array.copy source
                    let list = FlatList.ofArray source
                    let expectedCalls = ResizeArray<'T>()
                    let actualCalls = ResizeArray<'T>()

                    let expected =
                        Array.sortByDescending
                            (fun item ->
                                expectedCalls.Add item
                                item
                            )
                            source

                    let actual =
                        FlatList.sortByDescending
                            (fun item ->
                                actualCalls.Add item
                                item
                            )
                            list

                    let name = typeof<'T>.Name

                    assertSameArrays
                        expected
                        (FlatList.toArray actual)
                        $"FlatList.sortByDescending must return what Array.sortByDescending returns in %s{name}, length %d{length}"

                    assertSameArrays
                        (expectedCalls.ToArray ())
                        (actualCalls.ToArray ())
                        $"FlatList.sortByDescending must project the elements as Array.sortByDescending does in %s{name}, length %d{length}"

                    assertSameArrays
                        copy
                        (FlatList.toArray list)
                        $"FlatList.sortByDescending must not change its input in %s{name}, length %d{length}"
    }

    /// Asserts that a default flat list is rejected, as a null array is, by the functions of the module.
    let rejectsDefault = {
        new IElementCheck with
            member _.Run<'T when 'T : comparison> (next : Random -> 'T, _ : int) =
                let rejected = Unchecked.defaultof<FlatList<'T>>
                let value = next (Random 7)

                FlatListAssert.RejectsNull ("FlatList.contains", "array", fun () -> FlatList.contains value rejected |> ignore)
                FlatListAssert.RejectsNull ("FlatList.max", "array", fun () -> FlatList.max rejected |> ignore)
                FlatListAssert.RejectsNull ("FlatList.min", "array", fun () -> FlatList.min rejected |> ignore)
                FlatListAssert.RejectsNull ("FlatList.maxBy", "array", fun () -> FlatList.maxBy id rejected |> ignore)
                FlatListAssert.RejectsNull ("FlatList.minBy", "array", fun () -> FlatList.minBy id rejected |> ignore)

                FlatListAssert.RejectsNull (
                    "FlatList.sortDescending",
                    "array",
                    fun () -> FlatList.sortDescending rejected |> ignore
                )

                FlatListAssert.RejectsNull (
                    "FlatList.sortByDescending",
                    "array",
                    fun () -> FlatList.sortByDescending id rejected |> ignore
                )
    }

    /// Asserts that a default flat list is rejected, as a null array is, by the functions of the `Parallel` module.
    let rejectsDefaultParallel = {
        new IElementCheck with
            member _.Run<'T when 'T : comparison> (_ : Random -> 'T, _ : int) =
                let rejected = Unchecked.defaultof<FlatList<'T>>

                FlatListAssert.RejectsNull ("FlatList.Parallel.max", "array", fun () -> FlatList.Parallel.max rejected |> ignore)
                FlatListAssert.RejectsNull ("FlatList.Parallel.min", "array", fun () -> FlatList.Parallel.min rejected |> ignore)

                FlatListAssert.RejectsNull (
                    "FlatList.Parallel.maxBy",
                    "array",
                    fun () -> FlatList.Parallel.maxBy id rejected |> ignore
                )

                FlatListAssert.RejectsNull (
                    "FlatList.Parallel.minBy",
                    "array",
                    fun () -> FlatList.Parallel.minBy id rejected |> ignore
                )
    }

    /// The lengths of the arrays: around the width of a vector register of 16, 32 and 64 bytes for the element sizes, and
    /// around the number of bytes from which the BCL finds the greatest and the smallest element.
    let lengths = [|
        0
        1
        2
        3
        4
        5
        7
        8
        9
        15
        16
        17
        31
        32
        33
        63
        64
        65
        127
        128
        129
        255
        256
        257
        511
        512
        513
        1000
        1023
        1024
        1025
    |]

    /// The element types, by the names that the rows show: the integer types, `char`, `bool` and the enumerations, which
    /// the BCL searches as the bits that they hold, the types of the BCL whose equality is the equality of F#, the
    /// floating-point types, which the BCL searches except for a nan, then the types that keep the code of FSharp.Core.
    let elementTypes = [|
        "sbyte"
        "byte"
        "int16"
        "uint16"
        "int32"
        "uint32"
        "int64"
        "uint64"
        "nativeint"
        "unativeint"
        "char"
        "bool"
        "DayOfWeek"
        "ByteEnum"
        "LongEnum"
        "decimal"
        "string"
        "DateTime"
        "DateTimeOffset"
        "TimeSpan"
        "Guid"
        "DateOnly"
        "TimeOnly"
        "float"
        "float32"
        "int array"
        "int voption"
        "struct (int * float)"
        "record with a float"
        "keyed record"
    |]

    /// Runs a check for the element type with the given name.
    let withElements (name : string) (length : int) (check : IElementCheck) =
        let run (next : Random -> 'T) = check.Run (next, length)

        let edgesOr (edges : 'T array) (other : Random -> 'T) =
            fun (random : Random) ->
                if random.Next 6 = 0 then
                    edges[random.Next edges.Length]
                else
                    other random

        match name with
        | "sbyte" ->
            run (edgesOr [| SByte.MinValue; SByte.MaxValue; 0y; -1y; 1y |] (fun random -> sbyte (random.Next (-128, 128))))
        | "byte" -> run (edgesOr [| Byte.MinValue; Byte.MaxValue; 1uy |] (fun random -> byte (random.Next 256)))
        | "int16" ->
            run (edgesOr [| Int16.MinValue; Int16.MaxValue; 0s; -1s; 1s |] (fun random -> int16 (random.Next (-32768, 32768))))
        | "uint16" -> run (edgesOr [| UInt16.MaxValue; 0us; 1us; 32768us |] (fun random -> uint16 (random.Next 65536)))
        | "int32" ->
            run (
                edgesOr
                    [| Int32.MinValue; Int32.MaxValue; 0; -1; 1 |]
                    (fun random -> random.Next (Int32.MinValue, Int32.MaxValue))
            )
        | "uint32" ->
            run (edgesOr [| UInt32.MaxValue; 0u; 1u; 2147483648u |] (fun random -> uint32 (random.NextInt64 (0L, 4294967296L))))
        | "int64" ->
            run (
                edgesOr
                    [| Int64.MinValue; Int64.MaxValue; 0L; -1L; 1L |]
                    (fun random -> random.NextInt64 (Int64.MinValue, Int64.MaxValue))
            )
        | "uint64" ->
            run (
                edgesOr
                    [| UInt64.MaxValue; 0UL; 1UL; 9223372036854775808UL |]
                    (fun random -> uint64 (random.NextInt64 ()) * 2UL + uint64 (random.Next 2))
            )
        | "nativeint" ->
            run (edgesOr [| 0n; -1n; 1n |] (fun random -> nativeint (random.NextInt64 (Int64.MinValue, Int64.MaxValue))))
        | "unativeint" ->
            run (edgesOr [| 0un; 1un |] (fun random -> unativeint (uint64 (random.NextInt64 ()) * 2UL + uint64 (random.Next 2))))
        | "char" ->
            run (
                edgesOr [| Char.MinValue; Char.MaxValue; '\uD800'; '\uDFFF'; 'a'; 'B' |] (fun random -> char (random.Next 65536))
            )
        | "bool" -> run (fun random -> random.Next 2 = 0)
        | "DayOfWeek" -> run (fun random -> enum<DayOfWeek>(random.Next 7))
        | "ByteEnum" ->
            run (
                edgesOr
                    [| ByteEnum.Low; ByteEnum.Middle; ByteEnum.High |]
                    (fun random -> LanguagePrimitives.EnumOfValue<byte, ByteEnum>(byte (random.Next 256)))
            )
        | "LongEnum" ->
            run (
                edgesOr
                    [| LongEnum.Negative; LongEnum.Zero; LongEnum.Huge |]
                    (fun random ->
                        LanguagePrimitives.EnumOfValue<int64, LongEnum>(random.NextInt64 (Int64.MinValue, Int64.MaxValue))
                    )
            )
        | "float" ->
            run (
                edgesOr
                    [| nan; infinity; -infinity; 0.0; -0.0; Double.MaxValue; Double.Epsilon; 1.0 |]
                    (fun random -> random.NextDouble () * 200.0 - 100.0)
            )
        | "float32" ->
            run (
                edgesOr
                    [| Single.NaN; Single.PositiveInfinity; 0.0f; -0.0f; Single.MaxValue; 1.0f |]
                    (fun random -> float32 (random.NextDouble () * 200.0 - 100.0))
            )
        | "decimal" ->
            run (edgesOr [| 0m; 1.0m; 1.00m; -1m; Decimal.MaxValue |] (fun random -> decimal (random.Next (-1000, 1000)) / 7m))
        | "string" ->
            // "B" is before "a" in the ordinal order and after it in the order of a culture. The pool also holds strings that
            // a comparison of a culture finds equal to another one of the pool, where the ordinal comparison does not: an e
            // with an acute accent and an e followed by a combining acute accent are one letter for it, and a soft hyphen is
            // nothing.
            run (
                edgesOr
                    [| Unchecked.defaultof<string>; ""; "a"; "B"; "Z"; "e"; eAcute; "e" + combiningAcute; softHyphen |]
                    (fun random -> String (Array.init (random.Next 4) (fun _ -> char (random.Next (97, 123)))))
            )
        | "DateTime" ->
            // Equal ticks of different kinds are one value
            run (
                edgesOr
                    [| DateTime.MinValue; DateTime.MaxValue |]
                    (fun random -> DateTime (int64 (random.Next 40) * TimeSpan.TicksPerHour, enum<DateTimeKind>(random.Next 3)))
            )
        | "DateTimeOffset" ->
            // The same instant at different offsets is one value
            run (fun random ->
                let instant =
                    DateTime (
                        TimeSpan.TicksPerDay * 366L
                        + int64 (random.Next 40) * TimeSpan.TicksPerHour,
                        DateTimeKind.Utc
                    )
                (DateTimeOffset instant).ToOffset(TimeSpan.FromHours (float (random.Next (-5, 6))))
            )
        | "TimeSpan" ->
            run (
                edgesOr
                    [| TimeSpan.MinValue; TimeSpan.MaxValue; TimeSpan.Zero |]
                    (fun random -> TimeSpan.FromTicks (int64 (random.Next (-5, 6))))
            )
        | "Guid" ->
            run (
                edgesOr
                    [| Guid.Empty |]
                    (fun random -> Guid (random.Next 3, 0s, 0s, 0uy, 0uy, 0uy, 0uy, 0uy, 0uy, 0uy, byte (random.Next 3)))
            )
        | "DateOnly" ->
            run (edgesOr [| DateOnly.MinValue; DateOnly.MaxValue |] (fun random -> DateOnly.FromDayNumber (random.Next 40)))
        | "TimeOnly" ->
            run (
                edgesOr
                    [| TimeOnly.MinValue; TimeOnly.MaxValue |]
                    (fun random -> TimeOnly (int64 (random.Next 40) * TimeSpan.TicksPerMinute))
            )
        | "int array" ->
            // F# equality of arrays is structural, and the default equality of the BCL is the identity of the array
            run (fun random -> Array.init (random.Next 3) (fun _ -> random.Next 3))
        | "int voption" ->
            run (fun random ->
                if random.Next 4 = 0 then
                    ValueNone
                else
                    ValueSome (random.Next 5)
            )
        | "struct (int * float)" ->
            run (fun random -> struct (random.Next 4, (if random.Next 5 = 0 then nan else float (random.Next 4))))
        | "record with a float" ->
            run (fun random -> {
                Value = (if random.Next 4 = 0 then nan else float (random.Next 4))
                Label = string (random.Next 3)
            })
        | "keyed record" ->
            // Few keys, so that the arrays have many elements that tie and are told apart by their tags
            run (fun random -> { Key = random.Next 4; Tag = random.Next 1000 })
        | _ -> invalidArg (nameof name) $"Unknown element type %s{name}"

    /// The element types of the rows of `contains` that have no order or whose order the other functions need not meet: the
    /// types that must keep the equality of F# although the BCL has a ready search, and the enumerations that F# can declare.
    let equalityElementTypes = [|
        "int16 enum"
        "char enum"
        "obj"
        "Nullable<float>"
        "float option"
        "float voption"
        "float array"
        "union with a float"
        "float list"
        "class with IEquatable different from Equals"
    |]

    /// Runs an equality check for the element type with the given name.
    let withEqualityElements (name : string) (length : int) (check : IEqualityCheck) =
        let run (next : Random -> 'T) = check.Run (next, length)
        let nanOrCount (random : Random) = if random.Next 4 = 0 then nan else float (random.Next 3)

        match name with
        | "int16 enum" ->
            run (fun random -> LanguagePrimitives.EnumOfValue<int16, Int16Enum>(int16 (random.Next (-32768, 32768))))
        | "char enum" -> run (fun random -> LanguagePrimitives.EnumOfValue<char, CharEnum>(char (random.Next 65536)))
        | "obj" ->
            // A boxed nan is unequal to every value for F#, and equal to itself for Object.Equals
            run (fun random ->
                match random.Next 7 with
                | 0 -> box nan
                | 1 -> box (float (random.Next 3))
                | 2 -> box (random.Next 3)
                | 3 -> box (string (random.Next 3))
                | 4 -> null
                | 5 -> box [| random.Next 3 |]
                | _ -> box (Nullable<float>(nanOrCount random))
            )
        | "Nullable<float>" ->
            run (fun random ->
                if random.Next 5 = 0 then
                    Nullable<float>()
                else
                    Nullable<float>(nanOrCount random)
            )
        | "float option" -> run (fun random -> if random.Next 5 = 0 then None else Some (nanOrCount random))
        | "float voption" ->
            run (fun random ->
                if random.Next 5 = 0 then
                    ValueNone
                else
                    ValueSome (nanOrCount random)
            )
        | "float array" -> run (fun random -> Array.init (random.Next 3) (fun _ -> nanOrCount random))
        | "union with a float" ->
            run (fun random ->
                match random.Next 4 with
                | 0 -> Measure nan
                | 1 -> Measure (float (random.Next 3))
                | 2 -> Count (random.Next 3)
                | _ -> Missing
            )
        | "float list" -> run (fun random -> List.init (random.Next 3) (fun _ -> nanOrCount random))
        | "class with IEquatable different from Equals" -> run (fun random -> ParityClass (random.Next 6))
        | _ -> invalidArg (nameof name) $"Unknown element type %s{name}"

    /// What a function may allocate where it boxes none of the 10 000 elements: a few copies of them.
    let boxingLimit = 200_000L

    /// The integers of the allocation tests. A comparison that boxes them allocates two boxes of 24 bytes for each of the
    /// 10 000, 480 KB; a function that copies them allocates 40 KB.
    let comparedIntegers = Array.init 10_000 (fun index -> (index * 7919) % 10_007)

    /// The floating-point numbers of the allocation tests, as many as the integers: a copy is 80 KB.
    let comparedFloats = Array.init 10_000 (fun index -> float ((index * 7919) % 10_007) / 7.0)

    /// Whether the optimizer of the F# compiler is on, measured: `Array.max` is an inline function of FSharp.Core that
    /// this assembly compiles, and it boxes the numbers that it compares exactly when the optimizer is off, as in a Debug
    /// build. The inline functions of the library are compiled at the call site in the same way.
    let optimized =
        let allocated = AllocationAssert.AllocatedBy (fun () -> Array.max comparedFloats |> ignore)
        allocated < boxingLimit

/// <summary>
/// The rows of the tests of <c>FlatList</c> against FSharp.Core: the element types and the lengths of the arrays.
/// </summary>
/// <remarks>
/// The test classes of the ordinary and of the <c>Parallel</c> functions share these sources, and <c>typeof</c> cannot
/// name an F# module, so they are the members of a static class. Each read builds its rows again, so that no test sees a
/// row that another one changed.
/// </remarks>
[<AbstractClass; Sealed>]
type BclPathsData =

    /// The lengths of the arrays, as the rows of the tests that run on each.
    static member Lengths = Array.copy Checks.lengths

    /// Every element type, as the rows of the tests that run on each.
    static member TypeNames = Array.copy Checks.elementTypes

    /// Every element type, with every length.
    static member Rows = seq {
        for name in Checks.elementTypes do
            for length in Checks.lengths do
                struct (name, length)
    }

    /// The element types of the equality rows of `contains`, with every length.
    static member EqualityRows = seq {
        for name in Checks.equalityElementTypes do
            for length in Checks.lengths do
                struct (name, length)
    }

    /// A few lengths around the vector widths, for the tests that run the compiled bodies.
    static member CompiledRows = seq {
        for name in Checks.elementTypes do
            for length in [| 0; 1; 7; 8; 9; 31; 32; 33; 63; 64; 65; 512; 1000 |] do
                struct (name, length)
    }

    /// The numbers of keys of the tests of the order of the elements that tie, with every length.
    static member TieRows = seq {
        for keys in [| 2; 5; 50 |] do
            for length in Checks.lengths do
                struct (keys, length)
    }

    /// The position of a nan in an array, with every length: the first position, the second one, and the last one, which
    /// is written as -1.
    static member NanPositionRows = seq {
        for position in [| 0; 1; -1 |] do
            for length in Checks.lengths do
                struct (position, length)
    }

    /// The bit patterns of the nans that arithmetic and the runtime make: the quiet nan of both signs, a quiet nan with a
    /// payload and the signalling nans of both signs.
    static member DoubleNans = [|
        0x7FF8000000000000L
        0xFFF8000000000000L
        0x7FF8000000000001L
        0x7FF0000000000001L
        0xFFF0000000000001L
    |]

    /// The bit patterns of the nans of a `float32`, in the same order.
    static member SingleNans = [| 0x7FC00000; 0xFFC00000; 0x7FC00001; 0x7F800001; 0xFF800001 |]

    /// Every pattern of a nan of a `float` as the elements of an array, with every pattern as the value that is searched.
    static member DoubleNanRows = seq {
        for element in BclPathsData.DoubleNans do
            for probe in BclPathsData.DoubleNans do
                struct (element, probe)
    }

    /// Every pattern of a nan of a `float32` as the elements of an array, with every pattern as the value that is searched.
    static member SingleNanRows = seq {
        for element in BclPathsData.SingleNans do
            for probe in BclPathsData.SingleNans do
                struct (element, probe)
    }

/// <summary>
/// <c>FlatList.contains</c>, <c>max</c>, <c>min</c>, <c>maxBy</c>, <c>minBy</c>, <c>sortDescending</c> and
/// <c>sortByDescending</c> against the FSharp.Core functions, for the element types that the functions hand to the BCL
/// and for the types that keep the code of FSharp.Core.
/// </summary>
/// <remarks>
/// The functions hand the work to the BCL only where the results are the same for every input, so the rows run each
/// function for the types on both sides of that line, at the lengths around the widths of the vector registers and around
/// the length from which the BCL takes over the search for the greatest and the smallest element.
/// </remarks>
[<TestClass; FlatListTestCategory>]
type FlatListBclPathsTests () =

    /// The module `FlatList` as C# and reflection see it, to run the compiled bodies of its inline functions.
    static let flatListModule =
        typeof<FlatListCE>.Assembly.GetType "FSharp.Collections.Immutable.FlatList"
        |> nonNull

    /// The compiled generic method of the module, for element types.
    static let compiled (name : string) (typeArguments : Type array) =
        let definition = nonNull (flatListModule.GetMethod name)
        definition.MakeGenericMethod typeArguments

    /// A call that throws the exception of the method that reflection invoked, and not the TargetInvocationException that
    /// reflection wraps it into.
    static let unwrapped (call : unit -> unit) =
        fun () ->
            try
                call ()
            with :? TargetInvocationException as wrapper ->
                ExceptionDispatchInfo.Capture(nonNull wrapper.InnerException).Throw()

    /// The tuples of the allocation tests, which a comparison of a flat list compares in place.
    static let comparedTuples = Array.init 10_000 (fun index -> ((index * 7919) % 10_007, index % 3))

    /// The enumerations of the allocation tests.
    static let comparedDays = Array.init 10_000 (fun index -> enum<DayOfWeek>((index * 7919) % 7))

    /// The dates of the allocation tests.
    static let comparedDates =
        Array.init 10_000 (fun index -> DateTime (int64 ((index * 7919) % 10_007) * TimeSpan.TicksPerMinute))

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``contains finds what Array.contains finds`` (name : string, length : int) =
        Checks.withElements name length Checks.contains

    [<TestMethod; DynamicData(nameof BclPathsData.EqualityRows, typeof<BclPathsData>)>]
    member _.``contains finds what Array.contains finds, for the types that keep the equality of F#``
        (name : string, length : int)
        =
        Checks.withEqualityElements name length Checks.containsEquality

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``contains finds the one element that differs from the others wherever it sits`` (name : string, length : int) =
        Checks.withElements name length Checks.needles

    /// The results of the search are the same on the BCL path and on the path of the generic equality, so that only the time
    /// tells them apart. The BCL searches the integers and the enumerations with vector instructions, and the generic equality
    /// of F# is 20 to 300 times slower for a million elements, so that the limit leaves a margin of several times on both sides.
    [<TestMethod; DoNotParallelize; DataRow "byte"; DataRow "int32"; DataRow "ByteEnum">]
    member _.``contains searches many times faster than the generic equality`` (name : string) =
        let length = 1_000_000

        let speedup =
            match name with
            | "byte" -> Checks.searchSpeedup (Array.zeroCreate<byte> length) 1uy
            | "int32" -> Checks.searchSpeedup (Array.zeroCreate<int> length) 1
            | "ByteEnum" -> Checks.searchSpeedup (Array.zeroCreate<ByteEnum> length) ByteEnum.Middle
            | _ -> invalidArg (nameof name) $"Unknown element type %s{name}"

        Assert.IsGreaterThan (
            5.0,
            speedup,
            $"FlatList.contains of %s{name} must search with the BCL, which is many times faster than the generic equality"
        )

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``max returns what Array.max returns`` (name : string, length : int) = Checks.withElements name length Checks.maxOf

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``min returns what Array.min returns`` (name : string, length : int) = Checks.withElements name length Checks.minOf

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``maxBy and minBy return what Array returns and project in the same order`` (name : string, length : int) =
        Checks.withElements name length Checks.selectedBy

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``sortDescending returns what Array.sortDescending returns`` (name : string, length : int) =
        Checks.withElements name length Checks.sortedDescending

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``sortByDescending returns what Array.sortByDescending returns and projects in the same order``
        (name : string, length : int)
        =
        Checks.withElements name length Checks.sortedByDescending

    [<TestMethod; DynamicData(nameof BclPathsData.Lengths, typeof<BclPathsData>)>]
    member _.``contains, max and min agree with Array at a type that the caller knows`` (length : int) =
        let random = Random (length + 11)
        // The type is known where the call is compiled: an integer takes the code of the BCL from a number of bytes of
        // elements, the other types the code of FSharp.Core
        Checks.agree (Array.init length (fun _ -> random.Next (-1000, 1000))) 1001
        Checks.agree (Array.init length (fun _ -> random.NextInt64 (-1000L, 1000L))) 1001L
        Checks.agree (Array.init length (fun _ -> byte (random.Next 255))) 255uy
        Checks.agree (Array.init length (fun _ -> uint16 (random.Next 60000))) 65535us
        Checks.agree (Array.init length (fun _ -> enum<DayOfWeek>(random.Next 7))) (enum<DayOfWeek> 8)
        Checks.agree (Array.init length (fun _ -> float (random.Next (-1000, 1000)) / 8.0)) 1001.0
        Checks.agree (Array.init length (fun _ -> string (random.Next 1000))) "absent"

    [<TestMethod;
      DataRow "decomposed accent";
      DataRow "soft hyphen";
      DataRow "zero-width space";
      DataRow "nul";
      DataRow "nul after a letter">]
    member _.``contains compares strings ordinally, as Array.contains does`` (name : string) =
        // A comparison of a culture finds each pair equal and the ordinal comparison does not, whatever the culture is
        let struct (first, second) =
            match name with
            | "decomposed accent" -> struct (Checks.eAcute, "e" + Checks.combiningAcute)
            | "soft hyphen" -> struct ("", Checks.softHyphen)
            | "zero-width space" -> struct ("", Checks.zeroWidthSpace)
            | "nul" -> struct ("", Checks.nul)
            | "nul after a letter" -> struct ("a", "a" + Checks.nul)
            | _ -> invalidArg (nameof name) $"Unknown pair %s{name}"

        for struct (element, probe) in [| struct (first, second); struct (second, first) |] do
            let source = [| element |]

            Assert.AreEqual<bool>(
                Array.contains probe source,
                FlatList.contains probe (FlatList.ofArray source),
                $"FlatList.contains must compare the strings of the pair %s{name} as Array.contains does"
            )

    [<TestMethod; DynamicData(nameof BclPathsData.DoubleNanRows, typeof<BclPathsData>)>]
    member _.``contains does not find a nan of any bit pattern among the nans of any other``
        (elementBits : int64, probeBits : int64)
        =
        // The default equality of the BCL finds a nan equal to a nan, F# does not: no value is equal to a nan
        let element = BitConverter.Int64BitsToDouble elementBits
        let probe = BitConverter.Int64BitsToDouble probeBits
        Assert.IsTrue (Double.IsNaN element && Double.IsNaN probe, "The bit patterns of the row must be nans")

        Assert.IsFalse (
            FlatList.contains probe (FlatList.ofArray [| element; 1.0; element |]),
            $"FlatList.contains must not find the nan %X{probeBits} among nans %X{elementBits}"
        )

    [<TestMethod; DynamicData(nameof BclPathsData.SingleNanRows, typeof<BclPathsData>)>]
    member _.``contains does not find a float32 nan of any bit pattern among the nans of any other``
        (elementBits : int, probeBits : int)
        =
        let element = BitConverter.Int32BitsToSingle elementBits
        let probe = BitConverter.Int32BitsToSingle probeBits
        Assert.IsTrue (Single.IsNaN element && Single.IsNaN probe, "The bit patterns of the row must be nans")

        Assert.IsFalse (
            FlatList.contains probe (FlatList.ofArray [| element; 1.0f; element |]),
            $"FlatList.contains must not find the nan %X{probeBits} among nans %X{elementBits}"
        )

    [<TestMethod; DynamicData(nameof BclPathsData.Lengths, typeof<BclPathsData>)>]
    member _.``contains does not find a nan, as Array.contains does not`` (length : int) =
        let nans = Array.create (max length 1) nan
        let nans32 = Array.create (max length 1) Single.NaN
        let mixed = Array.init (max length 1) (fun index -> if index % 2 = 0 then nan else 1.0)

        Assert.IsFalse (FlatList.contains nan (FlatList.ofArray nans), "FlatList.contains must not find a nan among nans")
        Assert.IsFalse (
            FlatList.contains Single.NaN (FlatList.ofArray nans32),
            "FlatList.contains must not find a float32 nan among nans"
        )
        Assert.IsFalse (
            FlatList.contains nan (FlatList.ofArray mixed),
            "FlatList.contains must not find a nan among numbers and nans"
        )
        Assert.AreEqual<bool>(
            length > 1,
            FlatList.contains 1.0 (FlatList.ofArray mixed),
            "FlatList.contains must find a number among nans"
        )

    [<TestMethod; DynamicData(nameof BclPathsData.NanPositionRows, typeof<BclPathsData>)>]
    member _.``max and min of floating-point numbers that hold a nan return what Array.max and Array.min return``
        (position : int, length : int)
        =
        // Array.max and Array.min replace the result only by an element that is greater or smaller, which a nan never is, so
        // that a nan that comes first is the result and a nan that comes later is never chosen. Enumerable.Max and Min put a
        // nan below every number, so that they find the nan, or skip it, in the other cases: the functions must not hand a
        // floating-point number to them
        let nanAt = if position < 0 then length - 1 else position

        // The rows of a length that has no such position, and of the empty array, have no nan to place
        if nanAt >= 0 && nanAt < length then
            let doubles = Array.init length (fun index -> if index = nanAt then nan else float index)
            let singles = Array.init length (fun index -> if index = nanAt then Single.NaN else float32 index)
            let doubleList = FlatList.ofArray doubles
            let singleList = FlatList.ofArray singles
            let where = $"a nan at %d{nanAt}, length %d{length}"

            Checks.assertSame
                (Array.max doubles)
                (FlatList.max doubleList)
                $"FlatList.max must return what Array.max returns for floats with %s{where}"
            Checks.assertSame
                (Array.min doubles)
                (FlatList.min doubleList)
                $"FlatList.min must return what Array.min returns for floats with %s{where}"
            Checks.assertSame
                (Array.max singles)
                (FlatList.max singleList)
                $"FlatList.max must return what Array.max returns for float32 with %s{where}"
            Checks.assertSame
                (Array.min singles)
                (FlatList.min singleList)
                $"FlatList.min must return what Array.min returns for float32 with %s{where}"

    [<TestMethod; DynamicData(nameof BclPathsData.Lengths, typeof<BclPathsData>)>]
    member _.``maxBy and minBy return the first element with the greatest or smallest projection`` (length : int) =
        let random = Random (length + 13)
        let source = Array.init length (fun _ -> random.Next (-50, 50))
        let list = FlatList.ofArray source

        if length > 0 then
            // Projections with many ties: the first element of the group of the greatest or smallest result is returned
            let remainder item = item % 7
            let remainderFloat item = float (item % 7)
            let remainderText item = string (item % 7)

            Assert.AreEqual<int>(
                Array.maxBy remainder source,
                FlatList.maxBy remainder list,
                "FlatList.maxBy must return the first greatest, int keys"
            )
            Assert.AreEqual<int>(
                Array.minBy remainder source,
                FlatList.minBy remainder list,
                "FlatList.minBy must return the first smallest, int keys"
            )

            Assert.AreEqual<int>(
                Array.maxBy remainderFloat source,
                FlatList.maxBy remainderFloat list,
                "FlatList.maxBy must return the first greatest, float keys"
            )

            Assert.AreEqual<int>(
                Array.minBy remainderFloat source,
                FlatList.minBy remainderFloat list,
                "FlatList.minBy must return the first smallest, float keys"
            )

            Assert.AreEqual<int>(
                Array.maxBy remainderText source,
                FlatList.maxBy remainderText list,
                "FlatList.maxBy must return the first greatest, string keys"
            )

            Assert.AreEqual<int>(
                Array.minBy remainderText source,
                FlatList.minBy remainderText list,
                "FlatList.minBy must return the first smallest, string keys"
            )

    [<TestMethod; DynamicData(nameof BclPathsData.TieRows, typeof<BclPathsData>)>]
    member _.``sortByDescending orders the elements that tie as Array.sortByDescending does`` (keys : int, length : int) =
        let random = Random (length * 31 + keys)

        // The keys tie, and the tags tell the tied elements apart: the order of the tags tells the algorithm of the sort
        let source = Array.init length (fun tag -> struct (random.Next keys, tag))
        let list = FlatList.ofArray source

        Checks.assertSameArrays
            (Array.sortByDescending (fun struct (key, _) -> key) source)
            (FlatList.toArray (FlatList.sortByDescending (fun struct (key, _) -> key) list))
            $"FlatList.sortByDescending must order the elements that tie as Array.sortByDescending does, %d{keys} keys, length %d{length}"

        let signedZero () = if random.Next 2 = 0 then 0.0 else -0.0
        let floatSource = Array.init length (fun tag -> struct (float (random.Next keys) * signedZero (), tag))
        let floatList = FlatList.ofArray floatSource

        Checks.assertSameArrays
            (Array.sortByDescending (fun struct (key, _) -> key) floatSource)
            (FlatList.toArray (FlatList.sortByDescending (fun struct (key, _) -> key) floatList))
            $"FlatList.sortByDescending must order the zeros of both signs as Array.sortByDescending does, length %d{length}"

    [<TestMethod; DynamicData(nameof BclPathsData.Lengths, typeof<BclPathsData>)>]
    member _.``sortDescending and sortByDescending throw what the Array functions throw when a comparison throws``
        (length : int)
        =
        let source = Array.init length (fun index -> { Faulty.Id = index })
        let list = FlatList.ofArray source

        /// The type of the exception that the sort of the BCL wraps the exception of a comparison into, or `none`
        let innerKind (error : exn) =
            match error.InnerException with
            | null -> "none"
            | inner -> inner.GetType().FullName |> nonNull

        let assertSameThrown (oracle : unit -> unit) (actual : unit -> unit) (message : string) =
            if length < 2 then
                // No comparison is made: both functions return the elements
                oracle ()
                actual ()
            else
                ExceptionAssert.Same (id, oracle, actual, message)

                // Two elements are compared by the function itself, and the sort of the BCL wraps the exception of the
                // comparison of more than two
                let expected = Assert.Throws<exn>(oracle, message)
                let thrown = Assert.Throws<exn>(actual, message)
                Assert.AreEqual<string>(innerKind expected, innerKind thrown, $"%s{message}: the inner exception")

        assertSameThrown
            (fun () -> Array.sortDescending source |> ignore)
            (fun () -> FlatList.sortDescending list |> ignore)
            $"FlatList.sortDescending must throw what Array.sortDescending throws, length %d{length}"

        assertSameThrown
            (fun () -> Array.sortByDescending id source |> ignore)
            (fun () -> FlatList.sortByDescending id list |> ignore)
            $"FlatList.sortByDescending must throw what Array.sortByDescending throws, length %d{length}"

        assertSameThrown
            (fun () ->
                Array.sortByDescending (fun _ -> raise (KeyNotFoundException "projection")) source
                |> ignore
            )
            (fun () ->
                FlatList.sortByDescending (fun _ -> raise (KeyNotFoundException "projection")) list
                |> ignore
            )
            $"FlatList.sortByDescending must throw what Array.sortByDescending throws when the projection throws, length %d{length}"

    [<TestMethod; DataRow 17; DataRow 18; DataRow 33; DataRow 100>]
    member _.``sortDescending and sortByDescending throw what the Array functions throw when the elements compare inconsistently``
        (length : int)
        =
        // The sort of the BCL finds that no order fits the comparison from the length at which it partitions the elements,
        // and its message names the comparer that it was given: the same one as the FSharp.Core function gives it
        let source = Array.init length (fun index -> { Inconsistent.Id = index })
        let list = FlatList.ofArray source

        ExceptionAssert.Same (
            id,
            (fun () -> Array.sortDescending source |> ignore),
            (fun () -> FlatList.sortDescending list |> ignore),
            $"FlatList.sortDescending must throw what Array.sortDescending throws for an inconsistent comparison, length %d{length}"
        )

        ExceptionAssert.Same (
            id,
            (fun () -> Array.sortByDescending id source |> ignore),
            (fun () -> FlatList.sortByDescending id list |> ignore),
            $"FlatList.sortByDescending must throw what Array.sortByDescending throws for an inconsistent comparison, length %d{length}"
        )

    [<TestMethod; DataRow 3; DataRow 4; DataRow 17; DataRow 33>]
    member _.``sortByDescending throws what Array.sortByDescending throws when the projection raises an index error``
        (length : int)
        =
        // The sort of the BCL turns the index error of a comparer into an argument exception about the comparer
        let table = [| 10; 20 |]
        let source = Array.init length id
        let list = FlatList.ofArray source

        ExceptionAssert.Same (
            id,
            (fun () ->
                Array.sortByDescending (fun index -> table[index]) source
                |> ignore
            ),
            (fun () ->
                FlatList.sortByDescending (fun index -> table[index]) list
                |> ignore
            ),
            $"FlatList.sortByDescending must throw what Array.sortByDescending throws for an index error, length %d{length}"
        )

    [<TestMethod; DynamicData(nameof BclPathsData.CompiledRows, typeof<BclPathsData>)>]
    member _.``the compiled bodies of the inline functions give what Array gives`` (name : string, length : int) =
        // C# and reflection call the compiled body of an inline function; the other tests run copies that the F#
        // compiler inlined
        Checks.withElements
            name
            length
            {
                new IElementCheck with
                    member _.Run<'T when 'T : comparison> (next : Random -> 'T, length : int) =
                        let random = Random (length * 7919 + 5)
                        let source = Array.init length (fun _ -> next random)
                        let list = FlatList.ofArray source
                        let max = compiled "Max" [| typeof<'T> |]
                        let min = compiled "Min" [| typeof<'T> |]
                        let maxBy = compiled "MaxBy" [| typeof<'T>; typeof<'T> |]
                        let minBy = compiled "MinBy" [| typeof<'T>; typeof<'T> |]
                        let sortDescending = compiled "SortDescending" [| typeof<'T> |]
                        let sortByDescending = compiled "SortByDescending" [| typeof<'T>; typeof<'T> |]
                        let contains = compiled "Contains" [| typeof<'T> |]
                        let name = typeof<'T>.Name
                        let identity = box (id : 'T -> 'T)

                        for probe in Checks.probes random next source do
                            Assert.AreEqual<bool>(
                                Array.contains probe source,
                                unbox<bool>(contains.Invoke (null, [| box probe; box list |])),
                                $"The compiled FlatList.Contains must find what Array.contains finds in %s{name}, length %d{length}"
                            )

                        Checks.assertSameArrays
                            (Array.sortDescending source)
                            (FlatList.toArray (unbox<FlatList<'T>>(sortDescending.Invoke (null, [| box list |]))))
                            $"The compiled FlatList.SortDescending must return what Array.sortDescending returns in %s{name}, length %d{length}"

                        Checks.assertSameArrays
                            (Array.sortByDescending id source)
                            (FlatList.toArray (unbox<FlatList<'T>>(sortByDescending.Invoke (null, [| identity; box list |]))))
                            $"The compiled FlatList.SortByDescending must return what Array.sortByDescending returns in %s{name}, length %d{length}"

                        if length = 0 then
                            ExceptionAssert.Same (
                                id,
                                (fun () -> Array.max source |> ignore),
                                unwrapped (fun () -> max.Invoke (null, [| box list |]) |> ignore),
                                $"The compiled FlatList.Max of an empty %s{name} flat list must throw as Array.max does"
                            )

                            ExceptionAssert.Same (
                                id,
                                (fun () -> Array.min source |> ignore),
                                unwrapped (fun () -> min.Invoke (null, [| box list |]) |> ignore),
                                $"The compiled FlatList.Min of an empty %s{name} flat list must throw as Array.min does"
                            )
                        else
                            Checks.assertSame
                                (Array.max source)
                                (unbox<'T>(max.Invoke (null, [| box list |])))
                                $"The compiled FlatList.Max must return what Array.max returns in %s{name}, length %d{length}"

                            Checks.assertSame
                                (Array.min source)
                                (unbox<'T>(min.Invoke (null, [| box list |])))
                                $"The compiled FlatList.Min must return what Array.min returns in %s{name}, length %d{length}"

                            Checks.assertSame
                                (Array.maxBy id source)
                                (unbox<'T>(maxBy.Invoke (null, [| identity; box list |])))
                                $"The compiled FlatList.MaxBy must return what Array.maxBy returns in %s{name}, length %d{length}"

                            Checks.assertSame
                                (Array.minBy id source)
                                (unbox<'T>(minBy.Invoke (null, [| identity; box list |])))
                                $"The compiled FlatList.MinBy must return what Array.minBy returns in %s{name}, length %d{length}"
            }

    [<TestMethod; DynamicData(nameof BclPathsData.TypeNames, typeof<BclPathsData>)>]
    member _.``a default flat list is rejected as a null array is`` (name : string) =
        Checks.withElements name 1 Checks.rejectsDefault

    /// Asserts that a function boxes none of the elements; the test is inconclusive when the optimizer is off, where an
    /// inline function compares the elements through the generic operator.
    member private _.AssertNoBoxes (action : unit -> unit, message : string) =
        if Checks.optimized then
            AllocationAssert.LessThan (Checks.boxingLimit, action, message)
        else
            Assert.Inconclusive "The comparison of numbers boxes them while the optimizer of the compiler is off"

    [<TestMethod; DataRow "max"; DataRow "min">]
    member this.``max and min allocate no box for an integer or a float in a comparison`` (name : string) =
        // Each call stays at the concrete type: a generic helper would compile the comparison for no type and box
        let isMax = String.Equals (name, "max", StringComparison.Ordinal)
        let integers = FlatList.ofArray Checks.comparedIntegers
        let floats = FlatList.ofArray Checks.comparedFloats
        let ofIntegers () =
            if isMax then
                FlatList.max integers
            else
                FlatList.min integers
        let ofFloats () = if isMax then FlatList.max floats else FlatList.min floats

        Assert.AreEqual<int>(
            (if isMax then
                 Array.max Checks.comparedIntegers
             else
                 Array.min Checks.comparedIntegers),
            ofIntegers (),
            $"FlatList.%s{name} must return the same integer as Array.%s{name}"
        )

        Assert.AreEqual<float>(
            (if isMax then
                 Array.max Checks.comparedFloats
             else
                 Array.min Checks.comparedFloats),
            ofFloats (),
            $"FlatList.%s{name} must return the same float as Array.%s{name}"
        )

        // An integer takes the path of the BCL, which boxes nothing in any build
        AllocationAssert.LessThan (
            Checks.boxingLimit,
            (fun () -> ofIntegers () |> ignore),
            $"FlatList.%s{name} of 10 000 integers must not box them in the comparisons"
        )

        this.AssertNoBoxes (
            (fun () -> ofFloats () |> ignore),
            $"FlatList.%s{name} of 10 000 floats must not box them in the comparisons"
        )

    [<TestMethod; DataRow "maxBy"; DataRow "minBy">]
    member this.``maxBy and minBy allocate no box for a key in a comparison`` (name : string) =
        let isMax = String.Equals (name, "maxBy", StringComparison.Ordinal)
        let extreme = if isMax then "greatest" else "smallest"
        let integers = FlatList.ofArray Checks.comparedIntegers

        let ofIntegers () =
            if isMax then
                FlatList.maxBy (fun item -> -item) integers
            else
                FlatList.minBy (fun item -> -item) integers

        let expected =
            if isMax then
                Array.maxBy (fun item -> -item) Checks.comparedIntegers
            else
                Array.minBy (fun item -> -item) Checks.comparedIntegers

        Assert.AreEqual<int>(
            expected,
            ofIntegers (),
            $"FlatList.%s{name} must return the first element with the %s{extreme} result"
        )

        this.AssertNoBoxes (
            (fun () -> ofIntegers () |> ignore),
            $"FlatList.%s{name} of 10 000 integers must not box the keys in the comparisons"
        )

    [<TestMethod>]
    member this.``sortDescending allocates no box for an element that F# compares in place`` () =
        let integers = FlatList.ofArray Checks.comparedIntegers

        // An integer is sorted by the BCL, which boxes nothing in any build, and the allocation is the copy of the array
        AllocationAssert.LessThan (
            Checks.boxingLimit,
            (fun () -> FlatList.sortDescending integers |> ignore),
            "FlatList.sortDescending of 10 000 integers must not box them in the comparisons"
        )

        let floats = FlatList.ofArray Checks.comparedFloats
        let tuples = FlatList.ofArray comparedTuples
        let days = FlatList.ofArray comparedDays
        let dates = FlatList.ofArray comparedDates

        this.AssertNoBoxes (
            (fun () -> FlatList.sortDescending floats |> ignore),
            "FlatList.sortDescending of 10 000 floats must not box them in the comparisons"
        )

        this.AssertNoBoxes (
            (fun () -> FlatList.sortDescending tuples |> ignore),
            "FlatList.sortDescending of 10 000 tuples must not box them in the comparisons"
        )

        this.AssertNoBoxes (
            (fun () -> FlatList.sortDescending days |> ignore),
            "FlatList.sortDescending of 10 000 enumerations must not box them in the comparisons"
        )

        this.AssertNoBoxes (
            (fun () -> FlatList.sortDescending dates |> ignore),
            "FlatList.sortDescending of 10 000 dates must not box them in the comparisons"
        )

    [<TestMethod>]
    member this.``sortByDescending allocates no box for a key that F# compares in place`` () =
        let integers = FlatList.ofArray Checks.comparedIntegers
        let floats = FlatList.ofArray Checks.comparedFloats

        this.AssertNoBoxes (
            (fun () ->
                FlatList.sortByDescending (fun item -> item % 1000) integers
                |> ignore
            ),
            "FlatList.sortByDescending of 10 000 integers must not box the keys in the comparisons"
        )

        this.AssertNoBoxes (
            (fun () ->
                FlatList.sortByDescending (fun item -> -item) floats
                |> ignore
            ),
            "FlatList.sortByDescending of 10 000 floats must not box the keys in the comparisons"
        )

        this.AssertNoBoxes (
            (fun () ->
                FlatList.sortByDescending (fun item -> (item % 10, item % 1000)) integers
                |> ignore
            ),
            "FlatList.sortByDescending of 10 000 integers by a tuple must not box the keys in the comparisons"
        )

/// <summary>
/// <c>FlatList.Parallel.max</c>, <c>min</c>, <c>maxBy</c> and <c>minBy</c> against the functions of <c>Array.Parallel</c>.
/// </summary>
/// <remarks>
/// The functions are inline, so that the comparison of the elements is compiled for their type: a number is compared
/// without being boxed. They must still return what the functions of FSharp.Core return, for every element type and every
/// length.
/// </remarks>
[<TestClass; FlatListTestCategory; ParallelTestCategory>]
type FlatListParallelBclPathsTests () =

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``max, min, maxBy and minBy return what Array.Parallel returns`` (name : string, length : int) =
        Checks.withElements name length Checks.parallelExtremes

    [<TestMethod; DynamicData(nameof BclPathsData.TypeNames, typeof<BclPathsData>)>]
    member _.``a default flat list is rejected as a null array is`` (name : string) =
        Checks.withElements name 1 Checks.rejectsDefaultParallel

    /// The workers of `Array.Parallel` compare the elements on threads of their own, so the bytes of every thread count,
    /// and no other test may allocate while the action runs.
    [<TestMethod; DoNotParallelize>]
    member _.``max, min, maxBy and minBy allocate no box for a float in a comparison`` () =
        if Checks.optimized then
            let floats = FlatList.ofArray Checks.comparedFloats

            AllocationAssert.LessThanOnAllThreads (
                Checks.boxingLimit,
                (fun () -> FlatList.Parallel.max floats |> ignore),
                "FlatList.Parallel.max of 10 000 floats must not box them in the comparisons"
            )

            AllocationAssert.LessThanOnAllThreads (
                Checks.boxingLimit,
                (fun () -> FlatList.Parallel.min floats |> ignore),
                "FlatList.Parallel.min of 10 000 floats must not box them in the comparisons"
            )

            AllocationAssert.LessThanOnAllThreads (
                Checks.boxingLimit,
                (fun () -> FlatList.Parallel.maxBy (fun item -> -item) floats |> ignore),
                "FlatList.Parallel.maxBy of 10 000 floats must not box the keys in the comparisons"
            )

            AllocationAssert.LessThanOnAllThreads (
                Checks.boxingLimit,
                (fun () -> FlatList.Parallel.minBy (fun item -> -item) floats |> ignore),
                "FlatList.Parallel.minBy of 10 000 floats must not box the keys in the comparisons"
            )
        else
            Assert.Inconclusive "The comparison of numbers boxes them while the optimizer of the compiler is off"
