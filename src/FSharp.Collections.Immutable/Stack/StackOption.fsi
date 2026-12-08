/// <summary>
/// The functions of <see cref="T:FSharp.Collections.Immutable.Stack"/> that take or return an optional value, with
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1"/> instead of <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1"/>.
/// </summary>
/// <remarks>
/// After <c>open FSharp.Collections.Immutable.Option</c>, these functions shadow the default ones, and the other functions
/// of the default module stay available. Each function has the signature of the function with the same
/// name in <see cref="T:Microsoft.FSharp.Collections.ListModule"/> where that module has one, and the checks and the
/// exceptions of the default function.
/// </remarks>
[<RequireQualifiedAccess>]
module FSharp.Collections.Immutable.Option.Stack

open FSharp.Collections.Immutable

// ---- Creation ----

/// <summary>
/// Creates a stack from a generator, which returns the next element and the next state.
/// </summary>
/// <param name="generator">
/// The function that returns the next element and state, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> to
/// stop.
/// </param>
/// <param name="state">The initial state.</param>
/// <returns>The generated stack, with the first generated element on top.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Unfold">]
val unfold : generator : ('State -> ('T * 'State) option) -> state : 'State -> Stack<'T>

// ---- Access ----

/// <summary>
/// Returns the only element of the stack, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when it does not
/// have exactly one element.
/// </summary>
/// <param name="stack">The input stack.</param>
/// <returns>The only element, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>O(1).</remarks>
[<CompiledName "TryExactlyOne">]
val tryExactlyOne : stack : Stack<'T> -> 'T option

/// <summary>
/// Returns the first element of the stack, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when it is empty.
/// </summary>
/// <param name="stack">The input stack.</param>
/// <returns>The first element, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>O(1).</remarks>
[<CompiledName "TryPeek">]
val tryHead : stack : Stack<'T> -> 'T option

/// <summary>
/// Returns the last element of the stack, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when it is empty.
/// </summary>
/// <param name="stack">The input stack.</param>
/// <returns>The last element, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryLast">]
val tryLast : stack : Stack<'T> -> 'T option

/// <summary>
/// Returns the stack without its first element, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when it is empty.
/// </summary>
/// <param name="stack">The input stack.</param>
/// <returns>The elements after the first one, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>
/// O(1). The result is the stack that the top was pushed onto, without a copy.
/// </remarks>
[<CompiledName "TryPop">]
val tryTail : stack : Stack<'T> -> Stack<'T> option

/// <summary>
/// Returns the first element and the other elements, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when the
/// stack is empty.
/// </summary>
/// <param name="stack">The input stack.</param>
/// <returns>The first element and the elements after it, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>O(1).</remarks>
[<CompiledName "TryPeekPop">]
val tryUncons : stack : Stack<'T> -> ('T * Stack<'T>) option

/// <summary>
/// Matches a stack with a first element, and returns that element and the other elements.
/// </summary>
/// <param name="stack">The input stack.</param>
/// <returns>
/// The first element and the elements after it, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> for an empty
/// stack.
/// </returns>
/// <remarks>O(1).</remarks>
[<CompiledName "ConsPattern">]
val (|Cons|_|) : stack : Stack<'T> -> ('T * Stack<'T>) option

// ---- Search ----

/// <summary>
/// Returns the first value that the chooser returns for the elements.
/// </summary>
/// <param name="chooser">
/// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> to go on.
/// </param>
/// <param name="stack">The input stack.</param>
/// <returns>The first chosen value.</returns>
/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">
/// Thrown when the chooser returns <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> for every element.
/// </exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Pick">]
val pick : chooser : ('T -> 'U option) -> stack : Stack<'T> -> 'U

/// <summary>
/// Returns the first element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="stack">The input stack.</param>
/// <returns>
/// The first element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFind">]
val tryFind : predicate : ('T -> bool) -> stack : Stack<'T> -> 'T option

/// <summary>
/// Returns the last element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="stack">The input stack.</param>
/// <returns>
/// The last element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFindBack">]
val tryFindBack : predicate : ('T -> bool) -> stack : Stack<'T> -> 'T option

/// <summary>
/// Returns the index of the first element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="stack">The input stack.</param>
/// <returns>
/// The index of the first element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFindIndex">]
val tryFindIndex : predicate : ('T -> bool) -> stack : Stack<'T> -> int option

/// <summary>
/// Returns the index of the last element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="stack">The input stack.</param>
/// <returns>
/// The index of the last element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFindIndexBack">]
val tryFindIndexBack : predicate : ('T -> bool) -> stack : Stack<'T> -> int option

/// <summary>
/// Returns the first value that the chooser returns for the elements, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="chooser">
/// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> to go on.
/// </param>
/// <param name="stack">The input stack.</param>
/// <returns>The first chosen value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryPick">]
val tryPick : chooser : ('T -> 'U option) -> stack : Stack<'T> -> 'U option

// ---- Transformation ----

/// <summary>
/// Returns the values that the chooser returns for the elements.
/// </summary>
/// <param name="chooser">
/// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> to skip the element.
/// </param>
/// <param name="stack">The input stack.</param>
/// <returns>The chosen values, in the order of their elements.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Choose">]
val choose : chooser : ('T -> 'U option) -> stack : Stack<'T> -> Stack<'U>
