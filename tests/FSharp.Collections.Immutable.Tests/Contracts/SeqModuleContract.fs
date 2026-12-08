namespace FSharp.Collections.Immutable.Tests

open System
open Microsoft.VisualStudio.TestTools.UnitTesting

/// <summary>A function of the module <c>Seq</c> that gives a collection, and what the tests need to check it.</summary>
[<NoComparison; NoEquality>]
type SeqModuleOps<'Collection> = {
    Name : string
    /// The name under which the function rejects its sequence.
    ParamName : string
    ToCollection : seq<int> -> 'Collection
    /// The elements that the collection of an input holds, in the order of <c>Elements</c>.
    Expected : int array -> int array
    Elements : 'Collection -> int array
}

/// <summary>
/// The contract of a function of the module <c>Seq</c> that gives a collection: it ends a pipeline with the collection of
/// the elements, returns a collection of its kind as it is and rejects a <see langword="null"/> sequence.
/// </summary>
[<AbstractClass>]
type SeqModuleContract<'Collection when 'Collection :> seq<int> and 'Collection : not struct> (ops : SeqModuleOps<'Collection>) =

    [<TestMethod; DynamicData(nameof Inputs.All, typeof<Inputs>)>]
    member _.``Ends a pipeline with the elements of the sequence`` (input : int array) =
        let result = input |> Seq.map id |> ops.ToCollection

        Assert.AreSequenceEqual (ops.Expected input, ops.Elements result, $"%s{ops.Name} must give the elements of the sequence")

    [<TestMethod>]
    member _.``Returns a collection of its kind as it is`` () =
        let source = ops.ToCollection Inputs.Several

        Assert.AreSame (source, ops.ToCollection (source :> seq<int>), $"%s{ops.Name} must not copy such a collection")

    [<TestMethod>]
    member _.``Rejects a null sequence`` () =
        let thrown =
            Assert.Throws<ArgumentNullException>(
                Action (fun () -> ops.ToCollection (Unchecked.defaultof<seq<int>>) |> ignore),
                $"%s{ops.Name} must reject a null sequence"
            )

        Assert.AreEqual<string | null>(ops.ParamName, thrown.ParamName, $"%s{ops.Name} must name the sequence")
