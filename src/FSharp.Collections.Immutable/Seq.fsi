namespace FSharp.Collections.Immutable

open System.Collections.Generic

/// <summary>
/// The conversions that end a pipeline of <see cref="T:Microsoft.FSharp.Collections.SeqModule"/> functions with a map:
/// static members, each overloaded for key/value pairs, reference tuples and struct tuples, because a function of a module
/// takes one shape.
/// </summary>
[<AbstractClass; Sealed>]
type Seq =

    // ---- Conversion ----

    /// <summary>
    /// Creates a frozen map from a sequence of key/value pairs, such as a dictionary or another map.
    /// </summary>
    /// <param name="elements">The input sequence.</param>
    /// <returns>The frozen map of the bindings, with the default comparers.</returns>
    /// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="elements"/> is <see langword="null"/> or a default flat list.</exception>
    /// <remarks>
    /// O(n). The same as <see cref="M:FSharp.Collections.Immutable.FrozenMapExtensions.OfSeq``2(System.Collections.Generic.IEnumerable{System.Collections.Generic.KeyValuePair{``0,``1}})"/>,
    /// which says what happens to a repeated key and when the input comes back as it is.
    /// </remarks>
    [<CompiledName "ToFrozenMap">]
    static member toFrozenMap : elements : seq<KeyValuePair<'Key, 'Value>> -> FrozenMap<'Key, 'Value> when 'Key : not null

    /// <summary>
    /// Creates a frozen map from a sequence of reference tuples.
    /// </summary>
    /// <param name="elements">The input sequence.</param>
    /// <returns>The frozen map of the bindings, with the default comparers.</returns>
    /// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="elements"/> is <see langword="null"/> or a default flat list.</exception>
    /// <remarks>
    /// O(n). The same as <see cref="M:FSharp.Collections.Immutable.FrozenMapExtensions.OfSeq``2(System.Collections.Generic.IEnumerable{System.Tuple{``0,``1}})"/>,
    /// which says what happens to a repeated key and when the input comes back as it is.
    /// </remarks>
    [<CompiledName "ToFrozenMap">]
    static member toFrozenMap : elements : seq<'Key * 'Value> -> FrozenMap<'Key, 'Value> when 'Key : not null

    /// <summary>
    /// Creates a frozen map from a sequence of struct tuples.
    /// </summary>
    /// <param name="elements">The input sequence.</param>
    /// <returns>The frozen map of the bindings, with the default comparers.</returns>
    /// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="elements"/> is <see langword="null"/> or a default flat list.</exception>
    /// <remarks>
    /// O(n). The same as <see cref="M:FSharp.Collections.Immutable.FrozenMapExtensions.OfSeq``2(System.Collections.Generic.IEnumerable{System.ValueTuple{``0,``1}})"/>,
    /// which says what happens to a repeated key and when the input comes back as it is.
    /// </remarks>
    [<CompiledName "ToFrozenMap">]
    static member toFrozenMap : elements : seq<struct ('Key * 'Value)> -> FrozenMap<'Key, 'Value> when 'Key : not null

    /// <summary>
    /// Creates a hash map from a sequence of key/value pairs, such as a dictionary or another map.
    /// </summary>
    /// <param name="elements">The input sequence.</param>
    /// <returns>The hash map of the bindings, with the default comparers.</returns>
    /// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="elements"/> is <see langword="null"/> or a default flat list.</exception>
    /// <remarks>
    /// O(n log n). The same as <see cref="M:FSharp.Collections.Immutable.HashMapExtensions.OfSeq``2(System.Collections.Generic.IEnumerable{System.Collections.Generic.KeyValuePair{``0,``1}})"/>,
    /// which says what happens to a repeated key and when the input comes back as it is.
    /// </remarks>
    [<CompiledName "ToHashMap">]
    static member toHashMap : elements : seq<KeyValuePair<'Key, 'Value>> -> HashMap<'Key, 'Value> when 'Key : not null

    /// <summary>
    /// Creates a hash map from a sequence of reference tuples.
    /// </summary>
    /// <param name="elements">The input sequence.</param>
    /// <returns>The hash map of the bindings, with the default comparers.</returns>
    /// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="elements"/> is <see langword="null"/> or a default flat list.</exception>
    /// <remarks>
    /// O(n log n). The same as <see cref="M:FSharp.Collections.Immutable.HashMapExtensions.OfSeq``2(System.Collections.Generic.IEnumerable{System.Tuple{``0,``1}})"/>,
    /// which says what happens to a repeated key and when the input comes back as it is.
    /// </remarks>
    [<CompiledName "ToHashMap">]
    static member toHashMap : elements : seq<'Key * 'Value> -> HashMap<'Key, 'Value> when 'Key : not null

    /// <summary>
    /// Creates a hash map from a sequence of struct tuples.
    /// </summary>
    /// <param name="elements">The input sequence.</param>
    /// <returns>The hash map of the bindings, with the default comparers.</returns>
    /// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="elements"/> is <see langword="null"/> or a default flat list.</exception>
    /// <remarks>
    /// O(n log n). The same as <see cref="M:FSharp.Collections.Immutable.HashMapExtensions.OfSeq``2(System.Collections.Generic.IEnumerable{System.ValueTuple{``0,``1}})"/>,
    /// which says what happens to a repeated key and when the input comes back as it is.
    /// </remarks>
    [<CompiledName "ToHashMap">]
    static member toHashMap : elements : seq<struct ('Key * 'Value)> -> HashMap<'Key, 'Value> when 'Key : not null

/// <summary>
/// The conversions that end a pipeline of <see cref="T:Microsoft.FSharp.Collections.SeqModule"/> functions with a
/// collection of the library.
/// </summary>
[<RequireQualifiedAccess>]
module Seq =

    // ---- Conversion ----

    /// <summary>
    /// Creates a flat list from a copy of a sequence.
    /// </summary>
    /// <param name="source">The input sequence.</param>
    /// <returns>The flat list of the elements of the sequence.</returns>
    /// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="source"/> is <see langword="null"/> or a default flat list.</exception>
    /// <remarks>
    /// O(n). The same as <see cref="M:FSharp.Collections.Immutable.FlatList.OfSeq``1(System.Collections.Generic.IEnumerable{``0})"/>:
    /// a flat list is returned as it is, without a copy.
    /// </remarks>
    [<CompiledName "ToFlatList">]
    val toFlatList : source : seq<'T> -> FlatList<'T>
