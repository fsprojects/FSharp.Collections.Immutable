namespace FSharp.Collections.Immutable.Tests

open System
open System.Runtime.InteropServices
open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The functions of the `Seq` module that give a flat list.
[<TestClass; FlatListTestCategory>]
type FlatListSeqTests () =

    [<TestMethod; DynamicData(nameof Inputs.All, typeof<Inputs>)>]
    member _.``toFlatList ends a pipeline with the elements of the sequence`` (input : int array) =
        let result = input |> Seq.map id |> Seq.toFlatList

        CollectionAssert.AreEqual (input, result, "Seq.toFlatList must keep the elements and their order")

    [<TestMethod>]
    member _.``toFlatList returns a flat list as it is`` () =
        let source = FlatList.ofArray Inputs.Several

        Assert.AreSame (
            ImmutableCollectionsMarshal.AsArray source,
            ImmutableCollectionsMarshal.AsArray (Seq.toFlatList source),
            "Seq.toFlatList must not copy a flat list"
        )

    [<TestMethod>]
    member _.``toFlatList throws for a null sequence as Array.ofSeq does`` () =
        let source = Unchecked.defaultof<seq<int>>

        ExceptionAssert.Same (
            id,
            (fun () -> Array.ofSeq source |> ignore),
            (fun () -> Seq.toFlatList source |> ignore),
            "Seq.toFlatList must reject a null sequence"
        )

    [<TestMethod>]
    member _.``toFlatList rejects a default flat list as a null sequence`` () =
        FlatListAssert.RejectsNull (
            "Seq.toFlatList",
            "source",
            (fun () ->
                Seq.toFlatList (Unchecked.defaultof<FlatList<int>>)
                |> ignore
            )
        )
