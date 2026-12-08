namespace FSharp.Collections.Immutable.Tests

open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The contract of `Seq.toHashMap`.
[<TestClass; HashMapTestCategory>]
type HashMapSeqTests () =
    inherit
        SeqModuleMapContract<HashMap<int, string>> (
            {
                Name = "Seq.toHashMap"
                OfPairs = fun elements -> Seq.toHashMap elements
                OfTuples = fun elements -> Seq.toHashMap elements
                OfStructTuples = fun elements -> Seq.toHashMap elements
            }
        )
