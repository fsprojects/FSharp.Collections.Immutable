namespace FSharp.Collections.Immutable

open System

// System.Collections.Generic is not opened: its HashSet would shadow the HashSet abbreviation of this namespace.

/// <summary>
/// The body of a <c>hashSet { }</c> expression: a function that adds the elements to a builder.
/// </summary>
/// <remarks>
/// The type is public because the inline members of the expression use it. It is hidden from completion, and its use in
/// other code is a warning, as it is for the types that FSharp.Core keeps for the same purpose.
/// </remarks>
[<CompilerMessage("This construct is for use by compiled F# code and should not be used directly", 1204, IsHidden = true)>]
type HashSetBuffer<'T> = HashSet<'T>.Builder -> unit

// The members of the expression are the compiled F# code that the message of the abbreviation is about
#nowarn 1204

/// <summary>The builder of the <c>hashSet { }</c> computation expression.</summary>
/// <remarks>
/// <para>
/// The expression collects its elements in an <see cref="T:System.Collections.Immutable.ImmutableHashSet`1.Builder"/> with
/// the equality comparer of the builder. An element equal to an earlier one is not added again.
/// <c>hashSet { }</c> compares with <see cref="P:System.Collections.Generic.EqualityComparer`1.Default"/>; an instance created
/// with a comparer builds hash sets that compare with it.
/// </para>
/// <para>
/// The compiler makes a function of what follows an element, and a function cannot keep a span. So a span in
/// <see langword="yield!"/> or <see langword="for"/> has to be created and used before the next element that the expression
/// adds, such as <c>yield! array.AsSpan (1, 2)</c>: a span that comes from outside the expression, or that is read after
/// the next element, does not compile. A memory has no such limit.
/// </para>
/// </remarks>
[<Sealed>]
type HashSetCE<'T> =

    /// <summary>
    /// Creates the builder of hash sets that compare with an equality comparer.
    /// </summary>
    /// <param name="comparer">The equality comparer of the elements of the hash set.</param>
    /// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="comparer"/> is <see langword="null"/>.</exception>
    new : comparer : System.Collections.Generic.IEqualityComparer<'T> -> HashSetCE<'T>

    /// <summary>
    /// Creates the builder of hash sets that compare with <see cref="P:System.Collections.Generic.EqualityComparer`1.Default"/>.
    /// </summary>
    new : unit -> HashSetCE<'T>

    /// <summary>An expression without elements.</summary>
    member inline Zero : unit -> HashSetBuffer<'T>

    /// <summary>Adds an element.</summary>
    member inline Yield : item : 'T -> HashSetBuffer<'T>

    /// <summary>Adds the elements of a sequence.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the sequence is <see langword="null"/> or a default flat list.</exception>
    member inline YieldFrom : items : seq<'T> -> HashSetBuffer<'T>

    /// <summary>Adds the elements of an array.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the array is <see langword="null"/>.</exception>
    member inline YieldFrom : items : 'T array -> HashSetBuffer<'T>

    /// <summary>Adds the elements of a hash set.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the hash set is <see langword="null"/>.</exception>
    member inline YieldFrom : items : HashSet<'T> -> HashSetBuffer<'T>

    /// <summary>Adds the elements of a span.</summary>
    member inline YieldFrom : items : ReadOnlySpan<'T> -> HashSetBuffer<'T>

    /// <summary>Adds the elements of a span.</summary>
    member inline YieldFrom : items : Span<'T> -> HashSetBuffer<'T>

    /// <summary>Adds the elements of a memory.</summary>
    member inline YieldFrom : items : ReadOnlyMemory<'T> -> HashSetBuffer<'T>

    /// <summary>Adds the elements of a memory.</summary>
    member inline YieldFrom : items : Memory<'T> -> HashSetBuffer<'T>

    /// <summary>Adds the elements of another expression body.</summary>
    member inline YieldFrom : buffer : HashSetBuffer<'T> -> HashSetBuffer<'T>

    /// <summary>Adds the elements of two parts of the expression, in order.</summary>
    member inline Combine : first : HashSetBuffer<'T> * second : HashSetBuffer<'T> -> HashSetBuffer<'T>

    /// <summary>
    /// Runs the body of the expression each time the elements are collected.
    /// </summary>
    member inline Delay : [<InlineIfLambda>] delayed : (unit -> HashSetBuffer<'T>) -> HashSetBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a sequence.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the sequence is <see langword="null"/> or a default flat list.</exception>
    member inline For : source : seq<'U> * [<InlineIfLambda>] body : ('U -> HashSetBuffer<'T>) -> HashSetBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a span.</summary>
    /// <remarks>The items of the span are copied into an array first.</remarks>
    member inline For : source : ReadOnlySpan<'U> * [<InlineIfLambda>] body : ('U -> HashSetBuffer<'T>) -> HashSetBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a span.</summary>
    /// <remarks>The items of the span are copied into an array first.</remarks>
    member inline For : source : Span<'U> * [<InlineIfLambda>] body : ('U -> HashSetBuffer<'T>) -> HashSetBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a memory.</summary>
    member inline For : source : ReadOnlyMemory<'U> * [<InlineIfLambda>] body : ('U -> HashSetBuffer<'T>) -> HashSetBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a memory.</summary>
    member inline For : source : Memory<'U> * [<InlineIfLambda>] body : ('U -> HashSetBuffer<'T>) -> HashSetBuffer<'T>

    /// <summary>Adds the elements of the body while the guard holds.</summary>
    member inline While : [<InlineIfLambda>] guard : (unit -> bool) * body : HashSetBuffer<'T> -> HashSetBuffer<'T>

    /// <summary>Handles the exceptions of the body.</summary>
    member inline TryWith :
        body : HashSetBuffer<'T> * [<InlineIfLambda>] handler : (exn -> HashSetBuffer<'T>) -> HashSetBuffer<'T>

    /// <summary>Runs the compensation after the body.</summary>
    member inline TryFinally : body : HashSetBuffer<'T> * [<InlineIfLambda>] compensation : (unit -> unit) -> HashSetBuffer<'T>

    /// <summary>Disposes a resource after the body.</summary>
    member inline Using :
        resource : 'Resource * [<InlineIfLambda>] body : ('Resource -> HashSetBuffer<'T>) -> HashSetBuffer<'T>
            when 'Resource :> IDisposable | null

    /// <summary>Collects the elements of the expression.</summary>
    member Run : buffer : HashSetBuffer<'T> -> HashSet<'T>

#warnon 1204
