namespace FSharp.Collections.Immutable.Tests

open System
open System.Collections.Generic
open Microsoft.VisualStudio.TestTools.UnitTesting

/// <summary>The overloads of a function of <c>Seq</c> that gives a map, one for each shape of the bindings.</summary>
[<NoComparison; NoEquality>]
type SeqModuleMapOps<'Map> = {
    Name : string
    OfPairs : seq<KeyValuePair<int, string>> -> 'Map
    OfTuples : seq<int * string> -> 'Map
    OfStructTuples : seq<struct (int * string)> -> 'Map
}

/// <summary>
/// The contract of a function of <c>Seq</c> that gives a map: each overload ends a pipeline with the map of the bindings,
/// a later binding of a key replacing an earlier one as in
/// <see cref="T:Microsoft.FSharp.Collections.MapModule"/>, a map of its kind comes back as it is, and a
/// <see langword="null"/> sequence is rejected.
/// </summary>
[<AbstractClass>]
type SeqModuleMapContract<'Map when 'Map :> seq<KeyValuePair<int, string>> and 'Map : not struct> (ops : SeqModuleMapOps<'Map>) =

    let bindings (map : 'Map) =
        (map :> seq<KeyValuePair<int, string>>)
        |> Seq.map (fun pair -> struct (pair.Key, pair.Value))
        |> Seq.sort
        |> Seq.toArray

    let expected (input : struct (int * string) array) =
        input
        |> Seq.map (fun struct (key, value) -> key, value)
        |> Map.ofSeq
        |> Seq.map (fun pair -> struct (pair.Key, pair.Value))
        |> Seq.toArray

    let check (input : struct (int * string) array) (map : 'Map) (shape : string) =
        Assert.AreSequenceEqual (expected input, bindings map, $"%s{ops.Name} must give the map of the %s{shape}")

    let rejectsNull (shape : string) (action : unit -> unit) =
        let thrown =
            Assert.Throws<ArgumentNullException>(Action action, $"%s{ops.Name} must reject a null sequence of %s{shape}")

        Assert.AreEqual<string | null>("elements", thrown.ParamName, $"%s{ops.Name} must name the sequence of %s{shape}")

    /// The inputs of the map contracts and one that repeats a key.
    static member Rows = seq {
        yield! MapInputs.All
        [| struct (1, "first"); struct (2, "second"); struct (1, "third") |]
    }

    [<TestMethod; DynamicData(nameof SeqModuleMapContract<'Map>.Rows)>]
    member _.``Ends a pipeline of key/value pairs`` (input : struct (int * string) array) =
        let map =
            input
            |> Seq.map (fun struct (key, value) -> KeyValuePair (key, value))
            |> ops.OfPairs

        check input map "key/value pairs"

    [<TestMethod; DynamicData(nameof SeqModuleMapContract<'Map>.Rows)>]
    member _.``Ends a pipeline of reference tuples`` (input : struct (int * string) array) =
        let map =
            input
            |> Seq.map (fun struct (key, value) -> key, value)
            |> ops.OfTuples

        check input map "reference tuples"

    [<TestMethod; DynamicData(nameof SeqModuleMapContract<'Map>.Rows)>]
    member _.``Ends a pipeline of struct tuples`` (input : struct (int * string) array) =
        let map = input |> Seq.map id |> ops.OfStructTuples

        check input map "struct tuples"

    [<TestMethod>]
    member _.``Returns a map of its kind as it is`` () =
        let source = ops.OfStructTuples MapInputs.Several

        Assert.AreSame (source, ops.OfPairs (source :> seq<KeyValuePair<int, string>>), $"%s{ops.Name} must not copy such a map")

    [<TestMethod>]
    member _.``Rejects a null sequence of each shape`` () =
        rejectsNull "key/value pairs" (fun () -> ops.OfPairs Unchecked.defaultof<_> |> ignore)
        rejectsNull "reference tuples" (fun () -> ops.OfTuples Unchecked.defaultof<_> |> ignore)
        rejectsNull "struct tuples" (fun () -> ops.OfStructTuples Unchecked.defaultof<_> |> ignore)
