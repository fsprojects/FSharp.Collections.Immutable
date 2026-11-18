/// <summary>
/// Functions for <see cref="T:FSharp.Collections.Immutable.FlatList`1"/>, the immutable array.
/// </summary>
/// <remarks>
/// <para>
/// The module mirrors <see cref="T:Microsoft.FSharp.Collections.ArrayModule"/>: each function has the semantics, the
/// argument checks and the exceptions of the function with the same name in that module. Functions that
/// FSharp.Core lacks wrap a member of <see cref="T:System.Collections.Immutable.ImmutableArray`1"/> and throw what that
/// member throws.
/// </para>
/// <para>
/// A default immutable array has no underlying array. Every function except
/// <see cref="M:FSharp.Collections.Immutable.FlatList.IsDefault``1(System.Collections.Immutable.ImmutableArray{``0})"/>
/// and <see cref="M:FSharp.Collections.Immutable.FlatList.IsDefaultOrEmpty``1(System.Collections.Immutable.ImmutableArray{``0})"/>
/// throws <see cref="T:System.ArgumentNullException"/> for it, as <see cref="T:Microsoft.FSharp.Collections.ArrayModule"/>
/// does for a <see langword="null"/> array.
/// </para>
/// <para>
/// Functions that return an optional value return a <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1"/>, and functions
/// that return tuples return struct tuples. The namespaces <see cref="N:FSharp.Collections.Immutable.Option"/> and
/// <see cref="N:FSharp.Collections.Immutable.Tuple"/> contain a module with the same name whose functions use options
/// and reference tuples instead.
/// </para>
/// </remarks>
[<RequireQualifiedAccess>]
module FSharp.Collections.Immutable.FlatList

open System
open System.Collections.Generic
open System.Collections.Immutable

// ---- Creation ----

/// <summary>Creates a flat list whose elements are all the given value.</summary>
/// <param name="count">The length of the flat list.</param>
/// <param name="value">The value of every element.</param>
/// <returns>The created flat list.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when <paramref name="count"/> is negative.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Create">]
val create : count : int -> value : 'T -> FlatList<'T>

/// <summary>
/// The empty flat list.
/// </summary>
/// <remarks>O(1). The value is <see cref="F:System.Collections.Immutable.ImmutableArray`1.Empty"/>.</remarks>
[<GeneralizableValue>]
[<CompiledName "Empty">]
val empty<'T> : FlatList<'T>

/// <summary>Creates a flat list from a function of the index.</summary>
/// <param name="count">The length of the flat list.</param>
/// <param name="initializer">The function that computes the element at each index, called in index order.</param>
/// <returns>The created flat list.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when <paramref name="count"/> is negative.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Initialize">]
val init : count : int -> initializer : (int -> 'T) -> FlatList<'T>

/// <summary>
/// Creates a flat list from a copy of an array.
/// </summary>
/// <param name="array">The input array.</param>
/// <returns>The flat list of the elements of the array.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="array"/> is <see langword="null"/>.</exception>
/// <remarks>
/// O(n). Later changes to the array do not change the flat list.
/// </remarks>
[<CompiledName "OfArray">]
val ofArray : array : 'T array -> FlatList<'T>

/// <summary>Creates a flat list from a list.</summary>
/// <param name="list">The input list.</param>
/// <returns>The flat list of the elements of the list.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="list"/> is <see langword="null"/>.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "OfList">]
val ofList : list : 'T list -> FlatList<'T>

/// <summary>
/// Creates a flat list from a copy of a read-only span.
/// </summary>
/// <param name="span">The input span.</param>
/// <returns>The flat list of the elements of the span.</returns>
/// <remarks>
/// O(n). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray.Create``1(System.ReadOnlySpan{``0})"/>.
/// </remarks>
[<CompiledName "OfReadOnlySpan">]
val ofReadOnlySpan : span : ReadOnlySpan<'T> -> FlatList<'T>

/// <summary>Creates a flat list from a sequence.</summary>
/// <param name="source">The input sequence.</param>
/// <returns>The flat list of the elements of the sequence.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="source"/> is <see langword="null"/> or a default flat list.</exception>
/// <remarks>O(n). A flat list is returned as it is, without a copy.</remarks>
[<CompiledName "OfSeq">]
val ofSeq : source : seq<'T> -> FlatList<'T>

/// <summary>
/// Creates a flat list from a copy of a span.
/// </summary>
/// <param name="span">The input span.</param>
/// <returns>The flat list of the elements of the span.</returns>
/// <remarks>
/// O(n). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray.Create``1(System.Span{``0})"/>.
/// </remarks>
[<CompiledName "OfSpan">]
val ofSpan : span : Span<'T> -> FlatList<'T>

/// <summary>Creates a flat list whose elements are all the given value.</summary>
/// <param name="count">The length of the flat list.</param>
/// <param name="initial">The value of every element.</param>
/// <returns>The created flat list.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when <paramref name="count"/> is negative.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Replicate">]
val replicate : count : int -> initial : 'T -> FlatList<'T>

/// <summary>Creates a flat list of one element.</summary>
/// <param name="value">The element.</param>
/// <returns>The flat list of one element.</returns>
/// <remarks>O(1).</remarks>
[<CompiledName "Singleton">]
val singleton : value : 'T -> FlatList<'T>

/// <summary>
/// Creates a flat list from a generator, which returns the next element and the next state.
/// </summary>
/// <param name="generator">
/// The function that returns the next element and state, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/> to stop.
/// </param>
/// <param name="state">The initial state.</param>
/// <returns>The generated flat list.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Unfold">]
val unfold : generator : ('State -> struct ('T * 'State) voption) -> state : 'State -> FlatList<'T>

// ---- Builder ----

/// <summary>Creates a flat list with a builder that an action fills.</summary>
/// <param name="action">The action that adds the elements to the builder.</param>
/// <returns>The flat list of the elements that the action added.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Build">]
val build : action : (FlatList<'T>.Builder -> unit) -> FlatList<'T>

/// <summary>
/// Creates an empty builder.
/// </summary>
/// <returns>A builder of capacity 8.</returns>
/// <remarks>O(1). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray.CreateBuilder``1"/>.</remarks>
[<CompiledName "CreateBuilder">]
val builder : unit -> FlatList<'T>.Builder

/// <summary>
/// Creates an empty builder of a given capacity.
/// </summary>
/// <param name="capacity">The initial capacity.</param>
/// <returns>The builder.</returns>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when <paramref name="capacity"/> is negative.</exception>
/// <remarks>
/// O(capacity). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray.CreateBuilder``1(System.Int32)"/>.
/// </remarks>
[<CompiledName "CreateBuilderWithCapacity">]
val builderWith : capacity : int -> FlatList<'T>.Builder

/// <summary>
/// Returns the contents of a full builder as a flat list without a copy and empties the builder.
/// </summary>
/// <param name="builder">The builder, whose count must equal its capacity.</param>
/// <returns>The flat list of the elements of the builder.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="builder"/> is <see langword="null"/>.</exception>
/// <exception cref="T:System.InvalidOperationException">Thrown when the count of the builder differs from its capacity.</exception>
/// <remarks>
/// O(1). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray`1.Builder.MoveToImmutable"/>.
/// </remarks>
[<CompiledName "MoveFromBuilder">]
val moveFromBuilder : builder : FlatList<'T>.Builder -> FlatList<'T>

/// <summary>
/// Returns a copy of the contents of a builder as a flat list.
/// </summary>
/// <param name="builder">The builder, which stays unchanged.</param>
/// <returns>The flat list of the elements of the builder.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="builder"/> is <see langword="null"/>.</exception>
/// <remarks>O(n). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray`1.Builder.ToImmutable"/>.</remarks>
[<CompiledName "OfBuilder">]
val ofBuilder : builder : FlatList<'T>.Builder -> FlatList<'T>

/// <summary>
/// Creates a builder that contains a copy of the elements of a flat list.
/// </summary>
/// <param name="array">The input flat list.</param>
/// <returns>The builder.</returns>
/// <remarks>O(n). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray`1.ToBuilder"/>.</remarks>
[<CompiledName "ToBuilder">]
val toBuilder : array : FlatList<'T> -> FlatList<'T>.Builder

/// <summary>
/// Creates a flat list from a builder over the elements of a flat list, after an action changes the builder.
/// </summary>
/// <param name="action">The action that changes the builder.</param>
/// <param name="array">The input flat list, which stays unchanged.</param>
/// <returns>The flat list of the elements of the changed builder.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Update">]
val update : action : (FlatList<'T>.Builder -> unit) -> array : FlatList<'T> -> FlatList<'T>

// ---- Properties ----

/// <summary>Returns whether the flat list has no elements.</summary>
/// <param name="array">The input flat list.</param>
/// <returns><see langword="true"/> when the flat list is empty.</returns>
/// <remarks>O(1).</remarks>
[<CompiledName "IsEmpty">]
val isEmpty : array : FlatList<'T> -> bool

/// <summary>Returns the number of elements of the flat list.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The length of the flat list.</returns>
/// <remarks>O(1).</remarks>
[<CompiledName "Length">]
val length : array : FlatList<'T> -> int

// ---- Access ----

/// <summary>Returns the only element of the flat list.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The only element.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list does not have exactly one element.</exception>
/// <remarks>O(1).</remarks>
[<CompiledName "ExactlyOne">]
val exactlyOne : array : FlatList<'T> -> 'T

/// <summary>Returns the first element of the flat list.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The first element.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
/// <remarks>O(1).</remarks>
[<CompiledName "Head">]
val head : array : FlatList<'T> -> 'T

/// <summary>Returns the element at an index.</summary>
/// <param name="index">The index of the element.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The element at the index.</returns>
/// <exception cref="T:System.IndexOutOfRangeException">Thrown when the index is negative or not less than the length.</exception>
/// <remarks>O(1).</remarks>
[<CompiledName "Item">]
val item : index : int -> array : FlatList<'T> -> 'T

/// <summary>Returns the last element of the flat list.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The last element.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
/// <remarks>O(1).</remarks>
[<CompiledName "Last">]
val last : array : FlatList<'T> -> 'T

/// <summary>Returns the flat list without its first element.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>A copy of the elements after the first one.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Tail">]
val tail : array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the only element of the flat list, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/> when
/// it does not have exactly one element.
/// </summary>
/// <param name="array">The input flat list.</param>
/// <returns>The only element, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.</returns>
/// <remarks>O(1).</remarks>
[<CompiledName "TryExactlyOne">]
val tryExactlyOne : array : FlatList<'T> -> 'T voption

/// <summary>
/// Returns the first element of the flat list, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/> when
/// it is empty.
/// </summary>
/// <param name="array">The input flat list.</param>
/// <returns>The first element, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.</returns>
/// <remarks>O(1).</remarks>
[<CompiledName "TryHead">]
val tryHead : array : FlatList<'T> -> 'T voption

/// <summary>
/// Returns the element at an index, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/> when the index
/// is out of range.
/// </summary>
/// <param name="index">The index of the element.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The element at the index, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.</returns>
/// <remarks>O(1).</remarks>
[<CompiledName "TryItem">]
val tryItem : index : int -> array : FlatList<'T> -> 'T voption

/// <summary>
/// Returns the last element of the flat list, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/> when
/// it is empty.
/// </summary>
/// <param name="array">The input flat list.</param>
/// <returns>The last element, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.</returns>
/// <remarks>O(1).</remarks>
[<CompiledName "TryLast">]
val tryLast : array : FlatList<'T> -> 'T voption

/// <summary>
/// Returns the flat list without its first element, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>
/// when it is empty.
/// </summary>
/// <param name="array">The input flat list.</param>
/// <returns>
/// A copy of the elements after the first one, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryTail">]
val tryTail : array : FlatList<'T> -> FlatList<'T> voption

// ---- Search ----

/// <summary>
/// Searches a sorted flat list for a value with the binary search algorithm.
/// </summary>
/// <param name="value">The value to search for.</param>
/// <param name="array">The input flat list, sorted in the order of F# generic comparison.</param>
/// <returns>
/// The index of the value, or the bitwise complement of the index of the first larger element, or the bitwise
/// complement of the length when no element is larger.
/// </returns>
/// <remarks>
/// O(log n). The function compares with <see cref="M:Microsoft.FSharp.Core.LanguagePrimitives.FastGenericComparer``1"/>,
/// the order that <see cref="M:FSharp.Collections.Immutable.FlatList.Sort``1(System.Collections.Immutable.ImmutableArray{``0})"/> produces.
/// </remarks>
[<CompiledName "BinarySearch">]
val binarySearch : value : 'T -> array : FlatList<'T> -> int when 'T : comparison

/// <summary>
/// Searches a range of a sorted flat list for a value with the binary search algorithm.
/// </summary>
/// <param name="index">The index of the first element of the range.</param>
/// <param name="count">The number of elements of the range.</param>
/// <param name="value">The value to search for.</param>
/// <param name="array">The input flat list, sorted in the order of F# generic comparison.</param>
/// <returns>
/// The index of the value, or the bitwise complement of the index of the first larger element of the range, or the
/// bitwise complement of the index after the range when no element is larger.
/// </returns>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when <paramref name="index"/> or <paramref name="count"/> is negative.</exception>
/// <exception cref="T:System.ArgumentException">Thrown when the range extends beyond the end of the flat list.</exception>
/// <remarks>
/// <para>
/// O(log count). The result is an index of the flat list, not of the range. The function compares as
/// <see cref="M:FSharp.Collections.Immutable.FlatList.BinarySearch``1(``0,System.Collections.Immutable.ImmutableArray{``0})"/>
/// does.
/// </para>
/// <para>
/// The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray.BinarySearch``1(System.Collections.Immutable.ImmutableArray{``0},System.Int32,System.Int32,``0,System.Collections.Generic.IComparer{``0})"/>
/// and throws what it throws. It names the parameter <paramref name="count"/> where the BCL names it <c>length</c>.
/// </para>
/// </remarks>
[<CompiledName "BinarySearchRange">]
val binarySearchRange : index : int -> count : int -> value : 'T -> array : FlatList<'T> -> int when 'T : comparison

/// <summary>
/// Searches a range of a flat list that a comparer sorts for a value with the binary search algorithm.
/// </summary>
/// <param name="comparer">
/// The comparer that orders the flat list. <see langword="null"/> stands for
/// <see cref="P:System.Collections.Generic.Comparer`1.Default"/>.
/// </param>
/// <param name="index">The index of the first element of the range.</param>
/// <param name="count">The number of elements of the range.</param>
/// <param name="value">The value to search for.</param>
/// <param name="array">The input flat list, sorted in the order of the comparer.</param>
/// <returns>
/// The index of the value, or the bitwise complement of the index of the first larger element of the range, or the
/// bitwise complement of the index after the range when no element is larger.
/// </returns>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when <paramref name="index"/> or <paramref name="count"/> is negative.</exception>
/// <exception cref="T:System.ArgumentException">Thrown when the range extends beyond the end of the flat list.</exception>
/// <exception cref="T:System.InvalidOperationException">Thrown when the comparison fails: the comparer throws, which becomes the inner exception, or the comparer is <see langword="null"/> and the elements are not comparable.</exception>
/// <remarks>
/// <para>
/// O(log count). The result is an index of the flat list, not of the range.
/// </para>
/// <para>
/// The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray.BinarySearch``1(System.Collections.Immutable.ImmutableArray{``0},System.Int32,System.Int32,``0,System.Collections.Generic.IComparer{``0})"/>
/// and throws what it throws. It names the parameter <paramref name="count"/> where the BCL names it <c>length</c>.
/// </para>
/// </remarks>
[<CompiledName "BinarySearchRangeWithComparer">]
val binarySearchRangeWithComparer :
    comparer : IComparer<'T> -> index : int -> count : int -> value : 'T -> array : FlatList<'T> -> int

/// <summary>
/// Searches a flat list that a comparer sorts for a value with the binary search algorithm.
/// </summary>
/// <param name="comparer">
/// The comparer that orders the flat list. <see langword="null"/> stands for
/// <see cref="P:System.Collections.Generic.Comparer`1.Default"/>.
/// </param>
/// <param name="value">The value to search for.</param>
/// <param name="array">The input flat list, sorted in the order of the comparer.</param>
/// <returns>
/// The index of the value, or the bitwise complement of the index of the first larger element, or the bitwise
/// complement of the length when no element is larger.
/// </returns>
/// <exception cref="T:System.InvalidOperationException">Thrown when the comparison fails: the comparer throws, which becomes the inner exception, or the comparer is <see langword="null"/> and the elements are not comparable.</exception>
/// <remarks>
/// O(log n). The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray.BinarySearch``1(System.Collections.Immutable.ImmutableArray{``0},``0,System.Collections.Generic.IComparer{``0})"/>.
/// Unlike <see cref="M:FSharp.Collections.Immutable.FlatList.BinarySearch``1(``0,System.Collections.Immutable.ImmutableArray{``0})"/>
/// it does not need F# comparison, so a comparer of a key or of a culture can order the flat list.
/// </remarks>
[<CompiledName "BinarySearchWithComparer">]
val binarySearchWithComparer : comparer : IComparer<'T> -> value : 'T -> array : FlatList<'T> -> int

/// <summary>
/// Returns whether the flat list contains an element equal to a value, in F# structural equality.
/// </summary>
/// <param name="value">The value to find.</param>
/// <param name="array">The input flat list.</param>
/// <returns><see langword="true"/> when an element equals the value.</returns>
/// <remarks>
/// <para>
/// O(n).
/// </para>
/// <para>
/// The search is that of the BCL, <see cref="M:System.Array.IndexOf``1(``0[],``0)"/>, for the element types where the
/// equality of the BCL and the equality of F# are the same relation for every value. These are a Boolean, a character,
/// an integer and an enumeration, which the BCL searches with vector instructions, and a string, a decimal,
/// <see cref="T:System.DateTime"/>, <see cref="T:System.DateTimeOffset"/>, <see cref="T:System.DateOnly"/>,
/// <see cref="T:System.TimeOnly"/>, <see cref="T:System.TimeSpan"/>, <see cref="T:System.Guid"/>,
/// <see cref="T:System.Half"/> and <see cref="T:System.Runtime.InteropServices.NFloat"/>, which it searches one element
/// after another. A <see cref="T:System.Double"/> or a <see cref="T:System.Single"/> is searched in the same way, after
/// the check that the value is not <c>nan</c>: F# finds <c>nan</c> equal to nothing, not even to another <c>nan</c>, and
/// the BCL finds it equal to itself. The <c>nan</c> of <see cref="T:System.Half"/> and of
/// <see cref="T:System.Runtime.InteropServices.NFloat"/> is equal to itself for F# too, so they need no check.
/// </para>
/// <para>
/// Every other element type goes through
/// <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Contains``1(``0,``0[])"/>, because the equality of the BCL
/// differs from the structural equality of F# for an array and for a record or a tuple that holds a floating-point
/// number, and may differ for a type that the library does not know.
/// </para>
/// </remarks>
[<CompiledName "Contains">]
val contains : value : 'T -> array : FlatList<'T> -> bool when 'T : equality

/// <summary>Returns whether any element satisfies the predicate.</summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns><see langword="true"/> when an element satisfies the predicate.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Exists">]
val exists : predicate : ('T -> bool) -> array : FlatList<'T> -> bool

/// <summary>
/// Returns whether any pair of elements at the same index satisfies the predicate.
/// </summary>
/// <param name="predicate">The function to test the pairs.</param>
/// <param name="array1">The first flat list.</param>
/// <param name="array2">The second flat list.</param>
/// <returns><see langword="true"/> when a pair satisfies the predicate.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat lists have different lengths.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Exists2">]
val exists2 : predicate : ('T1 -> 'T2 -> bool) -> array1 : FlatList<'T1> -> array2 : FlatList<'T2> -> bool

/// <summary>Returns the first element that satisfies the predicate.</summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The first element that satisfies the predicate.</returns>
/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">Thrown when no element satisfies the predicate.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Find">]
val find : predicate : ('T -> bool) -> array : FlatList<'T> -> 'T

/// <summary>Returns the last element that satisfies the predicate.</summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The last element that satisfies the predicate.</returns>
/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">Thrown when no element satisfies the predicate.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "FindBack">]
val findBack : predicate : ('T -> bool) -> array : FlatList<'T> -> 'T

/// <summary>
/// Returns the index of the first element that satisfies the predicate.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The index of the first element that satisfies the predicate.</returns>
/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">Thrown when no element satisfies the predicate.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "FindIndex">]
val findIndex : predicate : ('T -> bool) -> array : FlatList<'T> -> int

/// <summary>
/// Returns the index of the last element that satisfies the predicate.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The index of the last element that satisfies the predicate.</returns>
/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">Thrown when no element satisfies the predicate.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "FindIndexBack">]
val findIndexBack : predicate : ('T -> bool) -> array : FlatList<'T> -> int

/// <summary>Returns whether all elements satisfy the predicate.</summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns><see langword="true"/> when every element satisfies the predicate.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "ForAll">]
val forall : predicate : ('T -> bool) -> array : FlatList<'T> -> bool

/// <summary>
/// Returns whether all pairs of elements at the same index satisfy the predicate.
/// </summary>
/// <param name="predicate">The function to test the pairs.</param>
/// <param name="array1">The first flat list.</param>
/// <param name="array2">The second flat list.</param>
/// <returns><see langword="true"/> when every pair satisfies the predicate.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat lists have different lengths.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "ForAll2">]
val forall2 : predicate : ('T1 -> 'T2 -> bool) -> array1 : FlatList<'T1> -> array2 : FlatList<'T2> -> bool

/// <summary>
/// Returns the index of the first element equal to a value, in <see cref="P:System.Collections.Generic.EqualityComparer`1.Default"/>.
/// </summary>
/// <param name="value">The value to find.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The index of the first equal element, or -1.</returns>
/// <remarks>O(n). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray`1.IndexOf(`0)"/>.</remarks>
[<CompiledName "IndexOf">]
val indexOf : value : 'T -> array : FlatList<'T> -> int

/// <summary>
/// Returns the index of the first element equal to a value in a range, in
/// <see cref="P:System.Collections.Generic.EqualityComparer`1.Default"/>.
/// </summary>
/// <param name="startIndex">The index of the first element of the range.</param>
/// <param name="count">The number of elements of the range.</param>
/// <param name="value">The value to find.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The index in the flat list of the first equal element of the range, or -1.</returns>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when <paramref name="startIndex"/> or <paramref name="count"/> is outside the flat list.</exception>
/// <remarks>
/// <para>
/// O(count). The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.IndexOf(`0,System.Int32,System.Int32)"/>.
/// </para>
/// <para>
/// The function throws what the BCL member throws. The member of .NET 8 and .NET 10 rejects also an empty range at a
/// start index that equals the length, and it accepts for an empty flat list only the start index 0 with the count 0,
/// which gives -1.
/// </para>
/// </remarks>
[<CompiledName "IndexOfRange">]
val indexOfRange : startIndex : int -> count : int -> value : 'T -> array : FlatList<'T> -> int

/// <summary>
/// Returns the index of the first element equal to a value in a range, in a given equality comparer.
/// </summary>
/// <param name="comparer">
/// The equality comparer. <see langword="null"/> stands for
/// <see cref="P:System.Collections.Generic.EqualityComparer`1.Default"/>.
/// </param>
/// <param name="startIndex">The index of the first element of the range.</param>
/// <param name="count">The number of elements of the range.</param>
/// <param name="value">The value to find.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The index in the flat list of the first equal element of the range, or -1.</returns>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when <paramref name="startIndex"/> or <paramref name="count"/> is outside the flat list.</exception>
/// <remarks>
/// <para>
/// O(count). The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.IndexOf(`0,System.Int32,System.Int32,System.Collections.Generic.IEqualityComparer{`0})"/>.
/// </para>
/// <para>
/// The function throws what the BCL member throws. The member of .NET 8 and .NET 10 rejects also an empty range at a
/// start index that equals the length, and it accepts for an empty flat list only the start index 0 with the count 0,
/// which gives -1.
/// </para>
/// </remarks>
[<CompiledName "IndexOfRangeWith">]
val indexOfRangeWith :
    comparer : IEqualityComparer<'T> -> startIndex : int -> count : int -> value : 'T -> array : FlatList<'T> -> int

/// <summary>
/// Returns the index of the first element equal to a value in a given equality comparer.
/// </summary>
/// <param name="comparer">The equality comparer.</param>
/// <param name="value">The value to find.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The index of the first equal element, or -1.</returns>
/// <remarks>
/// O(n). The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.IndexOf(`0,System.Int32,System.Int32,System.Collections.Generic.IEqualityComparer{`0})"/>.
/// </remarks>
[<CompiledName "IndexOfWith">]
val indexOfWith : comparer : IEqualityComparer<'T> -> value : 'T -> array : FlatList<'T> -> int

/// <summary>
/// Returns the index of the last element equal to a value, in <see cref="P:System.Collections.Generic.EqualityComparer`1.Default"/>.
/// </summary>
/// <param name="value">The value to find.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The index of the last equal element, or -1.</returns>
/// <remarks>O(n). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray`1.LastIndexOf(`0)"/>.</remarks>
[<CompiledName "LastIndexOf">]
val lastIndexOf : value : 'T -> array : FlatList<'T> -> int

/// <summary>
/// Returns the index of the last element equal to a value in a range that is searched backward, in
/// <see cref="P:System.Collections.Generic.EqualityComparer`1.Default"/>.
/// </summary>
/// <param name="startIndex">The index of the last element of the range, where the search starts.</param>
/// <param name="count">The number of elements of the range, counted backward from the start index.</param>
/// <param name="value">The value to find.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The index in the flat list of the last equal element of the range, or -1.</returns>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when <paramref name="startIndex"/> or <paramref name="count"/> is outside the flat list.</exception>
/// <remarks>
/// <para>
/// O(count). The range holds the elements from <paramref name="startIndex"/> down to
/// <c>startIndex - count + 1</c>. The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.LastIndexOf(`0,System.Int32,System.Int32)"/>.
/// </para>
/// <para>
/// The function throws what the BCL member throws. The member of .NET 8 and .NET 10 rejects also an empty range at a
/// start index that equals the length, and it accepts for an empty flat list only the start index 0 with the count 0,
/// which gives -1.
/// </para>
/// </remarks>
[<CompiledName "LastIndexOfRange">]
val lastIndexOfRange : startIndex : int -> count : int -> value : 'T -> array : FlatList<'T> -> int

/// <summary>
/// Returns the index of the last element equal to a value in a range that is searched backward, in a given equality
/// comparer.
/// </summary>
/// <param name="comparer">
/// The equality comparer. <see langword="null"/> stands for
/// <see cref="P:System.Collections.Generic.EqualityComparer`1.Default"/>.
/// </param>
/// <param name="startIndex">The index of the last element of the range, where the search starts.</param>
/// <param name="count">The number of elements of the range, counted backward from the start index.</param>
/// <param name="value">The value to find.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The index in the flat list of the last equal element of the range, or -1.</returns>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when <paramref name="startIndex"/> or <paramref name="count"/> is outside the flat list.</exception>
/// <remarks>
/// <para>
/// O(count). The range holds the elements from <paramref name="startIndex"/> down to
/// <c>startIndex - count + 1</c>. The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.LastIndexOf(`0,System.Int32,System.Int32,System.Collections.Generic.IEqualityComparer{`0})"/>.
/// </para>
/// <para>
/// The function throws what the BCL member throws. The member of .NET 8 and .NET 10 rejects also an empty range at a
/// start index that equals the length, and it accepts for an empty flat list only the start index 0 with the count 0,
/// which gives -1.
/// </para>
/// </remarks>
[<CompiledName "LastIndexOfRangeWith">]
val lastIndexOfRangeWith :
    comparer : IEqualityComparer<'T> -> startIndex : int -> count : int -> value : 'T -> array : FlatList<'T> -> int

/// <summary>
/// Returns the index of the last element equal to a value in a given equality comparer.
/// </summary>
/// <param name="comparer">The equality comparer.</param>
/// <param name="value">The value to find.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The index of the last equal element, or -1.</returns>
/// <remarks>
/// O(n). The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.LastIndexOf(`0,System.Int32,System.Int32,System.Collections.Generic.IEqualityComparer{`0})"/>.
/// </remarks>
[<CompiledName "LastIndexOfWith">]
val lastIndexOfWith : comparer : IEqualityComparer<'T> -> value : 'T -> array : FlatList<'T> -> int

/// <summary>
/// Returns the first value that the chooser returns for the elements.
/// </summary>
/// <param name="chooser">
/// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/> to go on.
/// </param>
/// <param name="array">The input flat list.</param>
/// <returns>The first chosen value.</returns>
/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">
/// Thrown when the chooser returns <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/> for every element.
/// </exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Pick">]
val pick : chooser : ('T -> 'U voption) -> array : FlatList<'T> -> 'U

/// <summary>
/// Returns the first element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>
/// The first element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFind">]
val tryFind : predicate : ('T -> bool) -> array : FlatList<'T> -> 'T voption

/// <summary>
/// Returns the last element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>
/// The last element that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFindBack">]
val tryFindBack : predicate : ('T -> bool) -> array : FlatList<'T> -> 'T voption

/// <summary>
/// Returns the index of the first element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>
/// The index of the first element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFindIndex">]
val tryFindIndex : predicate : ('T -> bool) -> array : FlatList<'T> -> int voption

/// <summary>
/// Returns the index of the last element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>
/// The index of the last element that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFindIndexBack">]
val tryFindIndexBack : predicate : ('T -> bool) -> array : FlatList<'T> -> int voption

/// <summary>
/// Returns the first value that the chooser returns for the elements, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
/// </summary>
/// <param name="chooser">
/// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/> to go on.
/// </param>
/// <param name="array">The input flat list.</param>
/// <returns>The first chosen value, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "TryPick">]
val tryPick : chooser : ('T -> 'U voption) -> array : FlatList<'T> -> 'U voption

// ---- Transformation ----

/// <summary>
/// Returns a flat list with a value added after the last element.
/// </summary>
/// <param name="value">The value to add.</param>
/// <param name="array">The input flat list.</param>
/// <returns>A flat list of the elements and the value.</returns>
/// <remarks>O(n). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray`1.Add(`0)"/>.</remarks>
[<CompiledName "Add">]
val add : value : 'T -> array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns every element of the first flat list paired with every element of the second one.
/// </summary>
/// <param name="array1">The first flat list.</param>
/// <param name="array2">The second flat list.</param>
/// <returns>The pairs, in the order of the first flat list and then of the second one.</returns>
/// <remarks>O(n × m).</remarks>
[<CompiledName "AllPairs">]
val allPairs : array1 : FlatList<'T1> -> array2 : FlatList<'T2> -> FlatList<struct ('T1 * 'T2)>

/// <summary>
/// Returns a flat list of the elements of the first flat list followed by the elements of the second one.
/// </summary>
/// <param name="array1">The first flat list.</param>
/// <param name="array2">The second flat list.</param>
/// <returns>The concatenation.</returns>
/// <remarks>
/// O(n + m). When one of the flat lists is empty, the function returns the other one.
/// </remarks>
[<CompiledName "Append">]
val append : array1 : FlatList<'T> -> array2 : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the values that the chooser returns for the elements.
/// </summary>
/// <param name="chooser">
/// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/> to skip the
/// element.
/// </param>
/// <param name="array">The input flat list.</param>
/// <returns>The chosen values.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Choose">]
val choose : chooser : ('T -> 'U voption) -> array : FlatList<'T> -> FlatList<'U>

/// <summary>Divides the flat list into chunks of a given size.</summary>
/// <param name="chunkSize">The maximum size of a chunk.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The chunks; the last one can be smaller.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when <paramref name="chunkSize"/> is not positive.</exception>
/// <remarks>O(n). The chunks are copies.</remarks>
[<CompiledName "ChunkBySize">]
val chunkBySize : chunkSize : int -> array : FlatList<'T> -> FlatList<FlatList<'T>>

/// <summary>
/// Concatenates the flat lists that a function returns for the elements.
/// </summary>
/// <param name="mapping">The function that returns a flat list for each element.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The concatenation of the returned flat lists.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when the mapping returns a default flat list.</exception>
/// <remarks>O(n + the total length of the returned flat lists).</remarks>
[<CompiledName "Collect">]
val collect : mapping : ('T -> FlatList<'U>) -> array : FlatList<'T> -> FlatList<'U>

/// <summary>Concatenates a sequence of flat lists.</summary>
/// <param name="arrays">The flat lists.</param>
/// <returns>The concatenation, or the flat list itself when it is the only one with elements.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="arrays"/> is <see langword="null"/> or a default flat list, or contains a default flat list.</exception>
/// <remarks>
/// O(the number of the flat lists + the total length). A sequence that is not an array or a flat list is read once, to the
/// end, before the flat lists are joined.
/// </remarks>
[<CompiledName "Concat">]
val concat : arrays : seq<FlatList<'T>> -> FlatList<'T>

/// <summary>
/// Returns the elements that satisfy the predicate.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The elements that satisfy the predicate, in their order.</returns>
/// <remarks>
/// O(n). To remove the elements that satisfy a predicate, as
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.RemoveAll(System.Predicate{`0})"/> does, filter with the
/// negated predicate.
/// </remarks>
[<CompiledName "Filter">]
val filter : predicate : ('T -> bool) -> array : FlatList<'T> -> FlatList<'T>

/// <summary>Returns every element with its index.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The pairs of index and element.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Indexed">]
val indexed : array : FlatList<'T> -> FlatList<struct (int * 'T)>

/// <summary>Returns a flat list with a value inserted at an index.</summary>
/// <param name="index">The index of the inserted value, from 0 to the length.</param>
/// <param name="value">The value to insert.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The flat list with the value.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the index is negative or greater than the length.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "InsertAt">]
val insertAt : index : int -> value : 'T -> source : FlatList<'T> -> FlatList<'T>

/// <summary>Returns a flat list with values inserted at an index.</summary>
/// <param name="index">The index of the first inserted value, from 0 to the length.</param>
/// <param name="values">The values to insert.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The flat list with the values.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="values"/> is <see langword="null"/> or a default flat list.</exception>
/// <exception cref="T:System.ArgumentException">Thrown when the index is negative or greater than the length.</exception>
/// <remarks>
/// O(n + m). When <paramref name="source"/> is empty and <paramref name="values"/> is a flat list of the same element
/// type, the function returns the values.
/// </remarks>
[<CompiledName "InsertManyAt">]
val insertManyAt : index : int -> values : seq<'T> -> source : FlatList<'T> -> FlatList<'T>

/// <summary>Returns the results of a function applied to each element.</summary>
/// <param name="mapping">The function to transform the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The results, in the order of the elements.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Map">]
val map : mapping : ('T -> 'U) -> array : FlatList<'T> -> FlatList<'U>

/// <summary>
/// Returns the results of a function applied to the pairs of elements at the same index.
/// </summary>
/// <param name="mapping">The function to transform the pairs.</param>
/// <param name="array1">The first flat list.</param>
/// <param name="array2">The second flat list.</param>
/// <returns>The results.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat lists have different lengths.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Map2">]
val map2 : mapping : ('T1 -> 'T2 -> 'U) -> array1 : FlatList<'T1> -> array2 : FlatList<'T2> -> FlatList<'U>

/// <summary>
/// Returns the results of a function applied to the triples of elements at the same index.
/// </summary>
/// <param name="mapping">The function to transform the triples.</param>
/// <param name="array1">The first flat list.</param>
/// <param name="array2">The second flat list.</param>
/// <param name="array3">The third flat list.</param>
/// <returns>The results.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat lists have different lengths.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Map3">]
val map3 :
    mapping : ('T1 -> 'T2 -> 'T3 -> 'U) ->
    array1 : FlatList<'T1> ->
    array2 : FlatList<'T2> ->
    array3 : FlatList<'T3> ->
        FlatList<'U>

/// <summary>
/// Returns the results of a function applied to each element and its index.
/// </summary>
/// <param name="mapping">The function to transform the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The results.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "MapIndexed">]
val mapi : mapping : (int -> 'T -> 'U) -> array : FlatList<'T> -> FlatList<'U>

/// <summary>
/// Returns the results of a function applied to the index and the pair of elements at that index.
/// </summary>
/// <param name="mapping">The function to transform the pairs.</param>
/// <param name="array1">The first flat list.</param>
/// <param name="array2">The second flat list.</param>
/// <returns>The results.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat lists have different lengths.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "MapIndexed2">]
val mapi2 : mapping : (int -> 'T1 -> 'T2 -> 'U) -> array1 : FlatList<'T1> -> array2 : FlatList<'T2> -> FlatList<'U>

/// <summary>Returns every element with its successor.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The pairs of neighbours; empty for fewer than two elements.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Pairwise">]
val pairwise : array : FlatList<'T> -> FlatList<struct ('T * 'T)>

/// <summary>
/// Returns the elements moved to the indices that a function computes.
/// </summary>
/// <param name="indexMap">The function that maps the index of each element to its new index.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The permuted flat list.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the function does not compute a permutation.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Permute">]
val permute : indexMap : (int -> int) -> array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the flat list without the first element that equals a value, in
/// <see cref="P:System.Collections.Generic.EqualityComparer`1.Default"/>.
/// </summary>
/// <param name="item">The value to remove.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The flat list without the element; the input itself when no element equals the value.</returns>
/// <remarks>
/// <para>
/// O(n). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray`1.Remove(`0)"/>.
/// </para>
/// <para>
/// To remove several values, use
/// <see cref="M:FSharp.Collections.Immutable.FlatList.RemoveMany``1(System.Collections.Generic.IEnumerable{``0},System.Collections.Immutable.ImmutableArray{``0})"/>;
/// to remove by index, use
/// <see cref="M:FSharp.Collections.Immutable.FlatList.RemoveAt``1(System.Int32,System.Collections.Immutable.ImmutableArray{``0})"/>
/// or
/// <see cref="M:FSharp.Collections.Immutable.FlatList.RemoveManyAt``1(System.Int32,System.Int32,System.Collections.Immutable.ImmutableArray{``0})"/>;
/// to remove the elements that satisfy a predicate, use
/// <see cref="M:FSharp.Collections.Immutable.FlatList.Filter``1(Microsoft.FSharp.Core.FSharpFunc{``0,System.Boolean},System.Collections.Immutable.ImmutableArray{``0})"/>
/// with the negated predicate.
/// </para>
/// </remarks>
[<CompiledName "Remove">]
val remove : item : 'T -> source : FlatList<'T> -> FlatList<'T>

/// <summary>Returns a flat list without the element at an index.</summary>
/// <param name="index">The index of the removed element.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The flat list without the element.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the index is out of range.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "RemoveAt">]
val removeAt : index : int -> source : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the flat list without one element for each of the given values, in
/// <see cref="P:System.Collections.Generic.EqualityComparer`1.Default"/>.
/// </summary>
/// <param name="items">The values to remove.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The flat list without the elements; the input itself when no element equals any of the values.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="items"/> is <see langword="null"/> or a default flat list.</exception>
/// <remarks>
/// <para>
/// Each value removes the first element that equals it and that no earlier value has removed; a value that equals no
/// remaining element removes nothing. The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.RemoveRange(System.Collections.Generic.IEnumerable{`0})"/>,
/// which searches the flat list for each value: O(n * m) for m values.
/// </para>
/// <para>
/// The function counts the values in a dictionary and removes the elements in one pass instead, O(n + m) with memory for
/// the dictionary, when all of these hold:
/// </para>
/// <list type="bullet">
/// <item><description>There are 512 values or more.</description></item>
/// <item><description>
/// The flat list has 256 elements or more, or 1 024 for primitive types and enumerations, which are searched faster.
/// </description></item>
/// <item><description>
/// The values are in an array, a flat list, an F# list, a <see cref="T:System.Collections.Generic.List`1"/>, a
/// <see cref="T:System.Collections.Generic.HashSet`1"/>, an <see cref="T:System.Collections.Immutable.ImmutableList`1"/>,
/// an <see cref="T:System.Collections.Immutable.ImmutableHashSet`1"/> or an
/// <see cref="T:System.Collections.Immutable.ImmutableSortedSet`1"/>.
/// </description></item>
/// </list>
/// <para>
/// The elements need hash codes that agree with their equality, as the keys of every dictionary do. Any other sequence,
/// a collection of another type included, is read once, as it comes, and searched for each value, because it may yield
/// one object again and again and change it between the values. A sequence that does not change a value after it has
/// yielded it can be collected first, for example with
/// <see cref="M:Microsoft.FSharp.Collections.SeqModule.ToArray``1(System.Collections.Generic.IEnumerable{``0})"/>,
/// so that its values can be counted.
/// </para>
/// </remarks>
[<CompiledName "RemoveMany">]
val removeMany : items : seq<'T> -> source : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns a flat list without a range of elements.
/// </summary>
/// <param name="index">The index of the first removed element.</param>
/// <param name="count">The number of removed elements.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The flat list without the range.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the range is out of range.</exception>
/// <remarks>
/// O(n). The function corresponds to
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.RemoveRange(System.Int32,System.Int32)"/>. To remove the
/// elements that equal given values, use
/// <see cref="M:FSharp.Collections.Immutable.FlatList.RemoveMany``1(System.Collections.Generic.IEnumerable{``0},System.Collections.Immutable.ImmutableArray{``0})"/>.
/// </remarks>
[<CompiledName "RemoveManyAt">]
val removeManyAt : index : int -> count : int -> source : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the flat list without one element for each of the given values, in a given equality comparer.
/// </summary>
/// <param name="comparer">The equality comparer.</param>
/// <param name="items">The values to remove.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The flat list without the elements; the input itself when no element equals any of the values.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="items"/> is <see langword="null"/> or a default flat list.</exception>
/// <remarks>
/// <para>
/// Each value removes the first element that equals it and that no earlier value has removed; a value that equals no
/// remaining element removes nothing. The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.RemoveRange(System.Collections.Generic.IEnumerable{`0},System.Collections.Generic.IEqualityComparer{`0})"/>,
/// which searches the flat list for each value: O(n * m) for m values.
/// </para>
/// <para>
/// The function counts the values in a dictionary and removes the elements in one pass instead, O(n + m) with memory for
/// the dictionary, when all of these hold:
/// </para>
/// <list type="bullet">
/// <item><description>There are 512 values or more.</description></item>
/// <item><description>
/// The flat list has 256 elements or more, or 1 024 for primitive types and enumerations, which are searched faster.
/// </description></item>
/// <item><description>
/// The values are in an array, a flat list, an F# list, a <see cref="T:System.Collections.Generic.List`1"/>, a
/// <see cref="T:System.Collections.Generic.HashSet`1"/>, an <see cref="T:System.Collections.Immutable.ImmutableList`1"/>,
/// an <see cref="T:System.Collections.Immutable.ImmutableHashSet`1"/> or an
/// <see cref="T:System.Collections.Immutable.ImmutableSortedSet`1"/>.
/// </description></item>
/// <item><description>
/// The comparer is <see cref="P:System.Collections.Generic.EqualityComparer`1.Default"/> or a
/// <see cref="T:System.StringComparer"/> of the .NET libraries. Any other comparer is only asked whether two elements are
/// equal, because it may find null equal to another element, which a dictionary cannot represent.
/// </description></item>
/// </list>
/// <para>
/// Any other sequence, a collection of another type included, is read once, as it comes, and searched for each value,
/// because it may yield one object again and again and change it between the values. A sequence that does not change a
/// value after it has yielded it can be collected first, for example with
/// <see cref="M:Microsoft.FSharp.Collections.SeqModule.ToArray``1(System.Collections.Generic.IEnumerable{``0})"/>,
/// so that its values can be counted.
/// </para>
/// </remarks>
[<CompiledName "RemoveManyWith">]
val removeManyWith : comparer : IEqualityComparer<'T> -> items : seq<'T> -> source : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the flat list without the first element that equals a value in a given equality comparer.
/// </summary>
/// <param name="comparer">The equality comparer.</param>
/// <param name="item">The value to remove.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The flat list without the element; the input itself when no element equals the value.</returns>
/// <remarks>
/// O(n). The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.Remove(`0,System.Collections.Generic.IEqualityComparer{`0})"/>.
/// </remarks>
[<CompiledName "RemoveWith">]
val removeWith : comparer : IEqualityComparer<'T> -> item : 'T -> source : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Replaces the first element that equals a value with another value, in
/// <see cref="P:System.Collections.Generic.EqualityComparer`1.Default"/>.
/// </summary>
/// <param name="oldValue">The value to replace.</param>
/// <param name="newValue">The new value.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The flat list with the new value in the place of the first element that equals the old value.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when no element equals <paramref name="oldValue"/>.</exception>
/// <remarks>
/// <para>
/// O(n). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray`1.Replace(`0,`0)"/>. It returns a
/// new flat list also when the new value equals the old one.
/// </para>
/// <para>
/// To replace the element at an index, use
/// <see cref="M:FSharp.Collections.Immutable.FlatList.UpdateAt``1(System.Int32,``0,System.Collections.Immutable.ImmutableArray{``0})"/>.
/// </para>
/// </remarks>
[<CompiledName "Replace">]
val replace : oldValue : 'T -> newValue : 'T -> array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Replaces the first element that equals a value with another value, in a given equality comparer.
/// </summary>
/// <param name="comparer">
/// The equality comparer. <see langword="null"/> stands for
/// <see cref="P:System.Collections.Generic.EqualityComparer`1.Default"/>.
/// </param>
/// <param name="oldValue">The value to replace.</param>
/// <param name="newValue">The new value.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The flat list with the new value in the place of the first element that equals the old value.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when no element equals <paramref name="oldValue"/>.</exception>
/// <remarks>
/// O(n). The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.Replace(`0,`0,System.Collections.Generic.IEqualityComparer{`0})"/>.
/// It returns a new flat list also when the new value equals the old one.
/// </remarks>
[<CompiledName "ReplaceWith">]
val replaceWith : comparer : IEqualityComparer<'T> -> oldValue : 'T -> newValue : 'T -> array : FlatList<'T> -> FlatList<'T>

/// <summary>Returns the elements in reverse order.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The reversed flat list.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Reverse">]
val rev : array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the transpose of a sequence of flat lists of the same length.
/// </summary>
/// <param name="arrays">The flat lists.</param>
/// <returns>A flat list whose element i holds the element i of every input flat list.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="arrays"/> is <see langword="null"/> or a default flat list, or contains a default flat list.</exception>
/// <exception cref="T:System.ArgumentException">Thrown when the flat lists have different lengths.</exception>
/// <remarks>
/// O(the total length). A sequence that is not an array or a flat list is read once, to the end, before the flat lists
/// are turned.
/// </remarks>
[<CompiledName "Transpose">]
val transpose : arrays : seq<FlatList<'T>> -> FlatList<FlatList<'T>>

/// <summary>Splits a flat list of pairs into two flat lists.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The first components and the second components.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Unzip">]
val unzip : array : FlatList<struct ('T1 * 'T2)> -> struct (FlatList<'T1> * FlatList<'T2>)

/// <summary>Splits a flat list of triples into three flat lists.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The first, the second and the third components.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Unzip3">]
val unzip3 : array : FlatList<struct ('T1 * 'T2 * 'T3)> -> struct (FlatList<'T1> * FlatList<'T2> * FlatList<'T3>)

/// <summary>
/// Returns a flat list with the element at an index replaced by a value.
/// </summary>
/// <param name="index">The index of the replaced element.</param>
/// <param name="value">The new value.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The flat list with the new value.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the index is out of range.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "UpdateAt">]
val updateAt : index : int -> value : 'T -> source : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the elements that satisfy the predicate.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The elements that satisfy the predicate, in their order.</returns>
/// <remarks>
/// O(n). A synonym of <see cref="M:FSharp.Collections.Immutable.FlatList.Filter``1(Microsoft.FSharp.Core.FSharpFunc{``0,System.Boolean},System.Collections.Immutable.ImmutableArray{``0})"/>.
/// </remarks>
[<CompiledName "Where">]
val where : predicate : ('T -> bool) -> array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the windows of a given size that slide over the flat list.
/// </summary>
/// <param name="windowSize">The size of a window.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The windows; empty when the flat list is shorter than a window.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when <paramref name="windowSize"/> is not positive.</exception>
/// <remarks>O(n × windowSize). The windows are copies.</remarks>
[<CompiledName "Windowed">]
val windowed : windowSize : int -> array : FlatList<'T> -> FlatList<FlatList<'T>>

/// <summary>Combines two flat lists into a flat list of pairs.</summary>
/// <param name="array1">The first flat list.</param>
/// <param name="array2">The second flat list.</param>
/// <returns>The pairs of elements at the same index.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat lists have different lengths.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Zip">]
val zip : array1 : FlatList<'T1> -> array2 : FlatList<'T2> -> FlatList<struct ('T1 * 'T2)>

/// <summary>Combines three flat lists into a flat list of triples.</summary>
/// <param name="array1">The first flat list.</param>
/// <param name="array2">The second flat list.</param>
/// <param name="array3">The third flat list.</param>
/// <returns>The triples of elements at the same index.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat lists have different lengths.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Zip3">]
val zip3 : array1 : FlatList<'T1> -> array2 : FlatList<'T2> -> array3 : FlatList<'T3> -> FlatList<struct ('T1 * 'T2 * 'T3)>

// ---- Folding ----

/// <summary>Returns the average of the elements.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The average.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Average">]
val inline average :
    array : FlatList<'T> -> 'T
        when 'T : (static member (+) : 'T * 'T -> 'T)
        and 'T : (static member DivideByInt : 'T * int -> 'T)
        and 'T : (static member Zero : 'T)

/// <summary>
/// Returns the average of the results of a function applied to each element.
/// </summary>
/// <param name="projection">The function to transform the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The average of the results.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "AverageBy">]
val inline averageBy :
    projection : ('T -> 'U) -> array : FlatList<'T> -> 'U
        when 'U : (static member (+) : 'U * 'U -> 'U)
        and 'U : (static member DivideByInt : 'U * int -> 'U)
        and 'U : (static member Zero : 'U)

/// <summary>Compares two flat lists element by element with a comparer.</summary>
/// <param name="comparer">The function that compares two elements.</param>
/// <param name="array1">The first flat list.</param>
/// <param name="array2">The second flat list.</param>
/// <returns>
/// The first non-zero result of the comparer, or the comparison of the lengths when every common element compares equal.
/// </returns>
/// <remarks>O(n).</remarks>
[<CompiledName "CompareWith">]
val compareWith : comparer : ('T -> 'T -> int) -> array1 : FlatList<'T> -> array2 : FlatList<'T> -> int

/// <summary>
/// Applies a function to a state and each element, from the first element to the last one.
/// </summary>
/// <param name="folder">The function that computes the next state.</param>
/// <param name="state">The initial state.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The final state.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Fold">]
val fold : folder : ('State -> 'T -> 'State) -> state : 'State -> array : FlatList<'T> -> 'State

/// <summary>
/// Applies a function to a state and each pair of elements at the same index, from the first index to the last one.
/// </summary>
/// <param name="folder">The function that computes the next state.</param>
/// <param name="state">The initial state.</param>
/// <param name="array1">The first flat list.</param>
/// <param name="array2">The second flat list.</param>
/// <returns>The final state.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat lists have different lengths.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Fold2">]
val fold2 :
    folder : ('State -> 'T1 -> 'T2 -> 'State) -> state : 'State -> array1 : FlatList<'T1> -> array2 : FlatList<'T2> -> 'State

/// <summary>
/// Applies a function to each element and a state, from the last element to the first one.
/// </summary>
/// <param name="folder">The function that computes the next state.</param>
/// <param name="array">The input flat list.</param>
/// <param name="state">The initial state.</param>
/// <returns>The final state.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "FoldBack">]
val foldBack : folder : ('T -> 'State -> 'State) -> array : FlatList<'T> -> state : 'State -> 'State

/// <summary>
/// Applies a function to each pair of elements at the same index and a state, from the last index to the first one.
/// </summary>
/// <param name="folder">The function that computes the next state.</param>
/// <param name="array1">The first flat list.</param>
/// <param name="array2">The second flat list.</param>
/// <param name="state">The initial state.</param>
/// <returns>The final state.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat lists have different lengths.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "FoldBack2">]
val foldBack2 :
    folder : ('T1 -> 'T2 -> 'State -> 'State) -> array1 : FlatList<'T1> -> array2 : FlatList<'T2> -> state : 'State -> 'State

/// <summary>Applies an action to each element.</summary>
/// <param name="action">The action.</param>
/// <param name="array">The input flat list.</param>
/// <remarks>O(n).</remarks>
[<CompiledName "Iterate">]
val iter : action : ('T -> unit) -> array : FlatList<'T> -> unit

/// <summary>
/// Applies an action to each pair of elements at the same index.
/// </summary>
/// <param name="action">The action.</param>
/// <param name="array1">The first flat list.</param>
/// <param name="array2">The second flat list.</param>
/// <exception cref="T:System.ArgumentException">Thrown when the flat lists have different lengths.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Iterate2">]
val iter2 : action : ('T1 -> 'T2 -> unit) -> array1 : FlatList<'T1> -> array2 : FlatList<'T2> -> unit

/// <summary>Applies an action to each element and its index.</summary>
/// <param name="action">The action.</param>
/// <param name="array">The input flat list.</param>
/// <remarks>O(n).</remarks>
[<CompiledName "IterateIndexed">]
val iteri : action : (int -> 'T -> unit) -> array : FlatList<'T> -> unit

/// <summary>
/// Applies an action to the index and the pair of elements at that index.
/// </summary>
/// <param name="action">The action.</param>
/// <param name="array1">The first flat list.</param>
/// <param name="array2">The second flat list.</param>
/// <exception cref="T:System.ArgumentException">Thrown when the flat lists have different lengths.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "IterateIndexed2">]
val iteri2 : action : (int -> 'T1 -> 'T2 -> unit) -> array1 : FlatList<'T1> -> array2 : FlatList<'T2> -> unit

/// <summary>
/// Maps each element and threads a state through the mapping, from the first element to the last one.
/// </summary>
/// <param name="mapping">The function that returns the result for an element and the next state.</param>
/// <param name="state">The initial state.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The results and the final state.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "MapFold">]
val mapFold :
    mapping : ('State -> 'T -> struct ('Result * 'State)) ->
    state : 'State ->
    array : FlatList<'T> ->
        struct (FlatList<'Result> * 'State)

/// <summary>
/// Maps each element and threads a state through the mapping, from the last element to the first one.
/// </summary>
/// <param name="mapping">The function that returns the result for an element and the next state.</param>
/// <param name="array">The input flat list.</param>
/// <param name="state">The initial state.</param>
/// <returns>The results, in the order of the elements, and the final state.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "MapFoldBack">]
val mapFoldBack :
    mapping : ('T -> 'State -> struct ('Result * 'State)) ->
    array : FlatList<'T> ->
    state : 'State ->
        struct (FlatList<'Result> * 'State)

/// <summary>Returns the greatest element, in F# generic comparison.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The greatest element.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
/// <remarks>
/// <para>
/// O(n). The function is inline, as <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Max``1(``0[])"/> is, so that
/// the comparison is compiled for the element type of the caller. In a build that optimizes, elements of an integer or
/// floating-point type of F#, a character, a Boolean, a decimal, a string, a <see cref="T:System.DateTime"/> or an
/// enumeration are compared without boxing. Elements of any other value type, such as a
/// <see cref="T:System.TimeSpan"/> or a struct tuple, are boxed in each comparison, as the FSharp.Core function boxes
/// them.
/// </para>
/// <para>
/// For a flat list of integers that holds at least 1 KiB of elements the BCL finds the greatest element with vector
/// instructions. Integers of 8 bytes take this path only on hardware with AVX-512VL, which has the vector instruction for
/// the greatest 64-bit integer. The element is the one that the FSharp.Core function returns: integers have no
/// <c>nan</c>, so that their order is total, and two equal integers cannot be told apart. The first call that takes this
/// path in a process compiles the vector routine of the BCL, which takes about 10 ms, and each further element type
/// compiles it again in 2 to 3 ms.
/// </para>
/// </remarks>
[<CompiledName "Max">]
val inline max : array : FlatList<'T> -> 'T when 'T : comparison

/// <summary>
/// Returns the element with the greatest result of a projection.
/// </summary>
/// <param name="projection">The function to transform the elements for the comparison.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The first element with the greatest result.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
/// <remarks>
/// <para>
/// O(n). The function is inline, as <see cref="M:Microsoft.FSharp.Collections.ArrayModule.MaxBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},``0[])"/>
/// is, so that the comparison is compiled for the type of the results.
/// </para>
/// <para>
/// In a build that optimizes, results of an integer or floating-point type of F#, a character, a Boolean, a decimal, a
/// string, a <see cref="T:System.DateTime"/> or an enumeration are compared without boxing. Results of any other value
/// type, such as a <see cref="T:System.TimeSpan"/> or a struct tuple, are boxed in each comparison, as the FSharp.Core
/// function boxes them.
/// </para>
/// </remarks>
[<CompiledName "MaxBy">]
val inline maxBy : projection : ('T -> 'U) -> array : FlatList<'T> -> 'T when 'U : comparison

/// <summary>Returns the smallest element, in F# generic comparison.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The smallest element.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
/// <remarks>
/// <para>
/// O(n). The function is inline, as <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Min``1(``0[])"/> is, so that
/// the comparison is compiled for the element type of the caller. In a build that optimizes, elements of an integer or
/// floating-point type of F#, a character, a Boolean, a decimal, a string, a <see cref="T:System.DateTime"/> or an
/// enumeration are compared without boxing. Elements of any other value type, such as a
/// <see cref="T:System.TimeSpan"/> or a struct tuple, are boxed in each comparison, as the FSharp.Core function boxes
/// them.
/// </para>
/// <para>
/// For a flat list of integers that holds at least 1 KiB of elements the BCL finds the smallest element with vector
/// instructions. Integers of 8 bytes take this path only on hardware with AVX-512VL, which has the vector instruction for
/// the smallest 64-bit integer. The element is the one that the FSharp.Core function returns: integers have no
/// <c>nan</c>, so that their order is total, and two equal integers cannot be told apart. The first call that takes this
/// path in a process compiles the vector routine of the BCL, which takes about 10 ms, and each further element type
/// compiles it again in 2 to 3 ms.
/// </para>
/// </remarks>
[<CompiledName "Min">]
val inline min : array : FlatList<'T> -> 'T when 'T : comparison

/// <summary>
/// Returns the element with the smallest result of a projection.
/// </summary>
/// <param name="projection">The function to transform the elements for the comparison.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The first element with the smallest result.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
/// <remarks>
/// <para>
/// O(n). The function is inline, as <see cref="M:Microsoft.FSharp.Collections.ArrayModule.MinBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},``0[])"/>
/// is, so that the comparison is compiled for the type of the results.
/// </para>
/// <para>
/// In a build that optimizes, results of an integer or floating-point type of F#, a character, a Boolean, a decimal, a
/// string, a <see cref="T:System.DateTime"/> or an enumeration are compared without boxing. Results of any other value
/// type, such as a <see cref="T:System.TimeSpan"/> or a struct tuple, are boxed in each comparison, as the FSharp.Core
/// function boxes them.
/// </para>
/// </remarks>
[<CompiledName "MinBy">]
val inline minBy : projection : ('T -> 'U) -> array : FlatList<'T> -> 'T when 'U : comparison

/// <summary>
/// Combines the elements with a function, from the first element to the last one.
/// </summary>
/// <param name="reduction">The function that combines the result so far with the next element.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The combined value.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Reduce">]
val reduce : reduction : ('T -> 'T -> 'T) -> array : FlatList<'T> -> 'T

/// <summary>
/// Combines the elements with a function, from the last element to the first one.
/// </summary>
/// <param name="reduction">The function that combines an element with the result so far.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The combined value.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "ReduceBack">]
val reduceBack : reduction : ('T -> 'T -> 'T) -> array : FlatList<'T> -> 'T

/// <summary>
/// Returns every state of a fold from the first element to the last one, the initial state first.
/// </summary>
/// <param name="folder">The function that computes the next state.</param>
/// <param name="state">The initial state.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The states; one more than the elements.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Scan">]
val scan : folder : ('State -> 'T -> 'State) -> state : 'State -> array : FlatList<'T> -> FlatList<'State>

/// <summary>
/// Returns every state of a fold from the last element to the first one, the initial state last.
/// </summary>
/// <param name="folder">The function that computes the next state.</param>
/// <param name="array">The input flat list.</param>
/// <param name="state">The initial state.</param>
/// <returns>The states; one more than the elements.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "ScanBack">]
val scanBack : folder : ('T -> 'State -> 'State) -> array : FlatList<'T> -> state : 'State -> FlatList<'State>

/// <summary>Returns the sum of the elements.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The sum; zero for an empty flat list.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Sum">]
val inline sum : array : FlatList<'T> -> 'T when 'T : (static member (+) : 'T * 'T -> 'T) and 'T : (static member Zero : 'T)

/// <summary>
/// Returns the sum of the results of a function applied to each element.
/// </summary>
/// <param name="projection">The function to transform the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The sum of the results; zero for an empty flat list.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "SumBy">]
val inline sumBy :
    projection : ('T -> 'U) -> array : FlatList<'T> -> 'U
        when 'U : (static member (+) : 'U * 'U -> 'U) and 'U : (static member Zero : 'U)

// ---- Partitioning and grouping ----

/// <summary>Counts the elements of each key of a projection.</summary>
/// <param name="projection">The function that returns the key of an element.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The keys, in the order of their first occurrence, with the number of their elements.</returns>
/// <remarks>O(n). The keys compare in F# structural equality.</remarks>
[<CompiledName "CountBy">]
val countBy : projection : ('T -> 'Key) -> array : FlatList<'T> -> FlatList<struct ('Key * int)> when 'Key : equality

/// <summary>
/// Returns the elements without duplicates, in F# structural equality.
/// </summary>
/// <param name="array">The input flat list.</param>
/// <returns>The first occurrence of each element, in their order.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Distinct">]
val distinct : array : FlatList<'T> -> FlatList<'T> when 'T : equality

/// <summary>
/// Returns the elements without duplicates of the result of a projection.
/// </summary>
/// <param name="projection">The function that returns the key of an element.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The first element of each key, in their order.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "DistinctBy">]
val distinctBy : projection : ('T -> 'Key) -> array : FlatList<'T> -> FlatList<'T> when 'Key : equality

/// <summary>
/// Returns the distinct elements that do not equal any of the excluded items.
/// </summary>
/// <param name="itemsToExclude">The items to remove.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The distinct remaining elements, in their order.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="itemsToExclude"/> is <see langword="null"/> or a default flat list.</exception>
/// <remarks>O(n + m).</remarks>
[<CompiledName "Except">]
val except : itemsToExclude : seq<'T> -> array : FlatList<'T> -> FlatList<'T> when 'T : equality

/// <summary>Groups the elements by the key of a projection.</summary>
/// <param name="projection">The function that returns the key of an element.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The keys, in the order of their first occurrence, with their elements in their order.</returns>
/// <remarks>O(n). The keys compare in F# structural equality.</remarks>
[<CompiledName "GroupBy">]
val groupBy : projection : ('T -> 'Key) -> array : FlatList<'T> -> FlatList<struct ('Key * FlatList<'T>)> when 'Key : equality

/// <summary>Splits the elements by a predicate.</summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The elements that satisfy the predicate and the other ones, both in their order.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "Partition">]
val partition : predicate : ('T -> bool) -> array : FlatList<'T> -> struct (FlatList<'T> * FlatList<'T>)

/// <summary>
/// Splits the elements by the choice that a function returns for them.
/// </summary>
/// <param name="partitioner">
/// The function that returns <see cref="T:Microsoft.FSharp.Core.FSharpChoice`2.Choice1Of2"/> or
/// <see cref="T:Microsoft.FSharp.Core.FSharpChoice`2.Choice2Of2"/> for an element.
/// </param>
/// <param name="array">The input flat list.</param>
/// <returns>The values of the first choices and of the second choices, both in the order of the elements.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "PartitionWith">]
val partitionWith : partitioner : ('T -> Choice<'T1, 'T2>) -> array : FlatList<'T> -> struct (FlatList<'T1> * FlatList<'T2>)

/// <summary>
/// Returns the flat list without its first elements.
/// </summary>
/// <param name="count">The number of elements to skip; a negative count skips nothing.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The remaining elements.</returns>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when the count exceeds the length.</exception>
/// <remarks>
/// O(n). The result is a copy, unless it is empty or the whole flat list.
/// </remarks>
[<CompiledName "Skip">]
val skip : count : int -> array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the flat list without its last elements.
/// </summary>
/// <param name="count">The number of elements to skip; a negative count skips nothing.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The remaining elements.</returns>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when the count exceeds the length.</exception>
/// <remarks>
/// O(n). The checks follow <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Skip``1(System.Int32,``0[])"/>. The result is a copy, unless it is empty or the whole flat list.
/// </remarks>
[<CompiledName "SkipLast">]
val skipLast : count : int -> array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the flat list without its first elements that satisfy the predicate.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The elements from the first one that does not satisfy the predicate.</returns>
/// <remarks>
/// O(n). The result is a copy, unless it is empty or the whole flat list.
/// </remarks>
[<CompiledName "SkipWhile">]
val skipWhile : predicate : ('T -> bool) -> array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Splits the flat list at an index.
/// </summary>
/// <param name="index">The index of the first element of the second part.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The elements before the index and the elements from the index.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the index is negative.</exception>
/// <exception cref="T:System.InvalidOperationException">Thrown when the index exceeds the length.</exception>
/// <remarks>
/// O(n). The parts are copies, unless they are empty or the whole flat list.
/// </remarks>
[<CompiledName "SplitAt">]
val splitAt : index : int -> array : FlatList<'T> -> struct (FlatList<'T> * FlatList<'T>)

/// <summary>
/// Splits the flat list into at most a given number of parts of nearly equal length.
/// </summary>
/// <param name="count">The maximum number of parts.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The parts; the first ones are one element longer when the length does not divide evenly.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when <paramref name="count"/> is not positive.</exception>
/// <remarks>O(n). The parts are copies.</remarks>
[<CompiledName "SplitInto">]
val splitInto : count : int -> array : FlatList<'T> -> FlatList<FlatList<'T>>

/// <summary>
/// Returns the elements of a range of the flat list.
/// </summary>
/// <param name="array">The input flat list.</param>
/// <param name="startIndex">The index of the first element of the range.</param>
/// <param name="count">The number of elements of the range.</param>
/// <returns>The elements of the range, in their order.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when <paramref name="startIndex"/> or <paramref name="count"/> is negative.</exception>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when the range extends beyond the end of the flat list.</exception>
/// <remarks>
/// <para>
/// O(count). The result is a copy, unless it is empty or the whole flat list. To view a range without a copy, use
/// <see cref="M:FSharp.Collections.Immutable.FlatList.AsSpan``1(System.Collections.Immutable.ImmutableArray{``0})"/> or
/// <see cref="M:FSharp.Collections.Immutable.FlatList.AsMemory``1(System.Collections.Immutable.ImmutableArray{``0})"/>.
/// </para>
/// <para>
/// The function mirrors <see cref="M:Microsoft.FSharp.Collections.ArrayModule.GetSubArray``1(``0[],System.Int32,System.Int32)"/>
/// and wraps <see cref="M:System.Collections.Immutable.ImmutableArray`1.Slice(System.Int32,System.Int32)"/>.
/// </para>
/// </remarks>
[<CompiledName "GetSubArray">]
val sub : array : FlatList<'T> -> startIndex : int -> count : int -> FlatList<'T>

/// <summary>
/// Returns the first elements of the flat list.
/// </summary>
/// <param name="count">The number of elements to take.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The first elements.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the count is negative.</exception>
/// <exception cref="T:System.InvalidOperationException">Thrown when the count exceeds the length.</exception>
/// <remarks>
/// O(n). The result is a copy, unless it is empty or the whole flat list.
/// </remarks>
[<CompiledName "Take">]
val take : count : int -> array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the last elements of the flat list.
/// </summary>
/// <param name="count">The number of elements to take.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The last elements.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the count is negative.</exception>
/// <exception cref="T:System.InvalidOperationException">Thrown when the count exceeds the length.</exception>
/// <remarks>
/// O(n). The checks follow <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Take``1(System.Int32,``0[])"/>. The result is a copy, unless it is empty or the whole flat list.
/// </remarks>
[<CompiledName "TakeLast">]
val takeLast : count : int -> array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the first elements of the flat list that satisfy the predicate.
/// </summary>
/// <param name="predicate">The function to test the elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The elements before the first one that does not satisfy the predicate.</returns>
/// <remarks>
/// O(n). The result is a copy, unless it is empty or the whole flat list.
/// </remarks>
[<CompiledName "TakeWhile">]
val takeWhile : predicate : ('T -> bool) -> array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns at most a given number of first elements.
/// </summary>
/// <param name="count">The maximum number of elements; a count that is not positive returns an empty flat list.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The first elements.</returns>
/// <remarks>
/// O(n). The result is a copy, unless it is empty or the whole flat list.
/// </remarks>
[<CompiledName "Truncate">]
val truncate : count : int -> array : FlatList<'T> -> FlatList<'T>

// ---- Sorting ----

/// <summary>
/// Sorts the elements in the order of F# generic comparison.
/// </summary>
/// <param name="array">The input flat list.</param>
/// <returns>The sorted flat list.</returns>
/// <remarks>
/// O(n log n). This is not a stable sort, as <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Sort``1(``0[])"/>.
/// </remarks>
[<CompiledName "Sort">]
val sort : array : FlatList<'T> -> FlatList<'T> when 'T : comparison

/// <summary>
/// Sorts the elements by the result of a projection, in the order of F# generic comparison.
/// </summary>
/// <param name="projection">The function that returns the key of an element.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The sorted flat list.</returns>
/// <remarks>O(n log n). This is not a stable sort.</remarks>
[<CompiledName "SortBy">]
val sortBy : projection : ('T -> 'Key) -> array : FlatList<'T> -> FlatList<'T> when 'Key : comparison

/// <summary>
/// Sorts the elements by the result of a projection, in descending order.
/// </summary>
/// <param name="projection">The function that returns the key of an element.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The sorted flat list.</returns>
/// <remarks>
/// <para>
/// O(n log n). This is not a stable sort. The function is inline, as
/// <see cref="M:Microsoft.FSharp.Collections.ArrayModule.SortByDescending``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},``0[])"/>
/// is, so that the comparison is compiled for the type of the keys.
/// </para>
/// <para>
/// In a build that optimizes, keys of an integer or floating-point type of F#, a character, a Boolean, a decimal, a
/// string, a <see cref="T:System.DateTime"/> or an enumeration are compared without boxing, and so are the keys that are
/// reference tuples of these types. Keys of any other value type, such as a <see cref="T:System.TimeSpan"/> or a struct
/// tuple, are boxed in each comparison, as the FSharp.Core function boxes them.
/// </para>
/// </remarks>
[<CompiledName "SortByDescending">]
val inline sortByDescending : projection : ('T -> 'Key) -> array : FlatList<'T> -> FlatList<'T> when 'Key : comparison

/// <summary>
/// Sorts the elements in descending order of F# generic comparison.
/// </summary>
/// <param name="array">The input flat list.</param>
/// <returns>The sorted flat list.</returns>
/// <remarks>
/// <para>
/// O(n log n). This is not a stable sort. A flat list of Booleans, characters and integers is sorted by the BCL, which
/// gives the array of the FSharp.Core function, because two equal values of these types cannot be told apart.
/// </para>
/// <para>
/// Every other element type is sorted as <see cref="M:Microsoft.FSharp.Collections.ArrayModule.SortDescending``1(``0[])"/>
/// sorts it. The function is inline, as that function is, so that the comparison is compiled for the element type of
/// the caller. In a build that optimizes, elements of a floating-point type of F#, a decimal, a string, a
/// <see cref="T:System.DateTime"/> or an enumeration are compared without boxing, and so are the elements that are
/// reference tuples of these types. Elements of any other value type, such as a <see cref="T:System.TimeSpan"/> or a
/// struct tuple, are boxed in each comparison, as the FSharp.Core function boxes them.
/// </para>
/// </remarks>
[<CompiledName "SortDescending">]
val inline sortDescending : array : FlatList<'T> -> FlatList<'T> when 'T : comparison

/// <summary>
/// Sorts a range of the elements in the order of F# generic comparison.
/// </summary>
/// <param name="index">The index of the first element of the range.</param>
/// <param name="count">The number of elements of the range.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The flat list with the sorted range; the input itself when the range needs no sorting.</returns>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when <paramref name="index"/> or <paramref name="count"/> is negative, or the range extends beyond the end of the flat list.</exception>
/// <remarks>
/// O(count log count). This is not a stable sort. The elements outside the range keep their places. The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.Sort(System.Int32,System.Int32,System.Collections.Generic.IComparer{`0})"/>
/// and throws what that member throws for a range out of range.
/// </remarks>
[<CompiledName "SortRange">]
val sortRange : index : int -> count : int -> array : FlatList<'T> -> FlatList<'T> when 'T : comparison

/// <summary>
/// Sorts a range of the elements with a comparison function.
/// </summary>
/// <param name="comparison">The function that compares two elements.</param>
/// <param name="index">The index of the first element of the range.</param>
/// <param name="count">The number of elements of the range.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The flat list with the sorted range; the input itself when the range needs no sorting.</returns>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when <paramref name="index"/> or <paramref name="count"/> is negative, or the range extends beyond the end of the flat list.</exception>
/// <remarks>
/// O(count log count). This is not a stable sort. The elements outside the range keep their places. The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.Sort(System.Int32,System.Int32,System.Collections.Generic.IComparer{`0})"/>
/// and throws what that member throws for a range out of range.
/// </remarks>
[<CompiledName "SortRangeWith">]
val sortRangeWith : comparison : ('T -> 'T -> int) -> index : int -> count : int -> array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Sorts a range of the elements with a comparer.
/// </summary>
/// <param name="comparer">The comparer.</param>
/// <param name="index">The index of the first element of the range.</param>
/// <param name="count">The number of elements of the range.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The flat list with the sorted range; the input itself when the range needs no sorting.</returns>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when <paramref name="index"/> or <paramref name="count"/> is negative, or the range extends beyond the end of the flat list.</exception>
/// <remarks>
/// O(count log count). This is not a stable sort. The elements outside the range keep their places. The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.Sort(System.Int32,System.Int32,System.Collections.Generic.IComparer{`0})"/>
/// and throws what that member throws for a range out of range.
/// </remarks>
[<CompiledName "SortRangeWithComparer">]
val sortRangeWithComparer : comparer : IComparer<'T> -> index : int -> count : int -> array : FlatList<'T> -> FlatList<'T>

/// <summary>Sorts the elements with a comparison function.</summary>
/// <param name="comparer">The function that compares two elements.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The sorted flat list.</returns>
/// <remarks>O(n log n). This is not a stable sort.</remarks>
[<CompiledName "SortWith">]
val sortWith : comparer : ('T -> 'T -> int) -> array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Sorts the elements with a comparer.
/// </summary>
/// <param name="comparer">The comparer.</param>
/// <param name="array">The input flat list.</param>
/// <returns>The sorted flat list; the input itself when it is already sorted.</returns>
/// <remarks>
/// O(n log n). This is not a stable sort. The function wraps
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.Sort(System.Collections.Generic.IComparer{`0})"/>.
/// </remarks>
[<CompiledName "SortWithComparer">]
val sortWithComparer : comparer : IComparer<'T> -> array : FlatList<'T> -> FlatList<'T>

// ---- Random ----

/// <summary>
/// Returns a random element, chosen with <see cref="P:System.Random.Shared"/>.
/// </summary>
/// <param name="source">The input flat list.</param>
/// <returns>A random element.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
/// <remarks>O(1).</remarks>
[<CompiledName "RandomChoice">]
val randomChoice : source : FlatList<'T> -> 'T

/// <summary>
/// Returns a random element, chosen with a function that returns numbers in [0, 1).
/// </summary>
/// <param name="randomizer">The function that returns a random number in [0, 1).</param>
/// <param name="source">The input flat list.</param>
/// <returns>A random element.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when the randomizer returns a number outside [0, 1).</exception>
/// <remarks>O(1).</remarks>
[<CompiledName "RandomChoiceBy">]
val randomChoiceBy : randomizer : (unit -> float) -> source : FlatList<'T> -> 'T

/// <summary>
/// Returns a random element, chosen with a given random number generator.
/// </summary>
/// <param name="random">The random number generator.</param>
/// <param name="source">The input flat list.</param>
/// <returns>A random element.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="random"/> is <see langword="null"/>.</exception>
/// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
/// <remarks>O(1).</remarks>
[<CompiledName "RandomChoiceWith">]
val randomChoiceWith : random : Random -> source : FlatList<'T> -> 'T

/// <summary>
/// Returns random elements, chosen with <see cref="P:System.Random.Shared"/>; an element can repeat.
/// </summary>
/// <param name="count">The number of elements to choose.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The chosen elements.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the count is negative or the flat list is empty.</exception>
/// <remarks>O(count).</remarks>
[<CompiledName "RandomChoices">]
val randomChoices : count : int -> source : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns random elements, chosen with a function that returns numbers in [0, 1); an element can repeat.
/// </summary>
/// <param name="randomizer">The function that returns a random number in [0, 1).</param>
/// <param name="count">The number of elements to choose.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The chosen elements.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the count is negative or the flat list is empty.</exception>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when the randomizer returns a number outside [0, 1).</exception>
/// <remarks>O(count).</remarks>
[<CompiledName "RandomChoicesBy">]
val randomChoicesBy : randomizer : (unit -> float) -> count : int -> source : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns random elements, chosen with a given random number generator; an element can repeat.
/// </summary>
/// <param name="random">The random number generator.</param>
/// <param name="count">The number of elements to choose.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The chosen elements.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="random"/> is <see langword="null"/>.</exception>
/// <exception cref="T:System.ArgumentException">Thrown when the count is negative or the flat list is empty.</exception>
/// <remarks>O(count).</remarks>
[<CompiledName "RandomChoicesWith">]
val randomChoicesWith : random : Random -> count : int -> source : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns random elements at distinct indices, chosen with <see cref="P:System.Random.Shared"/>.
/// </summary>
/// <param name="count">The number of elements to choose.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The chosen elements.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the count is negative or exceeds the length.</exception>
/// <remarks>O(count).</remarks>
[<CompiledName "RandomSample">]
val randomSample : count : int -> source : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns random elements at distinct indices, chosen with a function that returns numbers in [0, 1).
/// </summary>
/// <param name="randomizer">The function that returns a random number in [0, 1).</param>
/// <param name="count">The number of elements to choose.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The chosen elements.</returns>
/// <exception cref="T:System.ArgumentException">Thrown when the count is negative or exceeds the length.</exception>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when the randomizer returns a number outside [0, 1).</exception>
/// <remarks>O(count).</remarks>
[<CompiledName "RandomSampleBy">]
val randomSampleBy : randomizer : (unit -> float) -> count : int -> source : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns random elements at distinct indices, chosen with a given random number generator.
/// </summary>
/// <param name="random">The random number generator.</param>
/// <param name="count">The number of elements to choose.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The chosen elements.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="random"/> is <see langword="null"/>.</exception>
/// <exception cref="T:System.ArgumentException">Thrown when the count is negative or exceeds the length.</exception>
/// <remarks>O(count).</remarks>
[<CompiledName "RandomSampleWith">]
val randomSampleWith : random : Random -> count : int -> source : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the elements in a random order, chosen with <see cref="P:System.Random.Shared"/>.
/// </summary>
/// <param name="source">The input flat list.</param>
/// <returns>The shuffled flat list.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "RandomShuffle">]
val randomShuffle : source : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the elements in a random order, chosen with a function that returns numbers in [0, 1).
/// </summary>
/// <param name="randomizer">The function that returns a random number in [0, 1).</param>
/// <param name="source">The input flat list.</param>
/// <returns>The shuffled flat list.</returns>
/// <exception cref="T:System.ArgumentOutOfRangeException">Thrown when the randomizer returns a number outside [0, 1).</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "RandomShuffleBy">]
val randomShuffleBy : randomizer : (unit -> float) -> source : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns the elements in a random order, chosen with a given random number generator.
/// </summary>
/// <param name="random">The random number generator.</param>
/// <param name="source">The input flat list.</param>
/// <returns>The shuffled flat list.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="random"/> is <see langword="null"/>.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "RandomShuffleWith">]
val randomShuffleWith : random : Random -> source : FlatList<'T> -> FlatList<'T>

// ---- Conversion ----

/// <summary>
/// Returns a read-only memory region over the elements, without a copy.
/// </summary>
/// <param name="array">The input flat list.</param>
/// <returns>The memory region.</returns>
/// <remarks>O(1). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray`1.AsMemory"/>.</remarks>
[<CompiledName "AsMemory">]
val asMemory : array : FlatList<'T> -> ReadOnlyMemory<'T>

/// <summary>
/// Returns a read-only span over the elements, without a copy.
/// </summary>
/// <param name="array">The input flat list.</param>
/// <returns>The span.</returns>
/// <remarks>
/// O(1). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray`1.AsSpan"/>. A range of the span is a
/// view of a range of the flat list that copies nothing.
/// </remarks>
[<CompiledName "AsSpan">]
val asSpan : array : FlatList<'T> -> ReadOnlySpan<'T>

/// <summary>Copies a range of the flat list into an array.</summary>
/// <param name="source">The input flat list.</param>
/// <param name="sourceIndex">The index of the first element to copy.</param>
/// <param name="target">The array to copy to.</param>
/// <param name="targetIndex">The index in the target array of the first copied element.</param>
/// <param name="count">The number of elements to copy.</param>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="target"/> is <see langword="null"/>.</exception>
/// <exception cref="T:System.ArgumentException">Thrown when a range is outside its flat list or array.</exception>
/// <remarks>O(count).</remarks>
[<CompiledName "CopyTo">]
val blit : source : FlatList<'T> -> sourceIndex : int -> target : 'T array -> targetIndex : int -> count : int -> unit

/// <summary>Returns a new array with the elements.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>A copy of the elements.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "ToArray">]
val toArray : array : FlatList<'T> -> 'T array

/// <summary>Returns a list of the elements.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The list of the elements.</returns>
/// <remarks>O(n).</remarks>
[<CompiledName "ToList">]
val toList : array : FlatList<'T> -> 'T list

/// <summary>
/// Returns the flat list as a sequence.
/// </summary>
/// <param name="array">The input flat list.</param>
/// <returns>The sequence of the elements.</returns>
/// <remarks>
/// O(1). A flat list is a struct, so the conversion boxes it: each call allocates one object of 24 bytes on a 64-bit
/// runtime, whatever the length of the flat list. The sequence implements
/// <see cref="T:System.Collections.Generic.IReadOnlyList`1"/>, <see cref="T:System.Collections.Generic.ICollection`1"/>
/// and <see cref="T:System.Collections.Generic.IList`1"/>, so that the functions of
/// <see cref="T:Microsoft.FSharp.Collections.SeqModule"/> and of <see cref="T:System.Linq.Enumerable"/> that look for
/// these interfaces take the length, the last element or a copy of the elements without an enumerator.
/// </remarks>
[<CompiledName "ToSeq">]
val toSeq : array : FlatList<'T> -> seq<'T>

// ---- Type-specific ----

/// <summary>Returns the empty flat list.</summary>
/// <param name="array">The input flat list.</param>
/// <returns>The empty flat list.</returns>
/// <remarks>
/// O(1). The function wraps <see cref="M:System.Collections.Immutable.ImmutableArray`1.Clear"/>, which returns the empty
/// flat list of <see cref="M:FSharp.Collections.Immutable.FlatList.Empty``1"/>, whatever the input is.
/// </remarks>
[<CompiledName "Clear">]
val clear : array : FlatList<'T> -> FlatList<'T>

/// <summary>
/// Returns whether the immutable array is a default value without an underlying array.
/// </summary>
/// <param name="array">The input flat list, which can be a default value.</param>
/// <returns><see langword="true"/> for a default value.</returns>
/// <remarks>O(1). The function wraps <see cref="P:System.Collections.Immutable.ImmutableArray`1.IsDefault"/>.</remarks>
[<CompiledName "IsDefault">]
val isDefault : array : FlatList<'T> -> bool

/// <summary>
/// Returns whether the immutable array is a default value or empty.
/// </summary>
/// <param name="array">The input flat list, which can be a default value.</param>
/// <returns><see langword="true"/> for a default value or an empty flat list.</returns>
/// <remarks>O(1). The function wraps <see cref="P:System.Collections.Immutable.ImmutableArray`1.IsDefaultOrEmpty"/>.</remarks>
[<CompiledName "IsDefaultOrEmpty">]
val isDefaultOrEmpty : array : FlatList<'T> -> bool

/// <summary>
/// Functions that process the elements of a flat list in parallel.
/// </summary>
/// <remarks>
/// <para>
/// The module mirrors <see cref="T:Microsoft.FSharp.Collections.ArrayModule.Parallel"/>: each function has the semantics,
/// the argument checks and the exceptions of the function with the same name in that module. The functions
/// read the underlying array without a copy and never change it; the in-place sorts of that module have no counterpart.
/// </para>
/// <para>
/// The functions call their function arguments on several threads at once and in an unspecified order, so the function
/// arguments must be thread-safe. An exception that a function argument throws can reach the caller wrapped in an
/// <see cref="T:System.AggregateException"/>.
/// </para>
/// <para>
/// A default immutable array throws <see cref="T:System.ArgumentNullException"/>, as
/// <see cref="T:Microsoft.FSharp.Collections.ArrayModule.Parallel"/> does for a <see langword="null"/> array.
/// </para>
/// <para>
/// Functions that return an optional value return a <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1"/>, and
/// functions that return tuples return struct tuples. The namespaces <see cref="N:FSharp.Collections.Immutable.Option"/>
/// and <see cref="N:FSharp.Collections.Immutable.Tuple"/> contain a module with the same name whose functions use options
/// and reference tuples instead.
/// </para>
/// </remarks>
[<RequireQualifiedAccess>]
module Parallel =

    // ---- Creation ----

    /// <summary>
    /// Creates a flat list from a function of the index, in parallel.
    /// </summary>
    /// <param name="count">The length of the flat list.</param>
    /// <param name="initializer">The function that computes the element at each index, called in parallel.</param>
    /// <returns>The created flat list.</returns>
    /// <exception cref="T:System.OverflowException">Thrown when <paramref name="count"/> is negative.</exception>
    /// <remarks>
    /// O(n). A negative count throws <see cref="T:System.OverflowException"/>, as in
    /// <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Parallel.Initialize``1(System.Int32,Microsoft.FSharp.Core.FSharpFunc{System.Int32,``0})"/>,
    /// where the sequential function throws <see cref="T:System.ArgumentException"/>.
    /// </remarks>
    [<CompiledName "Initialize">]
    val init : count : int -> initializer : (int -> 'T) -> FlatList<'T>

    // ---- Search ----

    /// <summary>
    /// Returns whether any element satisfies the predicate.
    /// </summary>
    /// <param name="predicate">The function to test the elements, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns><see langword="true"/> when an element satisfies the predicate.</returns>
    /// <remarks>
    /// O(n). An element that satisfies the predicate stops the tests of the other elements as soon as possible.
    /// </remarks>
    [<CompiledName "Exists">]
    val exists : predicate : ('T -> bool) -> array : FlatList<'T> -> bool

    /// <summary>
    /// Returns whether all elements satisfy the predicate.
    /// </summary>
    /// <param name="predicate">The function to test the elements, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns><see langword="true"/> when every element satisfies the predicate.</returns>
    /// <remarks>
    /// O(n). An element that does not satisfy the predicate stops the tests of the other elements as soon as possible.
    /// </remarks>
    [<CompiledName "ForAll">]
    val forall : predicate : ('T -> bool) -> array : FlatList<'T> -> bool

    /// <summary>
    /// Returns the first element that satisfies the predicate, or
    /// <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
    /// </summary>
    /// <param name="predicate">The function to test the elements, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>
    /// The first element that satisfies the predicate, or
    /// <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
    /// </returns>
    /// <remarks>
    /// O(n). The predicate can also run for elements after the first one that satisfies it.
    /// </remarks>
    [<CompiledName "TryFind">]
    val tryFind : predicate : ('T -> bool) -> array : FlatList<'T> -> 'T voption

    /// <summary>
    /// Returns the index of the first element that satisfies the predicate, or
    /// <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
    /// </summary>
    /// <param name="predicate">The function to test the elements, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>
    /// The index of the first element that satisfies the predicate, or
    /// <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
    /// </returns>
    /// <remarks>
    /// O(n). The predicate can also run for elements after the first one that satisfies it.
    /// </remarks>
    [<CompiledName "TryFindIndex">]
    val tryFindIndex : predicate : ('T -> bool) -> array : FlatList<'T> -> int voption

    /// <summary>
    /// Returns the first value that the chooser returns for the elements, or
    /// <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
    /// </summary>
    /// <param name="chooser">
    /// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/> to go on,
    /// called in parallel.
    /// </param>
    /// <param name="array">The input flat list.</param>
    /// <returns>
    /// The value for the first element that the chooser returns a value for, or
    /// <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/>.
    /// </returns>
    /// <remarks>
    /// O(n). The chooser can also run for elements after the first one that it returns a value for.
    /// </remarks>
    [<CompiledName "TryPick">]
    val tryPick : chooser : ('T -> 'U voption) -> array : FlatList<'T> -> 'U voption

    // ---- Transformation ----

    /// <summary>
    /// Returns the values that the chooser returns for the elements.
    /// </summary>
    /// <param name="chooser">
    /// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/> to skip
    /// the element, called in parallel.
    /// </param>
    /// <param name="array">The input flat list.</param>
    /// <returns>The chosen values, in the order of their elements.</returns>
    /// <remarks>O(n).</remarks>
    [<CompiledName "Choose">]
    val choose : chooser : ('T -> 'U voption) -> array : FlatList<'T> -> FlatList<'U>

    /// <summary>
    /// Concatenates the flat lists that a function returns for the elements.
    /// </summary>
    /// <param name="mapping">The function that returns a flat list for each element, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>The concatenation of the returned flat lists, in the order of the elements.</returns>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the mapping returns a default flat list.</exception>
    /// <remarks>O(n + the total length of the returned flat lists).</remarks>
    [<CompiledName "Collect">]
    val collect : mapping : ('T -> FlatList<'U>) -> array : FlatList<'T> -> FlatList<'U>

    /// <summary>Returns the elements that satisfy the predicate.</summary>
    /// <param name="predicate">The function to test the elements, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>The elements that satisfy the predicate, in their order.</returns>
    /// <remarks>O(n).</remarks>
    [<CompiledName "Filter">]
    val filter : predicate : ('T -> bool) -> array : FlatList<'T> -> FlatList<'T>

    /// <summary>Returns the results of a function applied to each element.</summary>
    /// <param name="mapping">The function to transform the elements, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>The results, in the order of the elements.</returns>
    /// <remarks>O(n).</remarks>
    [<CompiledName "Map">]
    val map : mapping : ('T -> 'U) -> array : FlatList<'T> -> FlatList<'U>

    /// <summary>
    /// Returns the results of a function applied to each element and its index.
    /// </summary>
    /// <param name="mapping">The function to transform the elements, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>The results, in the order of the elements.</returns>
    /// <remarks>O(n).</remarks>
    [<CompiledName "MapIndexed">]
    val mapi : mapping : (int -> 'T -> 'U) -> array : FlatList<'T> -> FlatList<'U>

    /// <summary>
    /// Combines two flat lists into a flat list of pairs, in parallel.
    /// </summary>
    /// <param name="array1">The first flat list.</param>
    /// <param name="array2">The second flat list.</param>
    /// <returns>The pairs of elements at the same index.</returns>
    /// <exception cref="T:System.ArgumentException">Thrown when the flat lists have different lengths.</exception>
    /// <remarks>O(n).</remarks>
    [<CompiledName "Zip">]
    val zip : array1 : FlatList<'T1> -> array2 : FlatList<'T2> -> FlatList<struct ('T1 * 'T2)>

    // ---- Folding ----

    /// <summary>
    /// Returns the average of the elements, which are added in parallel.
    /// </summary>
    /// <param name="array">The input flat list.</param>
    /// <returns>The average.</returns>
    /// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
    /// <remarks>
    /// O(n). The elements are added in chunks, so a floating-point average can differ in its last digits from the
    /// sequential one.
    /// </remarks>
    [<CompiledName "Average">]
    val inline average :
        array : FlatList<'T> -> 'T
            when 'T : (static member (+) : 'T * 'T -> 'T) and 'T : (static member DivideByInt : 'T * int -> 'T)

    /// <summary>
    /// Returns the average of the results of a function applied to each element.
    /// </summary>
    /// <param name="projection">The function to transform the elements, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>The average of the results.</returns>
    /// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
    /// <remarks>
    /// O(n). The results are added in chunks, so a floating-point average can differ in its last digits from the
    /// sequential one.
    /// </remarks>
    [<CompiledName "AverageBy">]
    val inline averageBy :
        projection : ('T -> 'U) -> array : FlatList<'T> -> 'U
            when 'U : (static member (+) : 'U * 'U -> 'U) and 'U : (static member DivideByInt : 'U * int -> 'U)

    /// <summary>Applies an action to each element, in parallel.</summary>
    /// <param name="action">The action, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <remarks>O(n).</remarks>
    [<CompiledName "Iterate">]
    val iter : action : ('T -> unit) -> array : FlatList<'T> -> unit

    /// <summary>
    /// Applies an action to each element and its index, in parallel.
    /// </summary>
    /// <param name="action">The action, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <remarks>O(n).</remarks>
    [<CompiledName "IterateIndexed">]
    val iteri : action : (int -> 'T -> unit) -> array : FlatList<'T> -> unit

    /// <summary>Returns the greatest element, in F# generic comparison.</summary>
    /// <param name="array">The input flat list.</param>
    /// <returns>The greatest element.</returns>
    /// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
    /// <remarks>
    /// <para>
    /// O(n). The elements are compared in parallel chunks. The function is inline, as
    /// <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Parallel.Max``1(``0[])"/> is, so that the comparison is
    /// compiled for the element type of the caller.
    /// </para>
    /// <para>
    /// In a build that optimizes, elements of an integer or floating-point type of F#, a character, a Boolean, a decimal,
    /// a string, a <see cref="T:System.DateTime"/> or an enumeration are compared without boxing. Elements of any other
    /// value type, such as a <see cref="T:System.TimeSpan"/> or a struct tuple, are boxed in each comparison, as the
    /// FSharp.Core function boxes them.
    /// </para>
    /// </remarks>
    [<CompiledName "Max">]
    val inline max : array : FlatList<'T> -> 'T when 'T : comparison

    /// <summary>Returns an element with the greatest result of a projection.</summary>
    /// <param name="projection">The function to transform the elements for the comparison, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>An element with the greatest result; which one of several such elements is not specified.</returns>
    /// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
    /// <remarks>
    /// <para>
    /// O(n). The function is inline, as
    /// <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Parallel.MaxBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},``0[])"/>
    /// is, so that the comparison is compiled for the type of the results.
    /// </para>
    /// <para>
    /// In a build that optimizes, results of an integer or floating-point type of F#, a character, a Boolean, a decimal, a
    /// string, a <see cref="T:System.DateTime"/> or an enumeration are compared without boxing. Results of any other value
    /// type, such as a <see cref="T:System.TimeSpan"/> or a struct tuple, are boxed in each comparison, as the FSharp.Core
    /// function boxes them.
    /// </para>
    /// </remarks>
    [<CompiledName "MaxBy">]
    val inline maxBy : projection : ('T -> 'U) -> array : FlatList<'T> -> 'T when 'U : comparison

    /// <summary>Returns the smallest element, in F# generic comparison.</summary>
    /// <param name="array">The input flat list.</param>
    /// <returns>The smallest element.</returns>
    /// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
    /// <remarks>
    /// <para>
    /// O(n). The elements are compared in parallel chunks. The function is inline, as
    /// <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Parallel.Min``1(``0[])"/> is, so that the comparison is
    /// compiled for the element type of the caller.
    /// </para>
    /// <para>
    /// In a build that optimizes, elements of an integer or floating-point type of F#, a character, a Boolean, a decimal,
    /// a string, a <see cref="T:System.DateTime"/> or an enumeration are compared without boxing. Elements of any other
    /// value type, such as a <see cref="T:System.TimeSpan"/> or a struct tuple, are boxed in each comparison, as the
    /// FSharp.Core function boxes them.
    /// </para>
    /// </remarks>
    [<CompiledName "Min">]
    val inline min : array : FlatList<'T> -> 'T when 'T : comparison

    /// <summary>Returns an element with the smallest result of a projection.</summary>
    /// <param name="projection">The function to transform the elements for the comparison, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>An element with the smallest result; which one of several such elements is not specified.</returns>
    /// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
    /// <remarks>
    /// <para>
    /// O(n). The function is inline, as
    /// <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Parallel.MinBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},``0[])"/>
    /// is, so that the comparison is compiled for the type of the results.
    /// </para>
    /// <para>
    /// In a build that optimizes, results of an integer or floating-point type of F#, a character, a Boolean, a decimal, a
    /// string, a <see cref="T:System.DateTime"/> or an enumeration are compared without boxing. Results of any other value
    /// type, such as a <see cref="T:System.TimeSpan"/> or a struct tuple, are boxed in each comparison, as the FSharp.Core
    /// function boxes them.
    /// </para>
    /// </remarks>
    [<CompiledName "MinBy">]
    val inline minBy : projection : ('T -> 'U) -> array : FlatList<'T> -> 'T when 'U : comparison

    /// <summary>Combines the elements with a function, in parallel.</summary>
    /// <param name="reduction">
    /// The function that combines two values. It combines the elements in parallel chunks and then the results of the
    /// chunks, so it must be associative and commutative for a result that does not depend on the chunks.
    /// </param>
    /// <param name="array">The input flat list.</param>
    /// <returns>The combined value.</returns>
    /// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
    /// <remarks>O(n).</remarks>
    [<CompiledName "Reduce">]
    val reduce : reduction : ('T -> 'T -> 'T) -> array : FlatList<'T> -> 'T

    /// <summary>
    /// Combines the results of a function applied to each element with another function, in parallel.
    /// </summary>
    /// <param name="projection">The function to transform the elements, called in parallel.</param>
    /// <param name="reduction">
    /// The function that combines two results. It combines the results in parallel chunks and then the results of the
    /// chunks, so it must be associative and commutative for a result that does not depend on the chunks.
    /// </param>
    /// <param name="array">The input flat list.</param>
    /// <returns>The combined value.</returns>
    /// <exception cref="T:System.ArgumentException">Thrown when the flat list is empty.</exception>
    /// <remarks>
    /// O(n). The sequential module has no counterpart: the value is the reduction of the mapped elements.
    /// </remarks>
    [<CompiledName "ReduceBy">]
    val reduceBy : projection : ('T -> 'U) -> reduction : ('U -> 'U -> 'U) -> array : FlatList<'T> -> 'U

    /// <summary>
    /// Returns the sum of the elements, which are added in parallel.
    /// </summary>
    /// <param name="array">The input flat list.</param>
    /// <returns>The sum; zero for an empty flat list.</returns>
    /// <remarks>
    /// O(n). The elements are added in chunks, so a floating-point sum can differ in its last digits from the sequential
    /// one.
    /// </remarks>
    [<CompiledName "Sum">]
    val inline sum : array : FlatList<'T> -> 'T when 'T : (static member (+) : 'T * 'T -> 'T) and 'T : (static member Zero : 'T)

    /// <summary>
    /// Returns the sum of the results of a function applied to each element.
    /// </summary>
    /// <param name="projection">The function to transform the elements, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>The sum of the results; zero for an empty flat list.</returns>
    /// <remarks>
    /// O(n). The results are added in chunks, so a floating-point sum can differ in its last digits from the sequential
    /// one.
    /// </remarks>
    [<CompiledName "SumBy">]
    val inline sumBy :
        projection : ('T -> 'U) -> array : FlatList<'T> -> 'U
            when 'U : (static member (+) : 'U * 'U -> 'U) and 'U : (static member Zero : 'U)

    // ---- Partitioning and grouping ----

    /// <summary>
    /// Groups the elements by the key of a projection.
    /// </summary>
    /// <param name="projection">The function that returns the key of an element, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>
    /// The keys with their elements. The order of the keys and the order of the elements of a key are not specified.
    /// </returns>
    /// <remarks>
    /// O(n). The keys compare in F# structural equality, except that keys of type <see cref="T:System.Double"/> and
    /// <see cref="T:System.Single"/> compare as in
    /// <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Parallel.GroupBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},``0[])"/>,
    /// which puts all NaN keys in one group.
    /// </remarks>
    [<CompiledName "GroupBy">]
    val groupBy : projection : ('T -> 'Key) -> array : FlatList<'T> -> FlatList<struct ('Key * FlatList<'T>)> when 'Key : equality

    /// <summary>Splits the elements by a predicate.</summary>
    /// <param name="predicate">The function to test the elements, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>The elements that satisfy the predicate and the other ones, both in their order.</returns>
    /// <remarks>O(n).</remarks>
    [<CompiledName "Partition">]
    val partition : predicate : ('T -> bool) -> array : FlatList<'T> -> struct (FlatList<'T> * FlatList<'T>)

    /// <summary>
    /// Splits the elements by the choice that a function returns for them.
    /// </summary>
    /// <param name="partitioner">
    /// The function that returns <see cref="T:Microsoft.FSharp.Core.FSharpChoice`2.Choice1Of2"/> or
    /// <see cref="T:Microsoft.FSharp.Core.FSharpChoice`2.Choice2Of2"/> for an element, called in parallel.
    /// </param>
    /// <param name="array">The input flat list.</param>
    /// <returns>The values of the first choices and of the second choices, both in the order of the elements.</returns>
    /// <remarks>O(n).</remarks>
    [<CompiledName "PartitionWith">]
    val partitionWith : partitioner : ('T -> Choice<'T1, 'T2>) -> array : FlatList<'T> -> struct (FlatList<'T1> * FlatList<'T2>)

    // ---- Sorting ----

    /// <summary>
    /// Sorts the elements in parallel, in the order of F# generic comparison.
    /// </summary>
    /// <param name="array">The input flat list.</param>
    /// <returns>The sorted flat list.</returns>
    /// <remarks>
    /// O(n log n). This is not a stable sort, as
    /// <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Parallel.Sort``1(``0[])"/>.
    /// </remarks>
    [<CompiledName "Sort">]
    val sort : array : FlatList<'T> -> FlatList<'T> when 'T : comparison

    /// <summary>
    /// Sorts the elements in parallel by the result of a projection, in the order of F# generic comparison.
    /// </summary>
    /// <param name="projection">The function that returns the key of an element, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>The sorted flat list.</returns>
    /// <remarks>O(n log n). This is not a stable sort.</remarks>
    [<CompiledName "SortBy">]
    val sortBy : projection : ('T -> 'Key) -> array : FlatList<'T> -> FlatList<'T> when 'Key : comparison

    /// <summary>
    /// Sorts the elements in parallel by the result of a projection, in descending order.
    /// </summary>
    /// <param name="projection">The function that returns the key of an element, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>The sorted flat list.</returns>
    /// <remarks>O(n log n). This is not a stable sort.</remarks>
    [<CompiledName "SortByDescending">]
    val sortByDescending : projection : ('T -> 'Key) -> array : FlatList<'T> -> FlatList<'T> when 'Key : comparison

    /// <summary>
    /// Sorts the elements in parallel, in descending order of F# generic comparison.
    /// </summary>
    /// <param name="array">The input flat list.</param>
    /// <returns>The sorted flat list.</returns>
    /// <remarks>O(n log n). This is not a stable sort.</remarks>
    [<CompiledName "SortDescending">]
    val sortDescending : array : FlatList<'T> -> FlatList<'T> when 'T : comparison

    /// <summary>Sorts the elements in parallel with a comparison function.</summary>
    /// <param name="comparer">The function that compares two elements, called in parallel.</param>
    /// <param name="array">The input flat list.</param>
    /// <returns>The sorted flat list.</returns>
    /// <remarks>O(n log n). This is not a stable sort.</remarks>
    [<CompiledName "SortWith">]
    val sortWith : comparer : ('T -> 'T -> int) -> array : FlatList<'T> -> FlatList<'T>
