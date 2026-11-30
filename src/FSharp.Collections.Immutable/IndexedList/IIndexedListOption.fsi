/// <summary>
/// The functions of <see cref="T:FSharp.Collections.Immutable.IIndexedList"/> that take or return an optional value, with
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1"/> instead of <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1"/>.
/// </summary>
/// <remarks>
/// <para>
/// After <c>open FSharp.Collections.Immutable.Option</c>, these functions shadow the default ones, and the other functions
/// of the default module stay available. Each function has the signature of the function with the same
/// name in <see cref="T:Microsoft.FSharp.Collections.ListModule"/> where that module has one, and the checks and the
/// exceptions of the default function.
/// </para>
/// <para>
/// The complexities in the remarks are the ones of an <see cref="T:System.Collections.Immutable.ImmutableList`1"/>. The
/// members of another implementation can cost more: an <see cref="T:System.Collections.Immutable.ImmutableArray`1"/> copies
/// the other elements to remove the first one.
/// </para>
/// </remarks>
[<RequireQualifiedAccess>]
module FSharp.Collections.Immutable.Option.IIndexedList

open FSharp.Collections.Immutable

// ---- Access ----

/// <summary>
/// Returns the only element of the list, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when it does not have
/// exactly one element.
/// </summary>
/// <param name="list">The input list.</param>
/// <returns>The only element, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>O(1).</remarks>
[<CompiledName "TryExactlyOne">]
val tryExactlyOne : list : IIndexedList<'T> -> 'T option

/// <summary>
/// Returns the first element of the list, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when it is empty.
/// </summary>
/// <param name="list">The input list.</param>
/// <returns>The first element, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>O(log n).</remarks>
[<CompiledName "TryHead">]
val tryHead : list : IIndexedList<'T> -> 'T option

/// <summary>
/// Returns the element at an index, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when the index is out of range.
/// </summary>
/// <param name="index">The index of the element.</param>
/// <param name="list">The input list.</param>
/// <returns>The element at the index, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>O(log n).</remarks>
[<CompiledName "TryItem">]
val tryItem : index : int -> list : IIndexedList<'T> -> 'T option

/// <summary>
/// Returns the last element of the list, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when it is empty.
/// </summary>
/// <param name="list">The input list.</param>
/// <returns>The last element, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>O(log n).</remarks>
[<CompiledName "TryLast">]
val tryLast : list : IIndexedList<'T> -> 'T option

/// <summary>
/// Returns the list without its first element, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when it is empty.
/// </summary>
/// <param name="list">The input list.</param>
/// <returns>
/// The elements after the first one, in a list of the implementation of the input, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <remarks>O(log n).</remarks>
[<CompiledName "TryTail">]
val tryTail : list : IIndexedList<'T> -> IIndexedList<'T> option

/// <summary>
/// Returns the first element and the other elements, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when the
/// list is empty.
/// </summary>
/// <param name="list">The input list.</param>
/// <returns>The first element and the elements after it, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>O(log n).</remarks>
[<CompiledName "TryUncons">]
val tryUncons : list : IIndexedList<'T> -> ('T * IIndexedList<'T>) option

/// <summary>
/// Matches a list with a first element, and returns that element and the other elements.
/// </summary>
/// <param name="list">The input list.</param>
/// <returns>
/// The first element and the elements after it, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> for an empty
/// list.
/// </returns>
/// <remarks>O(log n).</remarks>
[<CompiledName "ConsPattern">]
val (|Cons|_|) : list : IIndexedList<'T> -> ('T * IIndexedList<'T>) option

// ---- Search ----

/// <summary>
/// Returns the first value that the chooser returns for the elements.
/// </summary>
/// <param name="chooser">
/// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> to go on.
/// </param>
/// <param name="list">The input list.</param>
/// <returns>The first chosen value.</returns>
/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">
/// Thrown when the chooser returns <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> for every element.
/// </exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Pick">]
val pick : chooser : ('T -> 'U option) -> list : IIndexedList<'T> -> 'U

/// <summary>
/// Returns the first element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="list">The input list.</param>
/// <returns>
/// The first element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFind">]
val tryFind : predicate : ('T -> bool) -> list : IIndexedList<'T> -> 'T option

/// <summary>
/// Returns the last element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="list">The input list.</param>
/// <returns>
/// The last element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFindBack">]
val tryFindBack : predicate : ('T -> bool) -> list : IIndexedList<'T> -> 'T option

/// <summary>
/// Returns the index of the first element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="list">The input list.</param>
/// <returns>
/// The index of the first element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFindIndex">]
val tryFindIndex : predicate : ('T -> bool) -> list : IIndexedList<'T> -> int option

/// <summary>
/// Returns the index of the last element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="list">The input list.</param>
/// <returns>
/// The index of the last element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFindIndexBack">]
val tryFindIndexBack : predicate : ('T -> bool) -> list : IIndexedList<'T> -> int option

/// <summary>
/// Returns the first value that the chooser returns for the elements, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="chooser">
/// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> to go on.
/// </param>
/// <param name="list">The input list.</param>
/// <returns>The first chosen value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryPick">]
val tryPick : chooser : ('T -> 'U option) -> list : IIndexedList<'T> -> 'U option

// ---- Transformation ----

/// <summary>
/// Returns the values that the chooser returns for the elements.
/// </summary>
/// <param name="chooser">
/// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> to skip the element.
/// </param>
/// <param name="list">The input list.</param>
/// <returns>The chosen values.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Choose">]
val choose : chooser : ('T -> 'U option) -> list : IIndexedList<'T> -> IndexedList<'U>
