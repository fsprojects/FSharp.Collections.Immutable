namespace FSharp.Collections.Immutable

open System

/// <summary>
/// The body of an <c>indexedList { }</c> expression: a function that adds the elements to a builder.
/// </summary>
/// <remarks>
/// The type is public because the inline members of the expression use it. It is hidden from completion, and its use in
/// other code is a warning, as it is for the types that FSharp.Core keeps for the same purpose.
/// </remarks>
[<CompilerMessage("This construct is for use by compiled F# code and should not be used directly", 1204, IsHidden = true)>]
type IndexedListBuffer<'T> = IndexedList<'T>.Builder -> unit

// The members of the expression are the compiled F# code that the message of the abbreviation is about
#nowarn 1204

/// <summary>The builder of the <c>indexedList { }</c> computation expression.</summary>
/// <remarks>
/// <para>
/// The expression collects its elements in an <see cref="T:System.Collections.Immutable.ImmutableList`1.Builder"/> and
/// returns its tree without a copy.
/// </para>
/// <para>
/// The compiler makes a function of what follows an element, and a function cannot keep a span. So a span in
/// <see langword="yield!"/> or <see langword="for"/> has to be created and used before the next element that the expression
/// adds, such as <c>yield! array.AsSpan (1, 2)</c>: a span that comes from outside the expression, or that is read after
/// the next element, does not compile. A memory has no such limit.
/// </para>
/// </remarks>
[<Sealed>]
type IndexedListCE =

    /// <summary>Creates the builder of the expression.</summary>
    new : unit -> IndexedListCE

    /// <summary>An expression without elements.</summary>
    member inline Zero : unit -> IndexedListBuffer<'T>

    /// <summary>Adds an element.</summary>
    member inline Yield : item : 'T -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of a sequence.</summary>
    /// <remarks>
    /// The elements of an <see cref="T:System.Collections.Immutable.ImmutableList`1.Builder"/> given as a sequence are added
    /// without a copy: the builder shares the nodes of its tree.
    /// </remarks>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the sequence is <see langword="null"/> or a default flat list.</exception>
    member inline YieldFrom : items : seq<'T> -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of an array.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the array is <see langword="null"/>.</exception>
    member inline YieldFrom : items : 'T array -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of an indexed list.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the indexed list is <see langword="null"/>.</exception>
    member inline YieldFrom : items : IndexedList<'T> -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of a span.</summary>
    member inline YieldFrom : items : ReadOnlySpan<'T> -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of a span.</summary>
    member inline YieldFrom : items : Span<'T> -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of a memory.</summary>
    member inline YieldFrom : items : ReadOnlyMemory<'T> -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of a memory.</summary>
    member inline YieldFrom : items : Memory<'T> -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of another expression body.</summary>
    member inline YieldFrom : buffer : IndexedListBuffer<'T> -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of two parts of the expression, in order.</summary>
    member inline Combine : first : IndexedListBuffer<'T> * second : IndexedListBuffer<'T> -> IndexedListBuffer<'T>

    /// <summary>
    /// Runs the body of the expression each time the elements are collected.
    /// </summary>
    member inline Delay : [<InlineIfLambda>] delayed : (unit -> IndexedListBuffer<'T>) -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a sequence.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the sequence is <see langword="null"/> or a default flat list.</exception>
    member inline For : source : seq<'U> * [<InlineIfLambda>] body : ('U -> IndexedListBuffer<'T>) -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a span.</summary>
    /// <remarks>The items of the span are copied into an array first.</remarks>
    member inline For :
        source : ReadOnlySpan<'U> * [<InlineIfLambda>] body : ('U -> IndexedListBuffer<'T>) -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a span.</summary>
    /// <remarks>The items of the span are copied into an array first.</remarks>
    member inline For : source : Span<'U> * [<InlineIfLambda>] body : ('U -> IndexedListBuffer<'T>) -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a memory.</summary>
    member inline For :
        source : ReadOnlyMemory<'U> * [<InlineIfLambda>] body : ('U -> IndexedListBuffer<'T>) -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a memory.</summary>
    member inline For : source : Memory<'U> * [<InlineIfLambda>] body : ('U -> IndexedListBuffer<'T>) -> IndexedListBuffer<'T>

    /// <summary>Adds the elements of the body while the guard holds.</summary>
    member inline While : [<InlineIfLambda>] guard : (unit -> bool) * body : IndexedListBuffer<'T> -> IndexedListBuffer<'T>

    /// <summary>Handles the exceptions of the body.</summary>
    member inline TryWith :
        body : IndexedListBuffer<'T> * [<InlineIfLambda>] handler : (exn -> IndexedListBuffer<'T>) -> IndexedListBuffer<'T>

    /// <summary>Runs the compensation after the body.</summary>
    member inline TryFinally :
        body : IndexedListBuffer<'T> * [<InlineIfLambda>] compensation : (unit -> unit) -> IndexedListBuffer<'T>

    /// <summary>Disposes a resource after the body.</summary>
    member inline Using :
        resource : 'Resource * [<InlineIfLambda>] body : ('Resource -> IndexedListBuffer<'T>) -> IndexedListBuffer<'T>
            when 'Resource :> IDisposable | null

    /// <summary>Collects the elements of the expression.</summary>
    member Run : buffer : IndexedListBuffer<'T> -> IndexedList<'T>

#warnon 1204
