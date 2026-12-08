namespace FSharp.Collections.Immutable.Tests

open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The contract of `Seq.toFrozenMap`.
[<TestClass; FrozenMapTestCategory>]
type FrozenMapSeqTests () =
    inherit
        SeqModuleMapContract<FrozenMap<int, string>> (
            {
                Name = "Seq.toFrozenMap"
                OfPairs = fun elements -> Seq.toFrozenMap elements
                OfTuples = fun elements -> Seq.toFrozenMap elements
                OfStructTuples = fun elements -> Seq.toFrozenMap elements
            }
        )
