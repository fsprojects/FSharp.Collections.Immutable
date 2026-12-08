namespace FSharp.Collections.Immutable.Tests

open System.Collections.Immutable
open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The sequence-like contract for `Stack`.
[<TestClass; StackTestCategory>]
type StackSeqLikeTests () =
    inherit SeqLikeContract<Stack<int>> (StackOps.seqLike)

/// The creation contract for `Stack`.
[<TestClass; StackTestCategory>]
type StackCreationTests () =
    inherit SeqCreationContract<Stack<int>> (StackOps.creation)

/// The stable sorting contract for `Stack`.
[<TestClass; StackTestCategory>]
type StackStableSortTests () =
    inherit StableSortContract<Stack<struct (int * char)>> (StackOps.stableSort)

/// The sequence-like contract for `IStack`.
[<TestClass; IStackTestCategory>]
type IStackSeqLikeTests () =
    inherit SeqLikeContract<IImmutableStack<int>> (IStackOps.seqLike)

/// The stable sorting contract for `IStack`.
[<TestClass; IStackTestCategory>]
type IStackStableSortTests () =
    inherit StableSortContract<IImmutableStack<struct (int * char)>> (IStackOps.stableSort)

/// The search and the descending sort of `Stack` for every element type.
[<TestClass; StackTestCategory>]
type StackElementPathsTests () =
    inherit ElementPathsContract (StackOps.elements)

/// The bounds on what the searches for an extreme of `Stack` allocate.
[<TestClass; StackTestCategory>]
type StackExtremesCostTests () =
    inherit ExtremesCostContract<Stack<int>> (StackOps.extremes)

/// The search and the descending sort of `IStack` for every element type.
[<TestClass; IStackTestCategory>]
type IStackElementPathsTests () =
    inherit ElementPathsContract (IStackOps.elements)

/// The bounds on what the searches for an extreme of `IStack` allocate.
[<TestClass; IStackTestCategory>]
type IStackExtremesCostTests () =
    inherit ExtremesCostContract<IStack<int>> (IStackOps.extremes)
