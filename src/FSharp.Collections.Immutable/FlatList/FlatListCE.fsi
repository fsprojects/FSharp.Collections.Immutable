namespace FSharp.Collections.Immutable

open System

/// <summary>
/// The body of a <c>flatList { }</c> expression: a function that adds the elements to a builder.
/// </summary>
/// <remarks>
/// The type is public because the inline members of the expression use it. It is hidden from completion, and its use in
/// other code is a warning, as it is for the types that FSharp.Core keeps for the same purpose.
/// </remarks>
[<CompilerMessage("This construct is for use by compiled F# code and should not be used directly", 1204, IsHidden = true)>]
type FlatListBuffer<'T> = FlatList<'T>.Builder -> unit

// The members of the expression are the compiled F# code that the message of the abbreviation is about
#nowarn 1204

/// <summary>The builder of the <c>flatList { }</c> computation expression.</summary>
/// <remarks>
/// <para>
/// The expression collects its elements in an <see cref="T:System.Collections.Immutable.ImmutableArray`1.Builder"/> and
/// returns them without a copy when the builder is full. A <see langword="for"/> loop reads a flat list, an array or a
/// memory directly, without boxing it, a span from a copy of its items, and any other source as a sequence. The compiler
/// chooses the overload of <see langword="for"/> by the type of the source, which must be known where the loop is written,
/// as for <see langword="yield!"/>: the source of a loop in a function needs a type annotation when its parameter has none.
/// </para>
/// <para>
/// The compiler makes a function of what follows an element, and a function cannot keep a span. So a span in
/// <see langword="yield!"/> or <see langword="for"/> has to be created and used before the next element that the expression
/// adds, such as <c>yield! array.AsSpan (1, 2)</c>: a span that comes from outside the expression, or that is read after
/// the next element, does not compile. A memory has no such limit.
/// </para>
/// </remarks>
[<Sealed>]
type FlatListCE =

    /// <summary>Creates the builder of the expression.</summary>
    new : unit -> FlatListCE

    /// <summary>An expression without elements.</summary>
    member inline Zero : unit -> FlatListBuffer<'T>

    /// <summary>Adds an element.</summary>
    member inline Yield : item : 'T -> FlatListBuffer<'T>

    /// <summary>Adds the elements of a sequence.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the sequence is <see langword="null"/> or a default flat list.</exception>
    member inline YieldFrom : items : seq<'T> -> FlatListBuffer<'T>

    /// <summary>Adds the elements of an array.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the array is <see langword="null"/>.</exception>
    member inline YieldFrom : items : 'T array -> FlatListBuffer<'T>

    /// <summary>Adds the elements of a flat list.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the flat list is a default flat list.</exception>
    member inline YieldFrom : items : FlatList<'T> -> FlatListBuffer<'T>

    /// <summary>Adds the elements of a span.</summary>
    member inline YieldFrom : items : ReadOnlySpan<'T> -> FlatListBuffer<'T>

    /// <summary>Adds the elements of a span.</summary>
    member inline YieldFrom : items : Span<'T> -> FlatListBuffer<'T>

    /// <summary>Adds the elements of a memory.</summary>
    member inline YieldFrom : items : ReadOnlyMemory<'T> -> FlatListBuffer<'T>

    /// <summary>Adds the elements of a memory.</summary>
    member inline YieldFrom : items : Memory<'T> -> FlatListBuffer<'T>

    /// <summary>Adds the elements of another expression body.</summary>
    member inline YieldFrom : buffer : FlatListBuffer<'T> -> FlatListBuffer<'T>

    /// <summary>Adds the elements of two parts of the expression, in order.</summary>
    member inline Combine : first : FlatListBuffer<'T> * second : FlatListBuffer<'T> -> FlatListBuffer<'T>

    /// <summary>
    /// Runs the body of the expression each time the elements are collected.
    /// </summary>
    member inline Delay : [<InlineIfLambda>] delayed : (unit -> FlatListBuffer<'T>) -> FlatListBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a sequence.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the sequence is <see langword="null"/> or a default flat list.</exception>
    member inline For : source : seq<'U> * [<InlineIfLambda>] body : ('U -> FlatListBuffer<'T>) -> FlatListBuffer<'T>

    /// <summary>Adds the elements of the body for each item of an array.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the array is <see langword="null"/>.</exception>
    member inline For : source : 'U array * [<InlineIfLambda>] body : ('U -> FlatListBuffer<'T>) -> FlatListBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a flat list.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the flat list is a default flat list.</exception>
    member inline For : source : FlatList<'U> * [<InlineIfLambda>] body : ('U -> FlatListBuffer<'T>) -> FlatListBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a span.</summary>
    /// <remarks>The items of the span are copied into an array first.</remarks>
    member inline For : source : ReadOnlySpan<'U> * [<InlineIfLambda>] body : ('U -> FlatListBuffer<'T>) -> FlatListBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a span.</summary>
    /// <remarks>The items of the span are copied into an array first.</remarks>
    member inline For : source : Span<'U> * [<InlineIfLambda>] body : ('U -> FlatListBuffer<'T>) -> FlatListBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a memory.</summary>
    member inline For : source : ReadOnlyMemory<'U> * [<InlineIfLambda>] body : ('U -> FlatListBuffer<'T>) -> FlatListBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a memory.</summary>
    member inline For : source : Memory<'U> * [<InlineIfLambda>] body : ('U -> FlatListBuffer<'T>) -> FlatListBuffer<'T>

    /// <summary>Adds the elements of the body while the guard holds.</summary>
    member inline While : [<InlineIfLambda>] guard : (unit -> bool) * body : FlatListBuffer<'T> -> FlatListBuffer<'T>

    /// <summary>Handles the exceptions of the body.</summary>
    member inline TryWith :
        body : FlatListBuffer<'T> * [<InlineIfLambda>] handler : (exn -> FlatListBuffer<'T>) -> FlatListBuffer<'T>

    /// <summary>Runs the compensation after the body.</summary>
    member inline TryFinally : body : FlatListBuffer<'T> * [<InlineIfLambda>] compensation : (unit -> unit) -> FlatListBuffer<'T>

    /// <summary>Disposes a resource after the body.</summary>
    member inline Using :
        resource : 'Resource * [<InlineIfLambda>] body : ('Resource -> FlatListBuffer<'T>) -> FlatListBuffer<'T>
            when 'Resource :> IDisposable | null

    /// <summary>Collects the elements of the expression.</summary>
    member Run : buffer : FlatListBuffer<'T> -> FlatList<'T>

#warnon 1204
