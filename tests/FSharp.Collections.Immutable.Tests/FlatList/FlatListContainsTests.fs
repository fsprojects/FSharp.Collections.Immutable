namespace FSharp.Collections.Immutable.Tests

open System
open System.Diagnostics
open System.Runtime.CompilerServices
open System.Runtime.InteropServices
open Microsoft.VisualStudio.TestTools.UnitTesting
open FSharp.Collections.Immutable

/// The checks and the data of the tests of the search.
module private ContainsChecks =

    /// <summary>
    /// Asserts that <see cref="M:FSharp.Collections.Immutable.FlatList.Contains``1(``0,System.Collections.Immutable.ImmutableArray{``0})"/>
    /// finds what <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Contains``1(``0,``0[])"/> finds.
    /// </summary>
    let finds = {

        new IElementCheck with

            member _.Run<'T when 'T : comparison> (next : Random -> 'T, length : int) =
                let random = Random (length * 7919 + 1)

                for _ in 1..3 do
                    let source = Array.init length (fun _ -> next random)
                    let list = FlatList.ofArray source

                    for probe in ElementGenerators.probes random next source do
                        Assert.AreEqual<bool>(
                            Array.contains probe source,
                            FlatList.contains probe list,
                            $"FlatList.contains must find what Array.contains finds in %s{typeof<'T>.Name}, length %d{length}"
                        )
    }

    /// The same check for the element types that have equality and no order.
    let findsByEquality = {

        new IEqualityCheck with

            member _.Run<'T when 'T : equality> (next : Random -> 'T, length : int) =
                let random = Random (length * 7919 + 9)

                for _ in 1..3 do
                    let source = Array.init length (fun _ -> next random)
                    let list = FlatList.ofArray source

                    for probe in ElementGenerators.probes random next source do
                        Assert.AreEqual<bool>(
                            Array.contains probe source,
                            FlatList.contains probe list,
                            $"FlatList.contains must find what Array.contains finds in %s{typeof<'T>.Name}, length %d{length}"
                        )
    }

    /// Asserts that the search finds the one element that differs from all the others wherever it sits: a search that
    /// skips a stretch of a long array finds no element in it, and the elements of a small domain are all in the first
    /// and the last positions, where the other rows look.
    let findsTheNeedle = {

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

    /// <summary>
    /// A search that compares the elements through the generic equality, as
    /// <see cref="M:FSharp.Collections.Immutable.FlatList.Contains``1(``0,System.Collections.Immutable.ImmutableArray{``0})"/>
    /// did before it searched with the BCL.
    /// <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Contains``1(``0,``0[])"/> is inline, and a generic function does
    /// not specialize it, so that the call must not be inlined into a caller that knows the type either.
    /// </summary>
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

    /// <summary>
    /// How many times faster
    /// <see cref="M:FSharp.Collections.Immutable.FlatList.Contains``1(``0,System.Collections.Immutable.ImmutableArray{``0})"/>
    /// is than the generic equality in a search that finds nothing in an array of a million elements: the search reads
    /// each element.
    /// </summary>
    let searchSpeedup (items : 'T array) (absent : 'T) =
        let list = FlatList.ofArray items
        Assert.IsFalse (FlatList.contains absent list, "FlatList.contains must not find the absent element")
        Assert.IsFalse (genericContains absent items, "The generic search must not find the absent element")
        let flatList = bestTime 7 (fun () -> FlatList.contains absent list)
        let generic = bestTime 7 (fun () -> genericContains absent items)
        generic / flatList

    /// The bit patterns of the nans that arithmetic and the runtime make: the quiet nan of both signs, a quiet nan with a
    /// payload and the signalling nans of both signs.
    let doubleNans = [|
        0x7FF8000000000000L
        0xFFF8000000000000L
        0x7FF8000000000001L
        0x7FF0000000000001L
        0xFFF0000000000001L
    |]

    /// The bit patterns of the nans of a float32, in the same order.
    let singleNans = [| 0x7FC00000; 0xFFC00000; 0x7FC00001; 0x7F800001; 0xFF800001 |]

    /// The bit patterns of the nans of a Half, in the same order.
    let halfNans = [| 0x7E00s; 0xFE00s; 0x7E01s; 0x7C01s; 0xFC01s |]

    /// Every pattern as the elements of an array, with every pattern as the value that is searched.
    let pairs (patterns : 'Bits array) = seq {
        for element in patterns do
            for probe in patterns do
                struct (element, probe)
    }

/// <summary>
/// <see cref="M:FSharp.Collections.Immutable.FlatList.Contains``1(``0,System.Collections.Immutable.ImmutableArray{``0})"/>
/// against <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Contains``1(``0,``0[])"/>, for the element types that it
/// hands to the BCL and for the types that keep the code of FSharp.Core.
/// </summary>
[<TestClass; FlatListTestCategory>]
type FlatListContainsTests () =

    /// The element types of the equality rows, with every length.
    static member EqualityRows = seq {
        for name in ElementGenerators.equalityElementTypes do
            for length in ElementGenerators.lengths do
                struct (name, length)
    }

    /// Every pattern of a nan of a float, with every other one.
    static member DoubleNanRows = ContainsChecks.pairs ContainsChecks.doubleNans

    /// Every pattern of a nan of a float32, with every other one.
    static member SingleNanRows = ContainsChecks.pairs ContainsChecks.singleNans

    /// Every pattern of a nan of a Half, with every other one.
    static member HalfNanRows = ContainsChecks.pairs ContainsChecks.halfNans

    /// The names of the pairs of strings that a comparison of a culture finds equal, each pair in both orders.
    static member OrdinalPairRows = seq {
        let names = [| "decomposed accent"; "soft hyphen"; "zero-width space"; "nul"; "nul after a letter" |]

        for name in names do
            for swapped in [| false; true |] do
                struct (name, swapped)
    }

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``contains finds what Array.contains finds`` (name : string, length : int) =
        ElementGenerators.withElements name length ContainsChecks.finds

    [<TestMethod; DynamicData(nameof FlatListContainsTests.EqualityRows)>]
    member _.``contains finds what Array.contains finds, for the types that keep the equality of F#``
        (name : string, length : int)
        =
        ElementGenerators.withEqualityElements name length ContainsChecks.findsByEquality

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``contains finds the one element that differs from the others wherever it sits`` (name : string, length : int) =
        ElementGenerators.withElements name length ContainsChecks.findsTheNeedle

    /// The results of the search are the same on the BCL path and on the path of the generic equality, so that only the time
    /// tells them apart. The BCL searches the integers and the enumerations with vector instructions, and the generic equality
    /// of F# is 20 to 300 times slower for a million elements, so that the limit leaves a margin of several times on both sides.
    [<TestMethod; DoNotParallelize; DataRow "byte"; DataRow "int32"; DataRow "ByteEnum">]
    member _.``contains searches many times faster than the generic equality`` (name : string) =
        let length = 1_000_000

        let speedup =
            match name with
            | "byte" -> ContainsChecks.searchSpeedup (Array.zeroCreate<byte> length) 1uy
            | "int32" -> ContainsChecks.searchSpeedup (Array.zeroCreate<int> length) 1
            | "ByteEnum" -> ContainsChecks.searchSpeedup (Array.zeroCreate<ByteEnum> length) ByteEnum.Middle
            | _ -> invalidArg (nameof name) $"Unknown element type %s{name}"

        Assert.IsGreaterThan (
            5.0,
            speedup,
            $"FlatList.contains of %s{name} must search with the BCL, which is many times faster than the generic equality"
        )

    [<TestMethod; DynamicData(nameof FlatListContainsTests.OrdinalPairRows)>]
    member _.``contains compares strings ordinally, as Array.contains does`` (name : string, swapped : bool) =
        // A comparison of a culture finds each pair equal and the ordinal comparison does not, whatever the culture is
        let struct (first, second) =
            match name with
            | "decomposed accent" -> struct (ElementGenerators.eAcute, "e" + ElementGenerators.combiningAcute)
            | "soft hyphen" -> struct ("", ElementGenerators.softHyphen)
            | "zero-width space" -> struct ("", ElementGenerators.zeroWidthSpace)
            | "nul" -> struct ("", ElementGenerators.nul)
            | "nul after a letter" -> struct ("a", "a" + ElementGenerators.nul)
            | _ -> invalidArg (nameof name) $"Unknown pair %s{name}"

        let struct (element, probe) =
            if swapped then
                struct (second, first)
            else
                struct (first, second)

        let source = [| element |]

        Assert.AreEqual<bool>(
            Array.contains probe source,
            FlatList.contains probe (FlatList.ofArray source),
            $"FlatList.contains must compare the strings of the pair %s{name} as Array.contains does"
        )

    [<TestMethod; DynamicData(nameof FlatListContainsTests.DoubleNanRows)>]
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

    [<TestMethod; DynamicData(nameof FlatListContainsTests.SingleNanRows)>]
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

    [<TestMethod; DynamicData(nameof FlatListContainsTests.HalfNanRows)>]
    member _.``contains finds a Half nan of any bit pattern among the nans of any other, as Array.contains does``
        (elementBits : int16, probeBits : int16)
        =
        // F# compares a Half with its Equals, which finds a nan equal to a nan of any pattern, as the search of the BCL does
        let element = BitConverter.Int16BitsToHalf elementBits
        let probe = BitConverter.Int16BitsToHalf probeBits
        Assert.IsTrue (Half.IsNaN element && Half.IsNaN probe, "The bit patterns of the row must be nans")
        let source = [| Half.Zero; element |]

        Assert.AreEqual<bool>(
            Array.contains probe source,
            FlatList.contains probe (FlatList.ofArray source),
            $"FlatList.contains must find the Half nan %X{probeBits} among nans %X{elementBits} as Array.contains does"
        )

    [<TestMethod; DynamicData(nameof FlatListContainsTests.DoubleNanRows)>]
    member _.``contains finds an NFloat nan of any bit pattern among the nans of any other, as Array.contains does``
        (elementBits : int64, probeBits : int64)
        =
        let element = NFloat (BitConverter.Int64BitsToDouble elementBits)
        let probe = NFloat (BitConverter.Int64BitsToDouble probeBits)
        Assert.IsTrue (NFloat.IsNaN element && NFloat.IsNaN probe, "The bit patterns of the row must be nans")
        let source = [| NFloat 0.0; element |]

        Assert.AreEqual<bool>(
            Array.contains probe source,
            FlatList.contains probe (FlatList.ofArray source),
            $"FlatList.contains must find the NFloat nan %X{probeBits} among nans %X{elementBits} as Array.contains does"
        )

    [<TestMethod; DynamicData(nameof BclPathsData.Lengths, typeof<BclPathsData>)>]
    member _.``contains does not find a nan, as Array.contains does not`` (length : int) =
        let nans = Array.create (max length 1) nan
        let nans32 = Array.create (max length 1) Single.NaN
        // Two elements at least, so that a number is always among them
        let mixed = Array.init (max length 2) (fun index -> if index % 2 = 0 then nan else 1.0)

        Assert.IsFalse (FlatList.contains nan (FlatList.ofArray nans), "FlatList.contains must not find a nan among nans")
        Assert.IsFalse (
            FlatList.contains Single.NaN (FlatList.ofArray nans32),
            "FlatList.contains must not find a float32 nan among nans"
        )
        Assert.IsFalse (
            FlatList.contains nan (FlatList.ofArray mixed),
            "FlatList.contains must not find a nan among numbers and nans"
        )
        Assert.IsTrue (FlatList.contains 1.0 (FlatList.ofArray mixed), "FlatList.contains must find a number among nans")
