namespace FSharp.Collections.Immutable.Tests

open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The contract of `Seq.toHashSet`.
[<TestClass; HashSetTestCategory>]
type HashSetSeqTests () =
    inherit
        SeqModuleContract<HashSet<int>> (
            {
                Name = "Seq.toHashSet"
                ParamName = "elements"
                ToCollection = Seq.toHashSet
                Expected = fun input -> input |> Set.ofArray |> Set.toArray
                Elements = fun set -> set |> Seq.sort |> Seq.toArray
            }
        )
