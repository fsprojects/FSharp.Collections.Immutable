namespace FSharp.Collections.Immutable.Tests

open System
open System.Collections.Generic
open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The `hashSet { }` computation expression and the builders with a comparer.
[<TestClass; HashSetTestCategory; ComputationExpressionTestCategory>]
type HashSetComputationExpressionTests () =

    /// The elements of a hash set, sorted in the order of F# generic comparison.
    static let sorted (set : HashSet<'T>) = HashSet.toArray set |> Array.sort

    /// <summary>
    /// The expressions that reject their input, by name, with the parameter that names the input and the expression.
    /// </summary>
    /// <remarks>
    /// A default flat list converts to a sequence without a check and fails when the sequence is enumerated, and a null
    /// input reaches <c>UnionWith</c>, which names its own parameter. Each expression rejects its input
    /// when the buffer is created, not when the expression runs.
    /// </remarks>
    static let rejections : Map<string, struct (string * (unit -> unit))> =
        let nullElements = Unchecked.defaultof<seq<int>>
        let defaultElements = Unchecked.defaultof<FlatList<int>> :> seq<int>

        // The flat list of strings is a sequence of objects, which a type test for the flat list of objects does not see
        let widenedElements = FlatListOracles.defaultStringsAsObjects

        Map.ofArray [|
            "yield! (null sequence)", struct ("items", (fun () -> hashSet { yield! nullElements } |> ignore))
            "yield! (default flat list)", struct ("items", (fun () -> hashSet { yield! defaultElements } |> ignore))
            "yield! (default flat list of strings as objects)",
            struct ("items", (fun () -> hashSet { yield! widenedElements } |> ignore))
            "yield! (null array)", struct ("items", (fun () -> hashSet { yield! Unchecked.defaultof<int array> } |> ignore))
            "yield! (null hash set)",
            struct ("items",
                    (fun () ->
                        hashSet { yield! Unchecked.defaultof<HashSet<int>> }
                        |> ignore
                    ))
            "for (null sequence)",
            struct ("source",
                    (fun () ->
                        hashSet {
                            for item in nullElements do
                                yield item
                        }
                        |> ignore
                    ))
            "for (default flat list)",
            struct ("source",
                    (fun () ->
                        hashSet {
                            for item in defaultElements do
                                yield item
                        }
                        |> ignore
                    ))
            "for (default flat list of strings as objects)",
            struct ("source",
                    (fun () ->
                        hashSet {
                            for item in widenedElements do
                                yield item
                        }
                        |> ignore
                    ))
        |]

    /// The sources of yield! and for that the compiler does not see as a sequence, an array or a set, by the construct and
    /// the shape of the source, with the elements that the expression adds. The rows of the test are the names: a function
    /// has no readable name in a row.
    static let sources : Map<string, struct (int array * (unit -> HashSet<int>))> =
        let array = [| 1; 2; 3; 4; 5 |]

        Map.ofArray [|
            "yield! of a span", struct ([| 2; 3 |], (fun () -> hashSet { yield! array.AsSpan (1, 2) }))
            "yield! of a read-only span", struct ([| 2; 3; 4 |], (fun () -> hashSet { yield! ReadOnlySpan<int>(array, 1, 3) }))
            "yield! of a memory", struct ([| 3; 4 |], (fun () -> hashSet { yield! array.AsMemory (2, 2) }))
            "yield! of a read-only memory",
            struct ([| 1; 2; 3 |], (fun () -> hashSet { yield! ReadOnlyMemory<int>(array, 0, 3) }))
            "yield! of an empty span", struct ([||], (fun () -> hashSet { yield! Span<int>.Empty }))
            "yield! of an empty read-only span", struct ([||], (fun () -> hashSet { yield! ReadOnlySpan<int>.Empty }))
            "yield! of an empty memory", struct ([||], (fun () -> hashSet { yield! Memory<int>.Empty }))
            "yield! of an empty read-only memory", struct ([||], (fun () -> hashSet { yield! ReadOnlyMemory<int>.Empty }))
            "for over a span",
            struct ([| 20; 30 |],
                    (fun () -> hashSet {
                        for item in array.AsSpan (1, 2) do
                            yield item * 10
                    }))
            "for over a read-only span",
            struct ([| 10; 20; 30 |],
                    (fun () -> hashSet {
                        for item in ReadOnlySpan<int>(array, 0, 3) do
                            yield item * 10
                    }))
            "for over a memory",
            struct ([| 20; 30; 40 |],
                    (fun () -> hashSet {
                        for item in array.AsMemory (1, 3) do
                            yield item * 10
                    }))
            "for over a read-only memory",
            struct ([| 40; 50 |],
                    (fun () -> hashSet {
                        for item in ReadOnlyMemory<int>(array, 3, 2) do
                            yield item * 10
                    }))
            "for over an empty span",
            struct ([||],
                    (fun () -> hashSet {
                        for item in Span<int>.Empty do
                            yield item
                    }))
            "for over an empty memory",
            struct ([||],
                    (fun () -> hashSet {
                        for item in Memory<int>.Empty do
                            yield item
                    }))
            "yield! of memories between other elements",
            struct ([| 0; 2; 3; 9; 1; 4; 8 |],
                    (fun () ->
                        let memory = ReadOnlyMemory<int> array

                        hashSet {
                            yield 0
                            yield! memory.Slice (1, 2)
                            yield 9
                            yield! [| 1; 4 |].AsMemory()
                            yield 8
                        }
                    ))
            "yield! of spans between other elements",
            struct ([| 0; 2; 3; 9 |],
                    (fun () -> hashSet {
                        yield 0
                        yield! array.AsSpan (1, 2)
                        yield 9
                    }))
        |]

    /// The expressions that add the body of another expression, by the place of yield!, with the elements of the result. A
    /// body is a function of what the expression collects in: it adds its elements to the ones that are there already.
    static let bodies : Map<string, struct (int array * (unit -> HashSet<int>))> =
        let ce = HashSetCE<int>()
        let body = ce.YieldFrom [| 10; 11 |]

        Map.ofArray [|
            "alone", struct ([| 10; 11 |], (fun () -> hashSet { yield! body }))
            "between two elements",
            struct ([| 1; 10; 11; 2 |],
                    (fun () -> hashSet {
                        yield 1
                        yield! body
                        yield 2
                    }))
            "after an array and a sequence",
            struct ([| 1; 2; 3; 10; 11 |],
                    (fun () -> hashSet {
                        yield! [| 1; 2 |]
                        yield! Seq.singleton 3
                        yield! body
                    }))
            "in a loop",
            struct ([| 0; 10; 11; 1; 10; 11 |],
                    (fun () -> hashSet {
                        for item in 0..1 do
                            yield item
                            yield! body
                    }))
            "in the branch of a condition",
            struct ([| 5; 10; 11 |],
                    (fun () -> hashSet {
                        yield 5

                        if true then
                            yield! body
                    }))
            "in try with, before another element",
            struct ([| 1; 10; 11; 2 |],
                    (fun () -> hashSet {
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

    /// The names of the expressions that reject their input, as rows.
    static member Rejections = rejections.Keys

    [<TestMethod; DynamicData(nameof HashSetComputationExpressionTests.Sources)>]
    member _.``yield! and for take spans and memories`` (name : string) =
        let struct (expected, expression) = sources[name]

        CollectionAssert.AreEqual (
            expected |> Array.distinct |> Array.sort,
            HashSet.toArray (expression ()) |> Array.sort,
            $"hashSet must add the elements with %s{name}"
        )

    [<TestMethod; DynamicData(nameof HashSetComputationExpressionTests.Bodies)>]
    member _.``yield! of another body adds to the elements that the expression has`` (place : string) =
        let struct (expected, expression) = bodies[place]

        CollectionAssert.AreEqual (
            expected |> Array.distinct |> Array.sort,
            HashSet.toArray (expression ()) |> Array.sort,
            $"yield! of another body %s{place} must keep the elements of the expression"
        )

    [<TestMethod>]
    member _.``what yield! gets holds the elements that were added before`` () =
        let counts = ResizeArray<int>()
        let targets = ResizeArray<HashSet<int>.Builder>()

        let probe (collected : HashSet<int>.Builder) =
            counts.Add collected.Count
            targets.Add collected

        let result = hashSet {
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
        CollectionAssert.AreEqual (
            [| 1; 2; 3; 4; 5 |],
            HashSet.toArray result |> Array.sort,
            "the parts must not replace the elements"
        )

    [<TestMethod>]
    member _.``an expression without elements is empty`` () =
        let set : HashSet<int> = hashSet { () }
        Assert.IsTrue (HashSet.isEmpty set, "hashSet { () } must be empty")

    [<TestMethod>]
    member _.``yield adds each distinct element once`` () =
        let set = hashSet {
            yield 1
            yield 2
            yield 1
        }

        CollectionAssert.AreEqual ([| 1; 2 |], sorted set, "hashSet must add each distinct element once")

    [<TestMethod>]
    member _.``implicit yields add the elements`` () =
        let set = hashSet {
            3
            1
            2
        }

        CollectionAssert.AreEqual ([| 1; 2; 3 |], sorted set, "hashSet must add the elements of implicit yields")

    [<TestMethod>]
    member _.``yield! adds a sequence, an array, a hash set and another expression`` () =
        let inner = hashSet { yield 7 }

        let set = hashSet {
            // A list is the sequence that the overload of sequences takes
            yield! [ 1; 2 ]
            yield! [| 3; 4 |]
            yield! HashSet.ofArray [| 5; 6; 1 |]
            yield! inner
        }

        CollectionAssert.AreEqual ([| 1..7 |], sorted set, "hashSet must add the elements of yield!")

    [<TestMethod; DynamicData(nameof HashSetComputationExpressionTests.Rejections)>]
    member _.``yield! and for reject a null input and a default flat list given as a sequence`` (name : string) =
        let struct (paramName, actual) = rejections[name]
        FlatListAssert.RejectsNull ($"hashSet {{ %s{name} }}", paramName, actual)

    [<TestMethod>]
    member _.``yield! and for take a flat list of strings that is not default as a sequence of objects`` () =
        let widened = FlatListOracles.stringsAsObjects (FlatList.ofArray [| "a"; "b" |])

        let set = hashSet {
            yield! widened

            for item in widened do
                yield item
        }

        CollectionAssert.AreEquivalent (
            [| ("a" :> obj); ("b" :> obj) |],
            HashSet.toArray set,
            "hashSet must take the elements of a flat list of strings as objects in yield! and for"
        )

    [<TestMethod>]
    member _.``for adds the elements of the body for each item`` () =
        let set = hashSet {
            for item in -2 .. 2 do
                yield item * item
        }

        CollectionAssert.AreEqual ([| 0; 1; 4 |], sorted set, "hashSet must run the body of for for each item")

    [<TestMethod>]
    member _.``while adds the elements while the guard holds`` () =
        let mutable count = 0

        let set = hashSet {
            while count < 3 do
                count <- count + 1
                yield count
        }

        CollectionAssert.AreEqual ([| 1; 2; 3 |], sorted set, "hashSet must run the body of while while the guard holds")

    [<TestMethod>]
    member _.``if without else and following elements combine`` () =
        let set = hashSet {
            if false then
                yield 0

            yield 1

            if true then
                yield 2
        }

        CollectionAssert.AreEqual ([| 1; 2 |], sorted set, "hashSet must combine conditional and plain elements")

    [<TestMethod>]
    member _.``try with adds the elements of the handler after an exception`` () =
        let set = hashSet {
            try
                yield 1
                failwith "fails"
            with _ ->
                yield 2
        }

        CollectionAssert.AreEqual (
            [| 1; 2 |],
            sorted set,
            "hashSet must keep the elements before the exception and add the handler's"
        )

    [<TestMethod>]
    member _.``try finally runs the compensation`` () =
        let mutable compensated = false
        let mutable compensatedInBody = false

        let set = hashSet {
            try
                yield 1
                compensatedInBody <- compensated
            finally
                compensated <- true
        }

        Assert.IsFalse (compensatedInBody, "hashSet must not run the compensation of try finally before the end of the body")
        Assert.IsTrue (compensated, "hashSet must run the compensation of try finally")
        CollectionAssert.AreEqual ([| 1 |], sorted set, "hashSet must keep the elements of the body of try finally")

    [<TestMethod>]
    member _.``use disposes the resource after the body`` () =
        let mutable disposed = false
        let mutable disposedInBody = false

        let set = hashSet {
            use _resource = {
                new IDisposable with
                    member _.Dispose () = disposed <- true
            }

            yield 1
            disposedInBody <- disposed
        }

        Assert.IsFalse (disposedInBody, "hashSet must not dispose the resource of use before the end of the body")
        Assert.IsTrue (disposed, "hashSet must dispose the resource of use")
        CollectionAssert.AreEqual ([| 1 |], sorted set, "hashSet must keep the elements of the body of use")

    [<TestMethod>]
    member _.``hashSet compares with the default comparer`` () =
        let set = hashSet {
            "apple"
            "APPLE"
        }

        Assert.AreSame (
            EqualityComparer<string>.Default :> IEqualityComparer<string>,
            HashSet.comparer set,
            "hashSet must compare with the default comparer"
        )

        Assert.HasCount (2, set, "hashSet must tell the case apart")

    [<TestMethod>]
    member _.``a builder with a comparer builds hash sets that compare with it`` () =
        let ignoreCase : IEqualityComparer<string> = StringComparer.OrdinalIgnoreCase

        let set = HashSetCE ignoreCase {
            "apple"
            "APPLE"
            "Banana"
        }

        Assert.AreSame (ignoreCase, HashSet.comparer set, "HashSetCE must build hash sets with its comparer")
        CollectionAssert.AreEqual (
            [| "Banana"; "apple" |],
            sorted set,
            "HashSetCE must keep the first of the elements equal in its comparer"
        )

    [<TestMethod>]
    member _.``a builder rejects a null comparer when it is created`` () =
        let ex =
            Assert.ThrowsExactly<ArgumentNullException>(
                Action (fun () ->
                    HashSetCE (Unchecked.defaultof<IEqualityComparer<string>>)
                    |> ignore
                ),
                "HashSetCE must reject a null comparer"
            )

        Assert.AreEqual<string | null>("comparer", ex.ParamName, "HashSetCE must name the parameter comparer")
