namespace FSharp.Collections.Immutable.Tests

open System
open System.Collections.Generic
open Microsoft.VisualStudio.TestTools.UnitTesting
open FSharp.Collections.Immutable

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

/// The checks of the tests of the descending sorts.
module private DescendingSortChecks =

    /// <summary>
    /// Asserts that <see cref="M:FSharp.Collections.Immutable.FlatList.SortDescending``1(System.Collections.Immutable.ImmutableArray{``0})"/>
    /// returns what <see cref="M:Microsoft.FSharp.Collections.ArrayModule.SortDescending``1(``0[])"/> returns, and leaves
    /// its input as it was.
    /// </summary>
    let sortedDescending = {

        new IElementCheck with

            member _.Run<'T when 'T : comparison> (next : Random -> 'T, length : int) =
                let random = Random (length * 7919 + 6)
                let name = typeof<'T>.Name

                for _ in 1..4 do
                    let source = Array.init length (fun _ -> next random)
                    let copy = Array.copy source
                    let list = FlatList.ofArray source

                    Assert.AreSequenceEqual<'T>(
                        Array.sortDescending source,
                        FlatList.sortDescending list,
                        ElementAssert.Comparer<'T>(),
                        $"FlatList.sortDescending must return what Array.sortDescending returns in %s{name}, length %d{length}"
                    )

                    Assert.AreSequenceEqual<'T>(
                        copy,
                        list,
                        ElementAssert.Comparer<'T>(),
                        $"FlatList.sortDescending must not change its input in %s{name}, length %d{length}"
                    )
    }

    /// <summary>
    /// Asserts that <see cref="M:FSharp.Collections.Immutable.FlatList.SortByDescending``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},System.Collections.Immutable.ImmutableArray{``0})"/>
    /// returns what <see cref="M:Microsoft.FSharp.Collections.ArrayModule.SortByDescending``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},``0[])"/>
    /// returns for the elements as their own keys, calls the projection for the same elements in the same order, and leaves
    /// its input as it was.
    /// </summary>
    let sortedByDescending = {

        new IElementCheck with

            member _.Run<'T when 'T : comparison> (next : Random -> 'T, length : int) =
                let random = Random (length * 7919 + 7)
                let name = typeof<'T>.Name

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

                    Assert.AreSequenceEqual<'T>(
                        expected,
                        actual,
                        ElementAssert.Comparer<'T>(),
                        $"FlatList.sortByDescending must return what Array.sortByDescending returns in %s{name}, length %d{length}"
                    )

                    Assert.AreSequenceEqual<'T>(
                        expectedCalls,
                        actualCalls,
                        ElementAssert.Comparer<'T>(),
                        $"FlatList.sortByDescending must project the elements as Array.sortByDescending does in %s{name}, length %d{length}"
                    )

                    Assert.AreSequenceEqual<'T>(
                        copy,
                        list,
                        ElementAssert.Comparer<'T>(),
                        $"FlatList.sortByDescending must not change its input in %s{name}, length %d{length}"
                    )
    }

/// <summary>
/// <see cref="M:FSharp.Collections.Immutable.FlatList.SortDescending``1(System.Collections.Immutable.ImmutableArray{``0})"/>
/// and <see cref="M:FSharp.Collections.Immutable.FlatList.SortByDescending``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},System.Collections.Immutable.ImmutableArray{``0})"/>
/// against the FSharp.Core functions: the results, the order of the elements that tie and the exceptions.
/// </summary>
[<TestClass; FlatListTestCategory>]
type FlatListDescendingSortTests () =

    /// The numbers of keys of the tests of the order of the elements that tie, with every length.
    static member TieRows = seq {
        for keys in [| 2; 5; 50 |] do
            for length in ElementGenerators.lengths do
                struct (keys, length)
    }

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``sortDescending returns what Array.sortDescending returns`` (name : string, length : int) =
        ElementGenerators.withElements name length DescendingSortChecks.sortedDescending

    [<TestMethod; DynamicData(nameof BclPathsData.Rows, typeof<BclPathsData>)>]
    member _.``sortByDescending returns what Array.sortByDescending returns and projects in the same order``
        (name : string, length : int)
        =
        ElementGenerators.withElements name length DescendingSortChecks.sortedByDescending

    [<TestMethod; DynamicData(nameof FlatListDescendingSortTests.TieRows)>]
    member _.``sortByDescending orders the elements that tie as Array.sortByDescending does`` (keys : int, length : int) =
        let random = Random (length * 31 + keys)

        // The keys tie, and the tags tell the tied elements apart: the order of the tags tells the algorithm of the sort
        let source = Array.init length (fun tag -> struct (random.Next keys, tag))
        let list = FlatList.ofArray source

        Assert.AreSequenceEqual (
            Array.sortByDescending (fun struct (key, _) -> key) source,
            FlatList.sortByDescending (fun struct (key, _) -> key) list,
            $"FlatList.sortByDescending must order the elements that tie as Array.sortByDescending does, %d{keys} keys, length %d{length}"
        )

        let signedZero () = if random.Next 2 = 0 then 0.0 else -0.0
        let floatSource = Array.init length (fun tag -> struct (float (random.Next keys) * signedZero (), tag))
        let floatList = FlatList.ofArray floatSource

        Assert.AreSequenceEqual (
            Array.sortByDescending (fun struct (key, _) -> key) floatSource,
            FlatList.sortByDescending (fun struct (key, _) -> key) floatList,
            $"FlatList.sortByDescending must order the zeros of both signs as Array.sortByDescending does, length %d{length}"
        )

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
