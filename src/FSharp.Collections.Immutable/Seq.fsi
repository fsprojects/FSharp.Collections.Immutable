/// <summary>
/// The conversions that end a pipeline of <see cref="T:Microsoft.FSharp.Collections.SeqModule"/> functions with a
/// collection of the library.
/// </summary>
[<RequireQualifiedAccess>]
module FSharp.Collections.Immutable.Seq

// ---- Conversion ----

/// <summary>
/// Creates an equatable array from a sequence.
/// </summary>
/// <param name="source">The input sequence.</param>
/// <returns>The equatable array of the elements of the sequence, in the same order.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="source"/> is <see langword="null"/>.</exception>
/// <exception cref="T:System.InvalidOperationException">Thrown when <paramref name="source"/> is a default <see cref="T:System.Collections.Immutable.ImmutableArray`1"/>.</exception>
/// <remarks>
/// O(n). The same as <see cref="M:FSharp.Collections.Immutable.EquatableArray.OfSeq``1(System.Collections.Generic.IEnumerable{``0})"/>:
/// an <see cref="T:System.Collections.Immutable.ImmutableArray`1"/> given as a sequence is not copied.
/// </remarks>
[<CompiledName "ToEquatableArray">]
val toEquatableArray : source : seq<'T> -> EquatableArray<'T>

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
