/// <summary>
/// The functions of <see cref="T:FSharp.Collections.Immutable.IQueue"/> that take or return an optional value, with
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1"/> instead of <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1"/>.
/// </summary>
/// <remarks>
/// After <c>open FSharp.Collections.Immutable.Option</c>, these functions shadow the default ones, and the other functions
/// of the default module stay available. Each function has the signature of the function with the same
/// name in <see cref="T:Microsoft.FSharp.Collections.ListModule"/> where that module has one, and the checks and the
/// exceptions of the default function. The complexities in the remarks are the ones of an
/// <see cref="T:System.Collections.Immutable.ImmutableQueue`1"/>.
/// </remarks>
[<RequireQualifiedAccess>]
module FSharp.Collections.Immutable.Option.IQueue

open FSharp.Collections.Immutable

// ---- Access ----

/// <summary>
/// Returns the only element of the queue, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when it does not
/// have exactly one element.
/// </summary>
/// <param name="queue">The input queue.</param>
/// <returns>The only element, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>Amortized O(1).</remarks>
[<CompiledName "TryExactlyOne">]
val tryExactlyOne : queue : IQueue<'T> -> 'T option

/// <summary>
/// Returns the first element of the queue, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when it is empty.
/// </summary>
/// <param name="queue">The input queue.</param>
/// <returns>The first element, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>O(1).</remarks>
[<CompiledName "TryPeek">]
val tryHead : queue : IQueue<'T> -> 'T option

/// <summary>
/// Returns the last element of the queue, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when it is empty.
/// </summary>
/// <param name="queue">The input queue.</param>
/// <returns>The last element, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryLast">]
val tryLast : queue : IQueue<'T> -> 'T option

/// <summary>
/// Returns the queue without its first element, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when it is empty.
/// </summary>
/// <param name="queue">The input queue.</param>
/// <returns>
/// The elements after the first one, in a queue of the implementation of the input, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <remarks>Amortized O(1).</remarks>
[<CompiledName "TryDequeue">]
val tryTail : queue : IQueue<'T> -> IQueue<'T> option

/// <summary>
/// Returns the first element and the other elements, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when the
/// queue is empty.
/// </summary>
/// <param name="queue">The input queue.</param>
/// <returns>The first element and the elements after it, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>Amortized O(1).</remarks>
[<CompiledName "TryPeekDequeue">]
val tryUncons : queue : IQueue<'T> -> ('T * IQueue<'T>) option

/// <summary>
/// Matches a queue with a first element, and returns that element and the other elements.
/// </summary>
/// <param name="queue">The input queue.</param>
/// <returns>
/// The first element and the elements after it, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> for an empty
/// queue.
/// </returns>
/// <remarks>Amortized O(1).</remarks>
[<CompiledName "ConsPattern">]
val (|Cons|_|) : queue : IQueue<'T> -> ('T * IQueue<'T>) option

// ---- Search ----

/// <summary>
/// Returns the first value that the chooser returns for the elements.
/// </summary>
/// <param name="chooser">
/// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> to go on.
/// </param>
/// <param name="queue">The input queue.</param>
/// <returns>The first chosen value.</returns>
/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">
/// Thrown when the chooser returns <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> for every element.
/// </exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Pick">]
val pick : chooser : ('T -> 'U option) -> queue : IQueue<'T> -> 'U

/// <summary>
/// Returns the first element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="queue">The input queue.</param>
/// <returns>
/// The first element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFind">]
val tryFind : predicate : ('T -> bool) -> queue : IQueue<'T> -> 'T option

/// <summary>
/// Returns the last element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="queue">The input queue.</param>
/// <returns>
/// The last element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFindBack">]
val tryFindBack : predicate : ('T -> bool) -> queue : IQueue<'T> -> 'T option

/// <summary>
/// Returns the index of the first element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="queue">The input queue.</param>
/// <returns>
/// The index of the first element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFindIndex">]
val tryFindIndex : predicate : ('T -> bool) -> queue : IQueue<'T> -> int option

/// <summary>
/// Returns the index of the last element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="queue">The input queue.</param>
/// <returns>
/// The index of the last element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFindIndexBack">]
val tryFindIndexBack : predicate : ('T -> bool) -> queue : IQueue<'T> -> int option

/// <summary>
/// Returns the first value that the chooser returns for the elements, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="chooser">
/// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> to go on.
/// </param>
/// <param name="queue">The input queue.</param>
/// <returns>The first chosen value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryPick">]
val tryPick : chooser : ('T -> 'U option) -> queue : IQueue<'T> -> 'U option

// ---- Transformation ----

/// <summary>
/// Returns the values that the chooser returns for the elements.
/// </summary>
/// <param name="chooser">
/// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> to skip the element.
/// </param>
/// <param name="queue">The input queue.</param>
/// <returns>The chosen values.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Choose">]
val choose : chooser : ('T -> 'U option) -> queue : IQueue<'T> -> Queue<'U>
