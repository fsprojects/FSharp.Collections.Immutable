namespace FSharp.Collections.Immutable

open System

[<CompilerMessage("This construct is for use by compiled F# code and should not be used directly", 1204, IsHidden = true)>]
type StackBuffer<'T> = ResizeArray<'T> -> unit

// The members of the expression are the compiled F# code that the message of the abbreviation is about
#nowarn 1204

[<Sealed>]
type StackCE () =

    member inline _.Zero () : StackBuffer<'T> = ignore

    member inline _.Yield (item : 'T) : StackBuffer<'T> = fun buffer -> buffer.Add item

    // The checks run when the expression calls the member, as in flatList { }, and name the parameter of the expression:
    // List<'T>.AddRange names a null input "collection"

    member inline _.YieldFrom (items : seq<'T>) : StackBuffer<'T> =
        // A default flat list given as a sequence is a null input, as in Stack.ofSeq
        checkNotNullOrDefaultSeq (nameof items) items
        fun buffer -> buffer.AddRange items

    member inline _.YieldFrom (items : 'T array) : StackBuffer<'T> =
        checkNotNull (nameof items) items
        fun buffer -> buffer.AddRange items

    member inline _.YieldFrom (items : Stack<'T>) : StackBuffer<'T> =
        checkNotNull (nameof items) items
        fun buffer -> buffer.AddRange items

    // A function cannot keep a span, so the elements of the span are copied before the function is made
    member inline _.YieldFrom (items : ReadOnlySpan<'T>) : StackBuffer<'T> =
        let items = items.ToArray ()
        fun buffer -> buffer.AddRange items

    member inline this.YieldFrom (items : Span<'T>) : StackBuffer<'T> =
        this.YieldFrom (Span<'T>.op_Implicit items : ReadOnlySpan<'T>)

    member inline _.YieldFrom (items : ReadOnlyMemory<'T>) : StackBuffer<'T> =
        fun buffer -> System.Collections.Generic.CollectionExtensions.AddRange (buffer, items.Span)

    member inline this.YieldFrom (items : Memory<'T>) : StackBuffer<'T> =
        this.YieldFrom (Memory<'T>.op_Implicit items : ReadOnlyMemory<'T>)

    // The body of another expression is a function of the buffer, so it adds to what the expression has already
    member inline _.YieldFrom (body : StackBuffer<'T>) : StackBuffer<'T> = body

    member inline _.Combine (first : StackBuffer<'T>, second : StackBuffer<'T>) : StackBuffer<'T> =
        fun buffer ->
            first buffer
            second buffer

    member inline _.Delay ([<InlineIfLambda>] delayed : unit -> StackBuffer<'T>) : StackBuffer<'T> =
        fun buffer -> delayed () buffer

    member inline _.For (source : seq<'U>, [<InlineIfLambda>] body : 'U -> StackBuffer<'T>) : StackBuffer<'T> =
        // A default flat list is a sequence that fails when it is enumerated; the expression rejects it as yield! does
        checkNotNullOrDefaultSeq (nameof source) source

        fun buffer ->
            for item in source do
                body item buffer

    // A function cannot keep a span, so the loop reads a copy of its items
    member inline _.For (source : ReadOnlySpan<'U>, [<InlineIfLambda>] body : 'U -> StackBuffer<'T>) : StackBuffer<'T> =
        let items = source.ToArray ()

        fun buffer ->
            for item in items do
                body item buffer

    member inline this.For (source : Span<'U>, [<InlineIfLambda>] body : 'U -> StackBuffer<'T>) : StackBuffer<'T> =
        this.For ((Span<'U>.op_Implicit source : ReadOnlySpan<'U>), body)

    member inline _.For (source : ReadOnlyMemory<'U>, [<InlineIfLambda>] body : 'U -> StackBuffer<'T>) : StackBuffer<'T> =
        fun buffer ->
            let span = source.Span

            for index = 0 to span.Length - 1 do
                body span[index] buffer

    member inline this.For (source : Memory<'U>, [<InlineIfLambda>] body : 'U -> StackBuffer<'T>) : StackBuffer<'T> =
        this.For ((Memory<'U>.op_Implicit source : ReadOnlyMemory<'U>), body)

    member inline _.While ([<InlineIfLambda>] guard : unit -> bool, body : StackBuffer<'T>) : StackBuffer<'T> =
        fun buffer ->
            while guard () do
                body buffer

    member inline _.TryWith (body : StackBuffer<'T>, [<InlineIfLambda>] handler : exn -> StackBuffer<'T>) : StackBuffer<'T> =
        fun buffer ->
            try
                body buffer
            with ex ->
                handler ex buffer

    member inline _.TryFinally (body : StackBuffer<'T>, [<InlineIfLambda>] compensation : unit -> unit) : StackBuffer<'T> =
        fun buffer ->
            try
                body buffer
            finally
                compensation ()

    member inline _.Using (resource : 'Resource, [<InlineIfLambda>] body : 'Resource -> StackBuffer<'T>) : StackBuffer<'T> =
        fun buffer ->
            use resource = resource
            body resource buffer

    member _.Run (body : StackBuffer<'T>) : Stack<'T> =
        let buffer = ResizeArray<'T>()
        body buffer
        StackConstruction.ofArrayUnchecked (buffer.ToArray ())

#warnon 1204
