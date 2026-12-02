namespace FSharp.Collections.Immutable

open System
open System.Collections.Immutable

[<CompilerMessage("This construct is for use by compiled F# code and should not be used directly", 1204, IsHidden = true)>]
type IndexedListBuffer<'T> = IndexedList<'T>.Builder -> unit

// The members of the expression are the compiled F# code that the message of the abbreviation is about
#nowarn 1204

[<Sealed>]
type IndexedListCE () =

    member inline _.Zero () : IndexedListBuffer<'T> = ignore

    member inline _.Yield (item : 'T) : IndexedListBuffer<'T> = fun builder -> builder.Add item

    member inline _.YieldFrom (items : seq<'T>) : IndexedListBuffer<'T> =
        // A default flat list given as a sequence is a null input, as in IndexedList.ofSeq
        checkNotNullOrDefaultSeq (nameof items) items
        // The function of the builder module copies an F# list before the builder indexes it (see IndexedListBuilder.addRange)
        fun builder -> IndexedListBuilder.addRange items builder |> ignore

    member inline _.YieldFrom (items : 'T array) : IndexedListBuffer<'T> = fun builder -> builder.AddRange items

    member inline _.YieldFrom (items : IndexedList<'T>) : IndexedListBuffer<'T> = fun builder -> builder.AddRange items

    // A function cannot keep a span, so the elements of the span become an indexed list before the function is made; the
    // builder takes the nodes of the list as they are
    member inline _.YieldFrom (items : ReadOnlySpan<'T>) : IndexedListBuffer<'T> =
        let items = ImmutableList.Create<'T> items
        fun builder -> builder.AddRange items

    member inline this.YieldFrom (items : Span<'T>) : IndexedListBuffer<'T> =
        this.YieldFrom (Span<'T>.op_Implicit items : ReadOnlySpan<'T>)

    member inline _.YieldFrom (items : ReadOnlyMemory<'T>) : IndexedListBuffer<'T> =
        fun builder -> builder.AddRange (ImmutableList.Create<'T> items.Span)

    member inline this.YieldFrom (items : Memory<'T>) : IndexedListBuffer<'T> =
        this.YieldFrom (Memory<'T>.op_Implicit items : ReadOnlyMemory<'T>)

    // The body of another expression is a function of the builder, so it adds its elements to the builder of this one,
    // after the elements that are there already
    member inline _.YieldFrom (buffer : IndexedListBuffer<'T>) : IndexedListBuffer<'T> = buffer

    member inline _.Combine (first : IndexedListBuffer<'T>, second : IndexedListBuffer<'T>) : IndexedListBuffer<'T> =
        fun builder ->
            first builder
            second builder

    member inline _.Delay ([<InlineIfLambda>] delayed : unit -> IndexedListBuffer<'T>) : IndexedListBuffer<'T> =
        fun builder -> delayed () builder

    member inline _.For (source : seq<'U>, [<InlineIfLambda>] body : 'U -> IndexedListBuffer<'T>) : IndexedListBuffer<'T> =
        // A default flat list is a sequence that fails when it is enumerated; the expression rejects it as yield! does
        checkNotNullOrDefaultSeq (nameof source) source

        fun builder ->
            for item in source do
                body item builder

    // A function cannot keep a span, so the loop reads a copy of its items
    member inline _.For
        (source : ReadOnlySpan<'U>, [<InlineIfLambda>] body : 'U -> IndexedListBuffer<'T>)
        : IndexedListBuffer<'T>
        =
        let items = source.ToArray ()

        fun builder ->
            for item in items do
                body item builder

    member inline this.For (source : Span<'U>, [<InlineIfLambda>] body : 'U -> IndexedListBuffer<'T>) : IndexedListBuffer<'T> =
        this.For ((Span<'U>.op_Implicit source : ReadOnlySpan<'U>), body)

    member inline _.For
        (source : ReadOnlyMemory<'U>, [<InlineIfLambda>] body : 'U -> IndexedListBuffer<'T>)
        : IndexedListBuffer<'T>
        =
        fun builder ->
            let span = source.Span

            for index = 0 to span.Length - 1 do
                body span[index] builder

    member inline this.For (source : Memory<'U>, [<InlineIfLambda>] body : 'U -> IndexedListBuffer<'T>) : IndexedListBuffer<'T> =
        this.For ((Memory<'U>.op_Implicit source : ReadOnlyMemory<'U>), body)

    member inline _.While ([<InlineIfLambda>] guard : unit -> bool, body : IndexedListBuffer<'T>) : IndexedListBuffer<'T> =
        fun builder ->
            while guard () do
                body builder

    member inline _.TryWith
        (body : IndexedListBuffer<'T>, [<InlineIfLambda>] handler : exn -> IndexedListBuffer<'T>)
        : IndexedListBuffer<'T>
        =
        fun builder ->
            try
                body builder
            with ex ->
                handler ex builder

    member inline _.TryFinally
        (body : IndexedListBuffer<'T>, [<InlineIfLambda>] compensation : unit -> unit)
        : IndexedListBuffer<'T>
        =
        fun builder ->
            try
                body builder
            finally
                compensation ()

    member inline _.Using
        (resource : 'Resource, [<InlineIfLambda>] body : 'Resource -> IndexedListBuffer<'T>)
        : IndexedListBuffer<'T>
        =
        fun builder ->
            use resource = resource
            body resource builder

    member _.Run (buffer : IndexedListBuffer<'T>) : IndexedList<'T> =
        let builder = ImmutableList.CreateBuilder<'T>()
        buffer builder
        builder.ToImmutable ()

#warnon 1204
