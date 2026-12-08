namespace FSharp.Collections.Immutable.Tests

open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The contract of `Seq.toStack`.
[<TestClass; StackTestCategory>]
type StackSeqTests () =
    inherit
        SeqModuleContract<Stack<int>> (
            {
                Name = "Seq.toStack"
                ParamName = "source"
                ToCollection = Seq.toStack
                Expected = id
                Elements = Seq.toArray
            }
        )
