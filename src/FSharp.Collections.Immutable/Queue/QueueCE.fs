namespace FSharp.Collections.Immutable

open System

[<CompilerMessage("This construct is for use by compiled F# code and should not be used directly", 1204, IsHidden = true)>]
type QueueBuffer<'T> = ResizeArray<'T> -> unit

// The members of the expression are the compiled F# code that the message of the abbreviation is about
#nowarn 1204

[<Sealed>]
type QueueCE () =

    member inline _.Zero () : QueueBuffer<'T> = ignore

    member inline _.Yield (item : 'T) : QueueBuffer<'T> = fun buffer -> buffer.Add item

    // The checks run before the buffer is touched and name the parameter of yield!: the buffer would name its own parameter, or
    // not check the argument at all (AddRange of a null array converts it to an empty span and adds nothing)
    member inline _.YieldFrom (items : seq<'T>) : QueueBuffer<'T> =
        // A default flat list given as a sequence is a null input, as in Queue.ofSeq
        checkNotNullOrDefaultSeq (nameof items) items
        fun buffer -> buffer.AddRange items

    member inline _.YieldFrom (items : 'T array) : QueueBuffer<'T> =
        checkNotNull (nameof items) items
        fun buffer -> buffer.AddRange items

    member inline _.YieldFrom (items : Queue<'T>) : QueueBuffer<'T> =
        checkNotNull (nameof items) items

        fun buffer ->
            for item in items do
                buffer.Add item

    // A function cannot keep a span, so the elements of the span are copied before the function is made
    member inline _.YieldFrom (items : ReadOnlySpan<'T>) : QueueBuffer<'T> =
        let items = items.ToArray ()
        fun buffer -> buffer.AddRange items

    member inline this.YieldFrom (items : Span<'T>) : QueueBuffer<'T> =
        this.YieldFrom (Span<'T>.op_Implicit items : ReadOnlySpan<'T>)

    member inline _.YieldFrom (items : ReadOnlyMemory<'T>) : QueueBuffer<'T> =
        fun buffer -> System.Collections.Generic.CollectionExtensions.AddRange (buffer, items.Span)

    member inline this.YieldFrom (items : Memory<'T>) : QueueBuffer<'T> =
        this.YieldFrom (Memory<'T>.op_Implicit items : ReadOnlyMemory<'T>)

    // The body of another expression is a function of the buffer, so it adds to what the expression has already
    member inline _.YieldFrom (buffer : QueueBuffer<'T>) : QueueBuffer<'T> = buffer

    member inline _.Combine (first : QueueBuffer<'T>, second : QueueBuffer<'T>) : QueueBuffer<'T> =
        fun buffer ->
            first buffer
            second buffer

    member inline _.Delay ([<InlineIfLambda>] delayed : unit -> QueueBuffer<'T>) : QueueBuffer<'T> =
        fun buffer -> delayed () buffer

    member inline _.For (source : seq<'U>, [<InlineIfLambda>] body : 'U -> QueueBuffer<'T>) : QueueBuffer<'T> =
        // A default flat list is a sequence that fails when it is enumerated; the expression rejects it as yield! does
        checkNotNullOrDefaultSeq (nameof source) source

        fun buffer ->
            for item in source do
                body item buffer

    // A function cannot keep a span, so the loop reads a copy of its items
    member inline _.For (source : ReadOnlySpan<'U>, [<InlineIfLambda>] body : 'U -> QueueBuffer<'T>) : QueueBuffer<'T> =
        let items = source.ToArray ()

        fun buffer ->
            for item in items do
                body item buffer

    member inline this.For (source : Span<'U>, [<InlineIfLambda>] body : 'U -> QueueBuffer<'T>) : QueueBuffer<'T> =
        this.For ((Span<'U>.op_Implicit source : ReadOnlySpan<'U>), body)

    member inline _.For (source : ReadOnlyMemory<'U>, [<InlineIfLambda>] body : 'U -> QueueBuffer<'T>) : QueueBuffer<'T> =
        fun buffer ->
            let span = source.Span

            for index = 0 to span.Length - 1 do
                body span[index] buffer

    member inline this.For (source : Memory<'U>, [<InlineIfLambda>] body : 'U -> QueueBuffer<'T>) : QueueBuffer<'T> =
        this.For ((Memory<'U>.op_Implicit source : ReadOnlyMemory<'U>), body)

    member inline _.While ([<InlineIfLambda>] guard : unit -> bool, body : QueueBuffer<'T>) : QueueBuffer<'T> =
        fun buffer ->
            while guard () do
                body buffer

    member inline _.TryWith (body : QueueBuffer<'T>, [<InlineIfLambda>] handler : exn -> QueueBuffer<'T>) : QueueBuffer<'T> =
        fun buffer ->
            try
                body buffer
            with ex ->
                handler ex buffer

    member inline _.TryFinally (body : QueueBuffer<'T>, [<InlineIfLambda>] compensation : unit -> unit) : QueueBuffer<'T> =
        fun buffer ->
            try
                body buffer
            finally
                compensation ()

    member inline _.Using (resource : 'Resource, [<InlineIfLambda>] body : 'Resource -> QueueBuffer<'T>) : QueueBuffer<'T> =
        fun buffer ->
            use resource = resource
            body resource buffer

    member _.Run (buffer : QueueBuffer<'T>) : Queue<'T> =
        let items = ResizeArray<'T>()
        buffer items
        // Nobody else sees the buffer, so the queue takes its elements without a copy of the buffer
        Queues.ofBuffer items

#warnon 1204
