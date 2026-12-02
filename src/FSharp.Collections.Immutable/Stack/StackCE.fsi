namespace FSharp.Collections.Immutable

open System

/// <summary>
/// The body of a <c>stack { }</c> expression: a function that adds the elements to a buffer, in their order.
/// </summary>
/// <remarks>
/// The type is public because the inline members of the expression use it. It is hidden from completion, and its use in
/// other code is a warning, as it is for the types that FSharp.Core keeps for the same purpose.
/// </remarks>
[<CompilerMessage("This construct is for use by compiled F# code and should not be used directly", 1204, IsHidden = true)>]
type StackBuffer<'T> = ResizeArray<'T> -> unit

// The members of the expression are the compiled F# code that the message of the abbreviation is about
#nowarn 1204

/// <summary>The builder of the <c>stack { }</c> computation expression.</summary>
/// <remarks>
/// <para>
/// The expression collects its elements in a <see cref="T:System.Collections.Generic.List`1"/> and pushes them onto an empty
/// stack from the last one to the first one, so that the first element of the expression ends on top and the stack
/// enumerates the elements in the order of the expression.
/// </para>
/// <para>
/// The compiler makes a function of what follows an element, and a function cannot keep a span. So a span in
/// <see langword="yield!"/> or <see langword="for"/> has to be created and used before the next element that the expression
/// adds, such as <c>yield! array.AsSpan (1, 2)</c>: a span that comes from outside the expression, or that is read after
/// the next element, does not compile. A memory has no such limit.
/// </para>
/// </remarks>
[<Sealed>]
type StackCE =

    /// <summary>Creates the builder of the expression.</summary>
    new : unit -> StackCE

    /// <summary>An expression without elements.</summary>
    member inline Zero : unit -> StackBuffer<'T>

    /// <summary>Adds an element.</summary>
    member inline Yield : item : 'T -> StackBuffer<'T>

    /// <summary>Adds the elements of a sequence.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the sequence is <see langword="null"/> or a default flat list.</exception>
    member inline YieldFrom : items : seq<'T> -> StackBuffer<'T>

    /// <summary>Adds the elements of an array.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the array is <see langword="null"/>.</exception>
    member inline YieldFrom : items : 'T array -> StackBuffer<'T>

    /// <summary>Adds the elements of a stack, from the top to the bottom.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the stack is <see langword="null"/>.</exception>
    member inline YieldFrom : items : Stack<'T> -> StackBuffer<'T>

    /// <summary>Adds the elements of a span.</summary>
    member inline YieldFrom : items : ReadOnlySpan<'T> -> StackBuffer<'T>

    /// <summary>Adds the elements of a span.</summary>
    member inline YieldFrom : items : Span<'T> -> StackBuffer<'T>

    /// <summary>Adds the elements of a memory.</summary>
    member inline YieldFrom : items : ReadOnlyMemory<'T> -> StackBuffer<'T>

    /// <summary>Adds the elements of a memory.</summary>
    member inline YieldFrom : items : Memory<'T> -> StackBuffer<'T>

    /// <summary>Adds the elements of another expression body.</summary>
    member inline YieldFrom : body : StackBuffer<'T> -> StackBuffer<'T>

    /// <summary>Adds the elements of two parts of the expression, in order.</summary>
    member inline Combine : first : StackBuffer<'T> * second : StackBuffer<'T> -> StackBuffer<'T>

    /// <summary>
    /// Runs the body of the expression each time the elements are collected.
    /// </summary>
    member inline Delay : [<InlineIfLambda>] delayed : (unit -> StackBuffer<'T>) -> StackBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a sequence.</summary>
    /// <exception cref="T:System.ArgumentNullException">Thrown when the sequence is <see langword="null"/> or a default flat list.</exception>
    member inline For : source : seq<'U> * [<InlineIfLambda>] body : ('U -> StackBuffer<'T>) -> StackBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a span.</summary>
    /// <remarks>The items of the span are copied into an array first.</remarks>
    member inline For : source : ReadOnlySpan<'U> * [<InlineIfLambda>] body : ('U -> StackBuffer<'T>) -> StackBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a span.</summary>
    /// <remarks>The items of the span are copied into an array first.</remarks>
    member inline For : source : Span<'U> * [<InlineIfLambda>] body : ('U -> StackBuffer<'T>) -> StackBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a memory.</summary>
    member inline For : source : ReadOnlyMemory<'U> * [<InlineIfLambda>] body : ('U -> StackBuffer<'T>) -> StackBuffer<'T>

    /// <summary>Adds the elements of the body for each item of a memory.</summary>
    member inline For : source : Memory<'U> * [<InlineIfLambda>] body : ('U -> StackBuffer<'T>) -> StackBuffer<'T>

    /// <summary>Adds the elements of the body while the guard holds.</summary>
    member inline While : [<InlineIfLambda>] guard : (unit -> bool) * body : StackBuffer<'T> -> StackBuffer<'T>

    /// <summary>Handles the exceptions of the body.</summary>
    member inline TryWith : body : StackBuffer<'T> * [<InlineIfLambda>] handler : (exn -> StackBuffer<'T>) -> StackBuffer<'T>

    /// <summary>Runs the compensation after the body.</summary>
    member inline TryFinally : body : StackBuffer<'T> * [<InlineIfLambda>] compensation : (unit -> unit) -> StackBuffer<'T>

    /// <summary>Disposes a resource after the body.</summary>
    member inline Using :
        resource : 'Resource * [<InlineIfLambda>] body : ('Resource -> StackBuffer<'T>) -> StackBuffer<'T>
            when 'Resource :> IDisposable | null

    /// <summary>
    /// Collects the elements of the expression into a stack whose top is the first element.
    /// </summary>
    member Run : body : StackBuffer<'T> -> Stack<'T>

#warnon 1204
