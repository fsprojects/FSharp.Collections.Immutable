namespace FSharp.Collections.Immutable.Tests

open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The contract of `Seq.toIndexedList`.
[<TestClass; IndexedListTestCategory>]
type IndexedListSeqTests () =
    inherit
        SeqModuleContract<IndexedList<int>> (
            {
                Name = "Seq.toIndexedList"
                ParamName = "source"
                ToCollection = Seq.toIndexedList
                Expected = id
                Elements = Seq.toArray
            }
        )
