namespace FSharp.Collections.Immutable.Tests

open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The contract of `Seq.toQueue`.
[<TestClass; QueueTestCategory>]
type QueueSeqTests () =
    inherit
        SeqModuleContract<Queue<int>> (
            {
                Name = "Seq.toQueue"
                ParamName = "source"
                ToCollection = Seq.toQueue
                Expected = id
                Elements = Seq.toArray
            }
        )
