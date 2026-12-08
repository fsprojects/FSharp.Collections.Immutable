/// <summary>
/// The conversions that end a pipeline of <see cref="T:Microsoft.FSharp.Collections.SeqModule"/> functions with a
/// collection of the library.
/// </summary>
[<RequireQualifiedAccess>]
module FSharp.Collections.Immutable.Seq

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
/// Creates an indexed list from the elements of a sequence.
/// </summary>
/// <param name="source">The input sequence.</param>
/// <returns>The indexed list of the elements of the sequence.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="source"/> is <see langword="null"/> or a default flat list.</exception>
/// <remarks>
/// O(n). The same as <see cref="M:FSharp.Collections.Immutable.IndexedList.OfSeq``1(System.Collections.Generic.IEnumerable{``0})"/>:
/// an indexed list is returned as it is, without a copy.
/// </remarks>
[<CompiledName "ToIndexedList">]
val toIndexedList : source : seq<'T> -> IndexedList<'T>

/// <summary>
/// Creates a stack from the elements of a sequence.
/// </summary>
/// <param name="source">The input sequence.</param>
/// <returns>The stack of the elements of the sequence, with the first element on top.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="source"/> is <see langword="null"/> or a default flat list.</exception>
/// <remarks>
/// O(n). The same as <see cref="M:FSharp.Collections.Immutable.Stack.OfSeq``1(System.Collections.Generic.IEnumerable{``0})"/>:
/// a stack is returned as it is, without a copy.
/// </remarks>
[<CompiledName "ToStack">]
val toStack : source : seq<'T> -> Stack<'T>
