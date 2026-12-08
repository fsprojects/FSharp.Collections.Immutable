namespace FSharp.Collections.Immutable.Tests

open System.Collections.Frozen
open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The contract of `Seq.toFrozenSet`.
[<TestClass; FrozenSetTestCategory>]
type FrozenSetSeqTests () =
    inherit
        SeqModuleContract<FrozenSet<int>> (
            {
                Name = "Seq.toFrozenSet"
                ParamName = "elements"
                ToCollection = Seq.toFrozenSet
                Expected = fun input -> input |> Set.ofArray |> Set.toArray
                Elements = fun set -> set |> Seq.sort |> Seq.toArray
            }
        )
