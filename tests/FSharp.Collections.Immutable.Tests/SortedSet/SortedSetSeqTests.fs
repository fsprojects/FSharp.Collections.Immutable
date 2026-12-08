namespace FSharp.Collections.Immutable.Tests

open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The contract of `Seq.toSortedSet`.
[<TestClass; SortedSetTestCategory>]
type SortedSetSeqTests () =
    inherit
        SeqModuleContract<SortedSet<int>> (
            {
                Name = "Seq.toSortedSet"
                ParamName = "elements"
                ToCollection = Seq.toSortedSet
                Expected = fun input -> input |> Set.ofArray |> Set.toArray
                Elements = Seq.toArray
            }
        )
