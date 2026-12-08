namespace FSharp.Collections.Immutable.Tests

open System
open System.Collections.Immutable
open System.Runtime.InteropServices
open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// `Seq.toEquatableArray`.
[<TestClass; EquatableArrayTestCategory>]
type EquatableArraySeqTests () =

    [<TestMethod; DynamicData(nameof Inputs.All, typeof<Inputs>)>]
    member _.``toEquatableArray ends a pipeline with the elements of the sequence`` (input : int array) =
        let result = input |> Seq.map id |> Seq.toEquatableArray

        Assert.AreSequenceEqual (input, result, "Seq.toEquatableArray must keep the elements and their order")

    [<TestMethod>]
    member _.``toEquatableArray does not copy an immutable array`` () =
        let source = ImmutableArray.CreateRange Inputs.Several
        let result = Seq.toEquatableArray source

        Assert.AreSame (
            ImmutableCollectionsMarshal.AsArray source,
            ImmutableCollectionsMarshal.AsArray (EquatableArray.toImmutableArray result),
            "Seq.toEquatableArray must not copy an immutable array"
        )

    [<TestMethod>]
    member _.``toEquatableArray rejects a null sequence`` () =
        let thrown =
            Assert.Throws<ArgumentNullException>(
                Action (fun () ->
                    Seq.toEquatableArray (Unchecked.defaultof<seq<int>>)
                    |> ignore
                ),
                "Seq.toEquatableArray must reject a null sequence"
            )

        Assert.AreEqual<string | null>("source", thrown.ParamName, "Seq.toEquatableArray must name the sequence")
