namespace FSharp.Collections.Immutable.Tests

open System
open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The `queue { }` computation expression.
[<TestClass; QueueTestCategory; ComputationExpressionTestCategory>]
type QueueComputationExpressionTests () =

    /// The expressions that give yield! a null input, by the shape of the input. The rows of the test are the names: a
    /// function has no readable name in a row.
    static let nullYields : Map<string, unit -> Queue<int>> =
        Map.ofArray [|
            "sequence", (fun () -> queue { yield! Unchecked.defaultof<seq<int>> })
            "array", (fun () -> queue { yield! Unchecked.defaultof<int array> })
            "queue", (fun () -> queue { yield! Unchecked.defaultof<Queue<int>> })
        |]

    /// The sequences that yield! and for reject, by the construct and the input, with the parameter that names the input and
    /// the expression. A default flat list converts to a sequence without a check and fails when the sequence is enumerated,
    /// and the flat list of strings is a sequence of objects, which a type test for the flat list of objects does not see.
    static let sequenceRejections : Map<string, struct (string * (unit -> unit))> =
        let nullSequence = Unchecked.defaultof<seq<int>>
        let defaultSequence = Inputs.DefaultFlatListAsSeq<int>()
        let widenedSequence = FlatListOracles.defaultStringsAsObjects

        Map.ofArray [|
            "yield! (null sequence)", struct ("items", (fun () -> queue { yield! nullSequence } |> ignore))
            "yield! (default flat list)", struct ("items", (fun () -> queue { yield! defaultSequence } |> ignore))
            "yield! (default flat list of strings as objects)",
            struct ("items", (fun () -> queue { yield! widenedSequence } |> ignore))
            "for (null sequence)",
            struct ("source",
                    (fun () ->
                        queue {
                            for item in nullSequence do
                                yield item
                        }
                        |> ignore
                    ))
            "for (default flat list)",
            struct ("source",
                    (fun () ->
                        queue {
                            for item in defaultSequence do
                                yield item
                        }
                        |> ignore
                    ))
            "for (default flat list of strings as objects)",
            struct ("source",
                    (fun () ->
                        queue {
                            for item in widenedSequence do
                                yield item
                        }
                        |> ignore
                    ))
        |]

    /// The sources of yield! and for that the compiler does not see as a sequence, an array or a queue, by the construct and
    /// the shape of the source, with the elements that the expression adds. The rows of the test are the names: a function
    /// has no readable name in a row.
    static let sources : Map<string, struct (int array * (unit -> Queue<int>))> =
        let array = [| 1; 2; 3; 4; 5 |]

        Map.ofArray [|
            "yield! of a span", struct ([| 2; 3 |], (fun () -> queue { yield! array.AsSpan (1, 2) }))
            "yield! of a read-only span", struct ([| 2; 3; 4 |], (fun () -> queue { yield! ReadOnlySpan<int>(array, 1, 3) }))
            "yield! of a memory", struct ([| 3; 4 |], (fun () -> queue { yield! array.AsMemory (2, 2) }))
            "yield! of a read-only memory", struct ([| 1; 2; 3 |], (fun () -> queue { yield! ReadOnlyMemory<int>(array, 0, 3) }))
            "yield! of an empty span", struct ([||], (fun () -> queue { yield! Span<int>.Empty }))
            "yield! of an empty read-only span", struct ([||], (fun () -> queue { yield! ReadOnlySpan<int>.Empty }))
            "yield! of an empty memory", struct ([||], (fun () -> queue { yield! Memory<int>.Empty }))
            "yield! of an empty read-only memory", struct ([||], (fun () -> queue { yield! ReadOnlyMemory<int>.Empty }))
            "for over a span",
            struct ([| 20; 30 |],
                    (fun () -> queue {
                        for item in array.AsSpan (1, 2) do
                            yield item * 10
                    }))
            "for over a read-only span",
            struct ([| 10; 20; 30 |],
                    (fun () -> queue {
                        for item in ReadOnlySpan<int>(array, 0, 3) do
                            yield item * 10
                    }))
            "for over a memory",
            struct ([| 20; 30; 40 |],
                    (fun () -> queue {
                        for item in array.AsMemory (1, 3) do
                            yield item * 10
                    }))
            "for over a read-only memory",
            struct ([| 40; 50 |],
                    (fun () -> queue {
                        for item in ReadOnlyMemory<int>(array, 3, 2) do
                            yield item * 10
                    }))
            "for over an empty span",
            struct ([||],
                    (fun () -> queue {
                        for item in Span<int>.Empty do
                            yield item
                    }))
            "for over an empty memory",
            struct ([||],
                    (fun () -> queue {
                        for item in Memory<int>.Empty do
                            yield item
                    }))
            "yield! of memories between other elements",
            struct ([| 0; 2; 3; 9; 1; 4; 8 |],
                    (fun () ->
                        let memory = ReadOnlyMemory<int> array

                        queue {
                            yield 0
                            yield! memory.Slice (1, 2)
                            yield 9
                            yield! [| 1; 4 |].AsMemory()
                            yield 8
                        }
                    ))
            "yield! of spans between other elements",
            struct ([| 0; 2; 3; 9 |],
                    (fun () -> queue {
                        yield 0
                        yield! array.AsSpan (1, 2)
                        yield 9
                    }))
        |]

    /// The expressions that add the body of another expression, by the place of yield!, with the elements of the result. A
    /// body is a function of what the expression collects in: it adds its elements to the ones that are there already.
    static let bodies : Map<string, struct (int array * (unit -> Queue<int>))> =
        let ce = QueueCE ()
        let body = ce.YieldFrom [| 10; 11 |]

        Map.ofArray [|
            "alone", struct ([| 10; 11 |], (fun () -> queue { yield! body }))
            "between two elements",
            struct ([| 1; 10; 11; 2 |],
                    (fun () -> queue {
                        yield 1
                        yield! body
                        yield 2
                    }))
            "after an array and a sequence",
            struct ([| 1; 2; 3; 10; 11 |],
                    (fun () -> queue {
                        yield! [| 1; 2 |]
                        yield! Seq.singleton 3
                        yield! body
                    }))
            "in a loop",
            struct ([| 0; 10; 11; 1; 10; 11 |],
                    (fun () -> queue {
                        for item in 0..1 do
                            yield item
                            yield! body
                    }))
            "in the branch of a condition",
            struct ([| 5; 10; 11 |],
                    (fun () -> queue {
                        yield 5

                        if true then
                            yield! body
                    }))
            "in try with, before another element",
            struct ([| 1; 10; 11; 2 |],
                    (fun () -> queue {
                        yield 1

                        try
                            yield! body
                        with _ ->
                            yield -1

                        yield 2
                    }))
        |]

    /// The sources that are not a sequence for the compiler, as the rows of their test.
    static member Sources = sources.Keys

    /// The places of yield! of another body, as the rows of their test.
    static member Bodies = bodies.Keys

    /// The shapes of the null inputs of yield!, as the rows of their test.
    static member NullYields = nullYields.Keys

    /// The constructs and the inputs that take a sequence, as the rows of the test of the sequences that they reject.
    static member SequenceRejections = sequenceRejections.Keys

    [<TestMethod; DynamicData(nameof QueueComputationExpressionTests.Sources)>]
    member _.``yield! and for take spans and memories`` (name : string) =
        let struct (expected, expression) = sources[name]

        CollectionAssert.AreEqual (expected, Queue.toArray (expression ()), $"queue must add the elements with %s{name}")

    [<TestMethod; DynamicData(nameof QueueComputationExpressionTests.Bodies)>]
    member _.``yield! of another body adds to the elements that the expression has`` (place : string) =
        let struct (expected, expression) = bodies[place]

        CollectionAssert.AreEqual (
            expected,
            Queue.toArray (expression ()),
            $"yield! of another body %s{place} must keep the elements of the expression"
        )

    [<TestMethod>]
    member _.``what yield! gets holds the elements that were added before`` () =
        let counts = ResizeArray<int>()
        let targets = ResizeArray<ResizeArray<int>>()

        let probe (collected : ResizeArray<int>) =
            counts.Add collected.Count
            targets.Add collected

        let result = queue {
            yield! probe
            yield 1
            yield 2
            yield! probe
            yield! [| 3; 4; 5 |]
            yield! probe
        }

        CollectionAssert.AreEqual ([| 0; 2; 5 |], counts.ToArray (), "each part must receive what the parts before it filled")
        Assert.AreSame (targets[0], targets[1], "the second probe must get the instance that the first one got")
        Assert.AreSame (targets[0], targets[2], "the third probe must get the instance that the first one got")
        CollectionAssert.AreEqual ([| 1; 2; 3; 4; 5 |], Queue.toArray result, "the parts must not replace the elements")

    [<TestMethod>]
    member _.``an expression without elements is empty`` () =
        let empty : Queue<int> = queue { () }
        Assert.IsTrue (Queue.isEmpty empty, "queue { () } must be empty")

    [<TestMethod>]
    member _.``yield adds the elements in order, the first one leaves first`` () =
        let built = queue {
            yield 1
            yield 2
            yield 3
        }

        CollectionAssert.AreEqual ([| 1; 2; 3 |], Queue.toArray built, "queue must keep the order of yield")
        Assert.AreEqual<int>(1, Queue.head built, "queue must let the first yielded element leave first")

    [<TestMethod>]
    member _.``implicit yields add the elements in order`` () =
        let built = queue {
            1
            2
            3
        }

        CollectionAssert.AreEqual ([| 1; 2; 3 |], Queue.toArray built, "queue must keep the order of implicit yields")

    [<TestMethod>]
    member _.``yield! adds a sequence, an array, a queue and another expression`` () =
        let inner = queue { yield 7 }

        let built = queue {
            yield! [ 1; 2 ]
            yield! [| 3; 4 |]
            yield! Queue.ofArray [| 5; 6 |]
            yield! inner
        }

        CollectionAssert.AreEqual ([| 1; 2; 3; 4; 5; 6; 7 |], Queue.toArray built, "queue must add the elements of yield!")

    [<TestMethod; DynamicData(nameof QueueComputationExpressionTests.NullYields)>]
    member _.``yield! rejects a null input with the name of its parameter`` (shape : string) =
        let ex =
            Assert.ThrowsExactly<ArgumentNullException>(
                Action (fun () -> nullYields[shape]() |> ignore),
                $"queue must reject a null %s{shape} in yield!"
            )

        Assert.AreEqual<string | null>("items", ex.ParamName, $"queue must name the parameter of the null %s{shape}")

    [<TestMethod; DynamicData(nameof QueueComputationExpressionTests.SequenceRejections)>]
    member _.``yield! and for reject a null sequence, a default flat list and a default flat list of strings`` (name : string) =
        let struct (paramName, expression) = sequenceRejections[name]
        FlatListAssert.RejectsNull ($"queue with %s{name}", paramName, expression)

    [<TestMethod>]
    member _.``yield! and for take a flat list of strings that is not default as a sequence of objects`` () =
        let widened = FlatListOracles.stringsAsObjects (FlatList.ofArray [| "a"; "b" |])

        let built = queue {
            yield! widened

            for item in widened do
                yield item
        }

        CollectionAssert.AreEqual (
            [| box "a"; box "b"; box "a"; box "b" |],
            Queue.toArray built,
            "queue must take the elements of a flat list of strings as objects in yield! and for"
        )

    [<TestMethod>]
    member _.``for adds the elements of the body for each item`` () =
        let built = queue {
            for item in 1..3 do
                yield item * 10
        }

        CollectionAssert.AreEqual ([| 10; 20; 30 |], Queue.toArray built, "queue must run the body of for for each item")

    [<TestMethod>]
    member _.``while adds the elements while the guard holds`` () =
        let mutable count = 0

        let built = queue {
            while count < 3 do
                count <- count + 1
                yield count
        }

        CollectionAssert.AreEqual ([| 1; 2; 3 |], Queue.toArray built, "queue must run the body of while while the guard holds")

    [<TestMethod>]
    member _.``if without else and following elements combine`` () =
        let built = queue {
            if false then
                yield 0

            yield 1

            if true then
                yield 2
        }

        CollectionAssert.AreEqual ([| 1; 2 |], Queue.toArray built, "queue must combine conditional and plain elements")

    [<TestMethod>]
    member _.``try with adds the elements of the handler after an exception`` () =
        let built = queue {
            try
                yield 1
                failwith "fails"
            with _ ->
                yield 2
        }

        CollectionAssert.AreEqual (
            [| 1; 2 |],
            Queue.toArray built,
            "queue must keep the elements before the exception and add the handler's"
        )

    [<TestMethod>]
    member _.``try finally runs the compensation`` () =
        let mutable compensated = false
        let mutable compensatedInBody = false

        let built = queue {
            try
                yield 1
                compensatedInBody <- compensated
            finally
                compensated <- true
        }

        Assert.IsFalse (compensatedInBody, "queue must not run the compensation of try finally before the end of the body")
        Assert.IsTrue (compensated, "queue must run the compensation of try finally")
        CollectionAssert.AreEqual ([| 1 |], Queue.toArray built, "queue must keep the elements of the body of try finally")

    [<TestMethod>]
    member _.``use disposes the resource after the body`` () =
        let mutable disposed = false
        let mutable disposedInBody = false

        let built = queue {
            use _resource = {
                new IDisposable with
                    member _.Dispose () = disposed <- true
            }

            yield 1
            disposedInBody <- disposed
        }

        Assert.IsFalse (disposedInBody, "queue must not dispose the resource of use before the end of the body")
        Assert.IsTrue (disposed, "queue must dispose the resource of use")
        CollectionAssert.AreEqual ([| 1 |], Queue.toArray built, "queue must keep the elements of the body of use")
