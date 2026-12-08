namespace FSharp.Collections.Immutable.Tests

open System
open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The `indexedList { }` computation expression.
[<TestClass; IndexedListTestCategory; ComputationExpressionTestCategory>]
type IndexedListComputationExpressionTests () =

    /// The expressions that give yield! a null input, by the shape of the input. The rows of the test are the names: a
    /// function has no readable name in a row.
    static let nullYields : Map<string, unit -> IndexedList<int>> =
        Map.ofArray [|
            "sequence", (fun () -> indexedList { yield! Unchecked.defaultof<seq<int>> })
            "array", (fun () -> indexedList { yield! Unchecked.defaultof<int array> })
            "indexed list", (fun () -> indexedList { yield! Unchecked.defaultof<IndexedList<int>> })
        |]

    /// The sequences that yield! and for reject, by the construct and the input, with the parameter that names the input and
    /// the expression. A default flat list converts to a sequence without a check and fails when the sequence is
    /// enumerated, and the flat list of strings is a sequence of objects, which a type test for the flat list of objects
    /// does not see.
    static let sequenceRejections : Map<string, struct (string * (unit -> unit))> =
        let nullSequence = Unchecked.defaultof<seq<int>>
        let defaultSequence = Inputs.DefaultFlatListAsSeq<int>()
        let widenedSequence = FlatListOracles.defaultStringsAsObjects

        Map.ofArray [|
            "yield! (null sequence)", struct ("items", (fun () -> indexedList { yield! nullSequence } |> ignore))
            "yield! (default flat list)", struct ("items", (fun () -> indexedList { yield! defaultSequence } |> ignore))
            "yield! (default flat list of strings as objects)",
            struct ("items", (fun () -> indexedList { yield! widenedSequence } |> ignore))
            "for (null sequence)",
            struct ("source",
                    (fun () ->
                        indexedList {
                            for item in nullSequence do
                                yield item
                        }
                        |> ignore
                    ))
            "for (default flat list)",
            struct ("source",
                    (fun () ->
                        indexedList {
                            for item in defaultSequence do
                                yield item
                        }
                        |> ignore
                    ))
            "for (default flat list of strings as objects)",
            struct ("source",
                    (fun () ->
                        indexedList {
                            for item in widenedSequence do
                                yield item
                        }
                        |> ignore
                    ))
        |]

    /// The sources of yield! and for that the compiler does not see as a sequence, an array or an indexed list, by the
    /// construct and the shape of the source, with the elements that the expression adds. The rows of the test are the
    /// names: a function has no readable name in a row.
    static let sources : Map<string, struct (int array * (unit -> IndexedList<int>))> =
        let array = [| 1; 2; 3; 4; 5 |]

        let builder () =
            let builder = IndexedList.builder ()
            builder.AddRange [| 6; 7 |]
            builder

        Map.ofArray [|
            "yield! of a span", struct ([| 2; 3 |], (fun () -> indexedList { yield! array.AsSpan (1, 2) }))
            "yield! of a read-only span",
            struct ([| 2; 3; 4 |], (fun () -> indexedList { yield! ReadOnlySpan<int>(array, 1, 3) }))
            "yield! of a memory", struct ([| 3; 4 |], (fun () -> indexedList { yield! array.AsMemory (2, 2) }))
            "yield! of a read-only memory",
            struct ([| 1; 2; 3 |], (fun () -> indexedList { yield! ReadOnlyMemory<int>(array, 0, 3) }))
            "yield! of an empty span", struct ([||], (fun () -> indexedList { yield! Span<int>.Empty }))
            "yield! of an empty read-only span", struct ([||], (fun () -> indexedList { yield! ReadOnlySpan<int>.Empty }))
            "yield! of an empty memory", struct ([||], (fun () -> indexedList { yield! Memory<int>.Empty }))
            "yield! of an empty read-only memory", struct ([||], (fun () -> indexedList { yield! ReadOnlyMemory<int>.Empty }))
            "yield! of a builder", struct ([| 6; 7 |], (fun () -> indexedList { yield! builder () }))
            "for over a span",
            struct ([| 20; 30 |],
                    (fun () -> indexedList {
                        for item in array.AsSpan (1, 2) do
                            yield item * 10
                    }))
            "for over a read-only span",
            struct ([| 10; 20; 30 |],
                    (fun () -> indexedList {
                        for item in ReadOnlySpan<int>(array, 0, 3) do
                            yield item * 10
                    }))
            "for over a memory",
            struct ([| 20; 30; 40 |],
                    (fun () -> indexedList {
                        for item in array.AsMemory (1, 3) do
                            yield item * 10
                    }))
            "for over a read-only memory",
            struct ([| 40; 50 |],
                    (fun () -> indexedList {
                        for item in ReadOnlyMemory<int>(array, 3, 2) do
                            yield item * 10
                    }))
            "for over an empty span",
            struct ([||],
                    (fun () -> indexedList {
                        for item in Span<int>.Empty do
                            yield item
                    }))
            "for over an empty memory",
            struct ([||],
                    (fun () -> indexedList {
                        for item in Memory<int>.Empty do
                            yield item
                    }))
            "yield! of memories between other elements",
            struct ([| 0; 2; 3; 9; 1; 2; 3; 8 |],
                    (fun () ->
                        let memory = ReadOnlyMemory<int> array

                        indexedList {
                            yield 0
                            yield! memory.Slice (1, 2)
                            yield 9
                            yield! memory.Slice (0, 3)
                            yield 8
                        }
                    ))
            "yield! of spans between other elements",
            struct ([| 0; 2; 3; 9 |],
                    (fun () -> indexedList {
                        yield 0
                        yield! array.AsSpan (1, 2)
                        yield 9
                    }))
        |]

    /// The expressions that add the body of another expression, by the place of yield!, with the elements of the result. A
    /// body is a function of the builder: it adds its elements to the elements that the expression has already.
    static let bodies : Map<string, struct (int array * (unit -> IndexedList<int>))> =
        let ce = IndexedListCE ()
        let body = ce.YieldFrom [| 10; 11 |]

        Map.ofArray [|
            "alone", struct ([| 10; 11 |], (fun () -> indexedList { yield! body }))
            "between two elements",
            struct ([| 1; 10; 11; 2 |],
                    (fun () -> indexedList {
                        yield 1
                        yield! body
                        yield 2
                    }))
            "twice in a row",
            struct ([| 10; 11; 10; 11; 3 |],
                    (fun () -> indexedList {
                        yield! body
                        yield! body
                        yield 3
                    }))
            "after an array, an indexed list and a builder",
            struct ([| 1; 2; 3; 4; 10; 11 |],
                    (fun () ->
                        let builder = IndexedList.toBuilder (IndexedList.ofArray [| 4 |])

                        indexedList {
                            yield! [| 1; 2 |]
                            yield! IndexedList.ofArray [| 3 |]
                            yield! builder
                            yield! body
                        }
                    ))
            "in a loop",
            struct ([| 0; 10; 11; 1; 10; 11 |],
                    (fun () -> indexedList {
                        for item in 0..1 do
                            yield item
                            yield! body
                    }))
            "in the branch of a condition",
            struct ([| 5; 10; 11 |],
                    (fun () -> indexedList {
                        yield 5

                        if true then
                            yield! body
                    }))
            "in try with, before another element",
            struct ([| 1; 10; 11; 2 |],
                    (fun () -> indexedList {
                        yield 1

                        try
                            yield! body
                        with _ ->
                            yield -1

                        yield 2
                    }))
        |]
    /// The shapes of the null inputs of yield!, as the rows of their test.
    static member NullYields = nullYields.Keys

    /// The sources that are not a sequence for the compiler, as the rows of their test.
    static member Sources = sources.Keys

    /// The places of yield! of another body, as the rows of their test.
    static member Bodies = bodies.Keys

    /// The constructs and the inputs that take a sequence, as the rows of the test of the sequences that they reject.
    static member SequenceRejections = sequenceRejections.Keys

    [<TestMethod>]
    member _.``an expression without elements is empty`` () =
        let list : IndexedList<int> = indexedList { () }
        Assert.IsTrue (IndexedList.isEmpty list, "indexedList { () } must be empty")

    [<TestMethod>]
    member _.``yield adds the elements in order`` () =
        let list = indexedList {
            yield 1
            yield 2
            yield 3
        }

        CollectionAssert.AreEqual ([| 1; 2; 3 |], IndexedList.toArray list, "indexedList must keep the order of yield")

    [<TestMethod>]
    member _.``implicit yields add the elements in order`` () =
        let list = indexedList {
            1
            2
            3
        }

        CollectionAssert.AreEqual ([| 1; 2; 3 |], IndexedList.toArray list, "indexedList must keep the order of implicit yields")

    [<TestMethod>]
    member _.``yield! adds a sequence, an array, an indexed list and another expression`` () =
        let inner = indexedList { yield 7 }

        let list = indexedList {
            yield! [ 1; 2 ]
            yield! [| 3; 4 |]
            yield! IndexedList.ofArray [| 5; 6 |]
            yield! inner
        }

        CollectionAssert.AreEqual (
            [| 1; 2; 3; 4; 5; 6; 7 |],
            IndexedList.toArray list,
            "indexedList must add the elements of yield!"
        )

    [<TestMethod; DynamicData(nameof IndexedListComputationExpressionTests.Sources)>]
    member _.``yield! and for take spans, memories and builders`` (name : string) =
        let struct (expected, expression) = sources[name]

        CollectionAssert.AreEqual (
            expected,
            IndexedList.toArray (expression ()),
            $"indexedList must add the elements with %s{name}"
        )

    [<TestMethod; DynamicData(nameof IndexedListComputationExpressionTests.Bodies)>]
    member _.``yield! of another body adds to the elements that the expression has`` (place : string) =
        let struct (expected, expression) = bodies[place]

        CollectionAssert.AreEqual (
            expected,
            IndexedList.toArray (expression ()),
            $"yield! of another body %s{place} must keep the elements of the expression"
        )

    [<TestMethod>]
    member _.``the builder that yield! gets holds the elements that were added before`` () =
        let counts = ResizeArray<int>()
        let targets = ResizeArray<IndexedList<int>.Builder>()

        let probe (builder : IndexedList<int>.Builder) =
            counts.Add builder.Count
            targets.Add builder

        let list = indexedList {
            yield! probe
            yield 1
            yield 2
            yield! probe
            yield! [| 3; 4; 5 |]
            yield! probe
        }

        CollectionAssert.AreEqual ([| 0; 2; 5 |], counts.ToArray (), "each part must receive the one builder of the expression")
        Assert.AreSame (targets[0], targets[1], "the second probe must get the instance that the first one got")
        Assert.AreSame (targets[0], targets[2], "the third probe must get the instance that the first one got")
        CollectionAssert.AreEqual ([| 1; 2; 3; 4; 5 |], IndexedList.toArray list, "the parts must not replace the elements")

    [<TestMethod>]
    member _.``a change of a builder after yield! does not change the list`` () =
        let builder = IndexedList.toBuilder (IndexedList.ofArray [| 1; 2 |])
        let list = indexedList { yield! builder }
        builder.Add 3
        CollectionAssert.AreEqual ([| 1; 2 |], IndexedList.toArray list, "the list must hold the elements of the time of yield!")

    [<TestMethod; DynamicData(nameof IndexedListComputationExpressionTests.NullYields)>]
    member _.``yield! rejects a null input with the name of its parameter`` (shape : string) =
        FlatListAssert.RejectsNull (
            $"indexedList with a null %s{shape} in yield!",
            "items",
            (fun () -> nullYields[shape]() |> ignore)
        )

    [<TestMethod; DynamicData(nameof IndexedListComputationExpressionTests.SequenceRejections)>]
    member _.``yield! and for reject a null sequence, a default flat list and a default flat list of strings`` (name : string) =
        let struct (paramName, expression) = sequenceRejections[name]
        FlatListAssert.RejectsNull ($"indexedList with %s{name}", paramName, expression)

    [<TestMethod>]
    member _.``yield! and for take a flat list of strings that is not default as a sequence of objects`` () =
        let widened = FlatListOracles.stringsAsObjects (FlatList.ofArray [| "a"; "b" |])

        let list = indexedList {
            yield! widened

            for item in widened do
                yield item
        }

        CollectionAssert.AreEqual (
            [| "a" :> obj; "b" :> obj; "a" :> obj; "b" :> obj |],
            IndexedList.toArray list,
            "indexedList must take the elements of a flat list of strings as objects in yield! and for"
        )

    [<TestMethod>]
    member _.``for adds the elements of the body for each item`` () =
        let list = indexedList {
            for item in 1..3 do
                yield item * 10
        }

        CollectionAssert.AreEqual (
            [| 10; 20; 30 |],
            IndexedList.toArray list,
            "indexedList must run the body of for for each item"
        )

    [<TestMethod>]
    member _.``while adds the elements while the guard holds`` () =
        let mutable count = 0

        let list = indexedList {
            while count < 3 do
                count <- count + 1
                yield count
        }

        CollectionAssert.AreEqual (
            [| 1; 2; 3 |],
            IndexedList.toArray list,
            "indexedList must run the body of while while the guard holds"
        )

    [<TestMethod>]
    member _.``if without else and following elements combine`` () =
        let list = indexedList {
            if false then
                yield 0

            yield 1

            if true then
                yield 2
        }

        CollectionAssert.AreEqual (
            [| 1; 2 |],
            IndexedList.toArray list,
            "indexedList must combine conditional and plain elements"
        )

    [<TestMethod>]
    member _.``try with adds the elements of the handler after an exception`` () =
        let list = indexedList {
            try
                yield 1
                failwith "fails"
            with _ ->
                yield 2
        }

        CollectionAssert.AreEqual (
            [| 1; 2 |],
            IndexedList.toArray list,
            "indexedList must keep the elements before the exception and add the handler's"
        )

    [<TestMethod>]
    member _.``try finally runs the compensation`` () =
        let mutable compensated = false
        let mutable compensatedInBody = false

        let list = indexedList {
            try
                yield 1
                compensatedInBody <- compensated
            finally
                compensated <- true
        }

        Assert.IsFalse (compensatedInBody, "indexedList must not run the compensation of try finally before the end of the body")
        Assert.IsTrue (compensated, "indexedList must run the compensation of try finally")
        CollectionAssert.AreEqual (
            [| 1 |],
            IndexedList.toArray list,
            "indexedList must keep the elements of the body of try finally"
        )

    [<TestMethod>]
    member _.``use disposes the resource after the body`` () =
        let mutable disposed = false
        let mutable disposedInBody = false

        let list = indexedList {
            use _resource = {
                new IDisposable with
                    member _.Dispose () = disposed <- true
            }

            yield 1
            disposedInBody <- disposed
        }

        Assert.IsFalse (disposedInBody, "indexedList must not dispose the resource of use before the end of the body")
        Assert.IsTrue (disposed, "indexedList must dispose the resource of use")
        CollectionAssert.AreEqual ([| 1 |], IndexedList.toArray list, "indexedList must keep the elements of the body of use")

    [<TestMethod; Timeout 5000; DynamicData(nameof LongLists.Kinds, typeof<LongLists>)>]
    member _.``yield! copies a long list before the BCL builds the tree`` (kind : string) =
        let list = indexedList {
            yield "first" :> obj
            yield! LongLists.Create kind
        }

        CollectionAssert.AreEqual (
            Array.append [| "first" |] LongLists.Elements,
            IndexedList.toArray list,
            "indexedList must keep the elements of a long list in yield! in order, after the elements before it"
        )
