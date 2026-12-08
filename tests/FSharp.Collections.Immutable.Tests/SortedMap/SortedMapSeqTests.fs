namespace FSharp.Collections.Immutable.Tests

open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The contract of `Seq.toSortedMap`.
[<TestClass; SortedMapTestCategory>]
type SortedMapSeqTests () =
    inherit
        SeqModuleMapContract<SortedMap<int, string>> (
            {
                Name = "Seq.toSortedMap"
                OfPairs = fun elements -> Seq.toSortedMap elements
                OfTuples = fun elements -> Seq.toSortedMap elements
                OfStructTuples = fun elements -> Seq.toSortedMap elements
            }
        )
