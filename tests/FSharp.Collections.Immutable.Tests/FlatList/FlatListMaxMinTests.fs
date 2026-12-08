namespace FSharp.Collections.Immutable.Tests

open System
open Microsoft.VisualStudio.TestTools.UnitTesting
open FSharp.Collections.Immutable

/// The checks of the tests of the greatest and the smallest element.
module private MaxMinChecks =

    /// The integer types, whose greatest and smallest element the BCL may find.
    let integerTypes = [|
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

    /// The positions around both ends of an array of a length: the elements next to the edges of the vector widths and
    /// of the tail, where the search of the BCL changes its way.
    let edgePositions (length : int) = seq {
        yield! seq { 0 .. min 70 length - 1 }
        yield! seq { max 71 (length - 70) .. length - 1 }
    }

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

    /// <summary>
    /// Asserts that <see cref="M:FSharp.Collections.Immutable.FlatList.Max``1(System.Collections.Immutable.ImmutableArray{``0})"/>
    /// (<paramref name="isMax"/>) or <see cref="M:FSharp.Collections.Immutable.FlatList.Min``1(System.Collections.Immutable.ImmutableArray{``0})"/>
    /// returns what the FSharp.Core function returns, and throws what it throws for an empty flat list.
    /// </summary>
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
                        ElementAssert.AreSame (expected source, actual (FlatList.ofArray source), message)

                        // The arrays with one element that differs from the others are there to check the search of the
                        // BCL, so they matter for the integer types alone
                        if
                            integerTypes
                            |> Array.exists (fun candidate -> Type.(=) (candidate, typeof<'T>))
                        then
                            for struct (greatest, smallest) in outliers source do
                                let outlier = if isMax then greatest else smallest
                                ElementAssert.AreSame (expected outlier, actual (FlatList.ofArray outlier), message)
    }

    /// <summary>
    /// Asserts that <see cref="M:FSharp.Collections.Immutable.FlatList.MaxBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},System.Collections.Immutable.ImmutableArray{``0})"/>
    /// and <see cref="M:FSharp.Collections.Immutable.FlatList.MinBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},System.Collections.Immutable.ImmutableArray{``0})"/>
    /// return what the FSharp.Core functions return for the elements as their own keys, and that the projection runs for
    /// the same elements in the same order.
    /// </summary>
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

                        struct (result, calls)

                    let struct (expectedMax, expectedMaxCalls) = recorded (fun projection -> Array.maxBy projection source)
                    let struct (actualMax, actualMaxCalls) = recorded (fun projection -> FlatList.maxBy projection list)

                    ElementAssert.AreSame (
                        expectedMax,
                        actualMax,
                        $"FlatList.maxBy must return what Array.maxBy returns in %s{name}, length %d{length}"
                    )

                    Assert.AreSequenceEqual<'T>(
                        expectedMaxCalls,
                        actualMaxCalls,
                        ElementAssert.Comparer<'T>(),
                        $"FlatList.maxBy must project the elements as Array.maxBy does in %s{name}, length %d{length}"
                    )

                    let struct (expectedMin, expectedMinCalls) = recorded (fun projection -> Array.minBy projection source)
                    let struct (actualMin, actualMinCalls) = recorded (fun projection -> FlatList.minBy projection list)

                    ElementAssert.AreSame (
                        expectedMin,
                        actualMin,
                        $"FlatList.minBy must return what Array.minBy returns in %s{name}, length %d{length}"
                    )

                    Assert.AreSequenceEqual<'T>(
                        expectedMinCalls,
                        actualMinCalls,
                        ElementAssert.Comparer<'T>(),
                        $"FlatList.minBy must project the elements as Array.minBy does in %s{name}, length %d{length}"
                    )
    }

    /// <summary>
    /// Asserts that <see cref="M:FSharp.Collections.Immutable.FlatList.Parallel.Max``1(System.Collections.Immutable.ImmutableArray{``0})"/>,
    /// <see cref="M:FSharp.Collections.Immutable.FlatList.Parallel.Min``1(System.Collections.Immutable.ImmutableArray{``0})"/>,
    /// <see cref="M:FSharp.Collections.Immutable.FlatList.Parallel.MaxBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},System.Collections.Immutable.ImmutableArray{``0})"/>
    /// and <see cref="M:FSharp.Collections.Immutable.FlatList.Parallel.MinBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},System.Collections.Immutable.ImmutableArray{``0})"/>
    /// return what the functions of <see cref="T:Microsoft.FSharp.Collections.ArrayModule.Parallel"/> return.
    /// </summary>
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
                    ElementAssert.AreSame (
                        Array.Parallel.max source,
                        FlatList.Parallel.max list,
                        $"FlatList.Parallel.max must return what Array.Parallel.max returns in %s{name}, length %d{length}"
                    )

                    ElementAssert.AreSame (
                        Array.Parallel.min source,
                        FlatList.Parallel.min list,
                        $"FlatList.Parallel.min must return what Array.Parallel.min returns in %s{name}, length %d{length}"
                    )

                    ElementAssert.AreSame (
                        Array.Parallel.maxBy id source,
                        FlatList.Parallel.maxBy id list,
                        $"FlatList.Parallel.maxBy must return what Array.Parallel.maxBy returns in %s{name}, length %d{length}"
                    )

                    ElementAssert.AreSame (
                        Array.Parallel.minBy id source,
                        FlatList.Parallel.minBy id list,
                        $"FlatList.Parallel.minBy must return what Array.Parallel.minBy returns in %s{name}, length %d{length}"
                    )
    }

    /// <summary>
    /// Asserts that a default flat list is rejected, as a null array is, by the functions of
    /// <see cref="T:FSharp.Collections.Immutable.FlatList.Parallel"/>.
    /// </summary>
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

/// <summary>
/// <see cref="M:FSharp.Collections.Immutable.FlatList.Max``1(System.Collections.Immutable.ImmutableArray{``0})"/>,
/// <see cref="M:FSharp.Collections.Immutable.FlatList.Min``1(System.Collections.Immutable.ImmutableArray{``0})"/>,
/// <see cref="M:FSharp.Collections.Immutable.FlatList.MaxBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},System.Collections.Immutable.ImmutableArray{``0})"/>
/// and <see cref="M:FSharp.Collections.Immutable.FlatList.MinBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},System.Collections.Immutable.ImmutableArray{``0})"/>
/// against the FSharp.Core functions.
/// </summary>
/// <remarks>
/// The rows run each function for the element types that it hands to the BCL and for the types that keep the code of
/// FSharp.Core, at the lengths around the widths of the vector registers and around the length from which the BCL takes
/// over the search for the greatest and the smallest element.
/// </remarks>
[<TestClass; FlatListTestCategory>]
type FlatListMaxMinTests () =

    /// The position of a nan in an array, with every length: the first position, the second one, and the last one, which
    /// is written as -1.
    static member NanPositionRows = seq {
        for position in [| 0; 1; -1 |] do
            for length in ElementGenerators.lengths do
                struct (position, length)
    }

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``max returns what Array.max returns`` (name : string, length : int) =
        ElementGenerators.withElements name length (MaxMinChecks.extreme true)

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``min returns what Array.min returns`` (name : string, length : int) =
        ElementGenerators.withElements name length (MaxMinChecks.extreme false)

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``maxBy and minBy return what Array returns and project in the same order`` (name : string, length : int) =
        ElementGenerators.withElements name length MaxMinChecks.selectedBy

    [<TestMethod; DynamicData(nameof FlatListMaxMinTests.NanPositionRows)>]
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

            ElementAssert.AreSame (
                Array.max doubles,
                FlatList.max doubleList,
                $"FlatList.max must return what Array.max returns for floats with %s{where}"
            )

            ElementAssert.AreSame (
                Array.min doubles,
                FlatList.min doubleList,
                $"FlatList.min must return what Array.min returns for floats with %s{where}"
            )

            ElementAssert.AreSame (
                Array.max singles,
                FlatList.max singleList,
                $"FlatList.max must return what Array.max returns for float32 with %s{where}"
            )

            ElementAssert.AreSame (
                Array.min singles,
                FlatList.min singleList,
                $"FlatList.min must return what Array.min returns for float32 with %s{where}"
            )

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

/// <summary>
/// <see cref="M:FSharp.Collections.Immutable.FlatList.Parallel.Max``1(System.Collections.Immutable.ImmutableArray{``0})"/>,
/// <see cref="M:FSharp.Collections.Immutable.FlatList.Parallel.Min``1(System.Collections.Immutable.ImmutableArray{``0})"/>,
/// <see cref="M:FSharp.Collections.Immutable.FlatList.Parallel.MaxBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},System.Collections.Immutable.ImmutableArray{``0})"/>
/// and <see cref="M:FSharp.Collections.Immutable.FlatList.Parallel.MinBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},System.Collections.Immutable.ImmutableArray{``0})"/>
/// against the functions of <see cref="T:Microsoft.FSharp.Collections.ArrayModule.Parallel"/>.
/// </summary>
/// <remarks>
/// The functions are inline, so that the comparison of the elements is compiled for their type: a number is compared
/// without being boxed. They must still return what the functions of FSharp.Core return, for every element type and every
/// length.
/// </remarks>
[<TestClass; FlatListTestCategory; ParallelTestCategory>]
type FlatListParallelMaxMinTests () =

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``max, min, maxBy and minBy return what Array.Parallel returns`` (name : string, length : int) =
        ElementGenerators.withElements name length MaxMinChecks.parallelExtremes

    [<TestMethod; DynamicData(nameof BclPathsData.TypeNames, typeof<BclPathsData>)>]
    member _.``a default flat list is rejected as a null array is`` (name : string) =
        ElementGenerators.withElements name 1 MaxMinChecks.rejectsDefaultParallel
