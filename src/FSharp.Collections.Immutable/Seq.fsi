/// <summary>
/// The conversions that end a pipeline of <see cref="T:Microsoft.FSharp.Collections.SeqModule"/> functions with a
/// collection of the library.
/// </summary>
[<RequireQualifiedAccess>]
module FSharp.Collections.Immutable.Seq

open System.Collections.Frozen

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

/// <summary>
/// Creates a frozen set from the elements of a sequence.
/// </summary>
/// <param name="elements">The input sequence.</param>
/// <returns>The frozen set of the distinct elements of the sequence.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="elements"/> is <see langword="null"/> or a default flat list.</exception>
/// <remarks>
/// O(n). The same as <see cref="M:FSharp.Collections.Immutable.FrozenSet.OfSeq``1(System.Collections.Generic.IEnumerable{``0})"/>:
/// a frozen set with the default comparer is returned as it is, without a copy.
/// </remarks>
[<CompiledName "ToFrozenSet">]
val toFrozenSet : elements : seq<'T> -> FrozenSet<'T>

/// <summary>
/// Creates a hash set from the elements of a sequence.
/// </summary>
/// <param name="elements">The input sequence.</param>
/// <returns>The hash set of the distinct elements of the sequence.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="elements"/> is <see langword="null"/> or a default flat list.</exception>
/// <remarks>
/// O(n log n). The same as <see cref="M:FSharp.Collections.Immutable.HashSet.OfSeq``1(System.Collections.Generic.IEnumerable{``0})"/>:
/// a hash set with the default comparer is returned as it is, without a copy.
/// </remarks>
[<CompiledName "ToHashSet">]
val toHashSet : elements : seq<'T> -> HashSet<'T>
