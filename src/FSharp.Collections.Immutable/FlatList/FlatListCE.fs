namespace FSharp.Collections.Immutable

open System
open System.Collections.Immutable

[<CompilerMessage("This construct is for use by compiled F# code and should not be used directly", 1204, IsHidden = true)>]
type FlatListBuffer<'T> = FlatList<'T>.Builder -> unit

// The members of the expression are the compiled F# code that the message of the abbreviation is about
#nowarn 1204

[<Sealed>]
type FlatListCE () =

    member inline _.Zero () : FlatListBuffer<'T> = ignore

    member inline _.Yield (item : 'T) : FlatListBuffer<'T> = fun builder -> builder.Add item

    member inline _.YieldFrom (items : seq<'T>) : FlatListBuffer<'T> =
        // A default flat list given as a sequence is still a default flat list, as in FlatList.ofSeq
        checkNotNullOrDefaultSeq (nameof items) items
        fun builder -> builder.AddRange items

    member inline _.YieldFrom (items : 'T array) : FlatListBuffer<'T> = fun builder -> builder.AddRange items

    member inline _.YieldFrom (items : FlatList<'T>) : FlatListBuffer<'T> =
        // The builder would dereference the missing array of a default flat list; the expression rejects it as the
        // functions of FlatList do. The check is in the returned function, as in For: a statement before that function
        // costs one more closure for each use, which a loop around yield! pays for each round
        fun builder ->
            checkNotDefault (nameof items) items
            builder.AddRange items

    // A function cannot keep a span, so the elements of the span are copied before the function is made
    member inline _.YieldFrom (items : ReadOnlySpan<'T>) : FlatListBuffer<'T> =
        let items = items.ToArray ()
        fun builder -> builder.AddRange items

    member inline this.YieldFrom (items : Span<'T>) : FlatListBuffer<'T> =
        this.YieldFrom (Span<'T>.op_Implicit items : ReadOnlySpan<'T>)

    member inline _.YieldFrom (items : ReadOnlyMemory<'T>) : FlatListBuffer<'T> = fun builder -> builder.AddRange items.Span

    member inline this.YieldFrom (items : Memory<'T>) : FlatListBuffer<'T> =
        this.YieldFrom (Memory<'T>.op_Implicit items : ReadOnlyMemory<'T>)

    // The body of another expression is a function of the builder, so it adds to what the expression has already
    member inline _.YieldFrom (buffer : FlatListBuffer<'T>) : FlatListBuffer<'T> = buffer

    member inline _.Combine (first : FlatListBuffer<'T>, second : FlatListBuffer<'T>) : FlatListBuffer<'T> =
        fun builder ->
            first builder
            second builder

    member inline _.Delay ([<InlineIfLambda>] delayed : unit -> FlatListBuffer<'T>) : FlatListBuffer<'T> =
        fun builder -> delayed () builder

    member inline _.For (source : seq<'U>, [<InlineIfLambda>] body : 'U -> FlatListBuffer<'T>) : FlatListBuffer<'T> =
        // A default flat list is a sequence that fails when it is enumerated; the expression rejects it as yield! does
        checkNotNullOrDefaultSeq (nameof source) source

        fun builder ->
            for item in source do
                body item builder

    member inline _.For (source : 'U array, [<InlineIfLambda>] body : 'U -> FlatListBuffer<'T>) : FlatListBuffer<'T> =
        // The check is in the function that the member returns: a statement before that function costs one more closure
        // for each loop, so that a loop inside a loop allocates for each inner loop
        fun builder ->
            checkNotNull (nameof source) source

            for item in source do
                body item builder

    member inline _.For (source : FlatList<'U>, [<InlineIfLambda>] body : 'U -> FlatListBuffer<'T>) : FlatListBuffer<'T> =
        // The overload for sequences would box the flat list and read it through an enumerator object. The check is in the
        // returned function for the reason given at the overload for arrays
        fun builder ->
            for item in unwrapArray (nameof source) source do
                body item builder

    // A function cannot keep a span, so the loop reads a copy of its items
    member inline _.For (source : ReadOnlySpan<'U>, [<InlineIfLambda>] body : 'U -> FlatListBuffer<'T>) : FlatListBuffer<'T> =
        let items = source.ToArray ()

        fun builder ->
            for item in items do
                body item builder

    member inline this.For (source : Span<'U>, [<InlineIfLambda>] body : 'U -> FlatListBuffer<'T>) : FlatListBuffer<'T> =
        this.For ((Span<'U>.op_Implicit source : ReadOnlySpan<'U>), body)

    member inline _.For (source : ReadOnlyMemory<'U>, [<InlineIfLambda>] body : 'U -> FlatListBuffer<'T>) : FlatListBuffer<'T> =
        fun builder ->
            let span = source.Span

            for index = 0 to span.Length - 1 do
                body span[index] builder

    member inline this.For (source : Memory<'U>, [<InlineIfLambda>] body : 'U -> FlatListBuffer<'T>) : FlatListBuffer<'T> =
        this.For ((Memory<'U>.op_Implicit source : ReadOnlyMemory<'U>), body)

    member inline _.While ([<InlineIfLambda>] guard : unit -> bool, body : FlatListBuffer<'T>) : FlatListBuffer<'T> =
        fun builder ->
            while guard () do
                body builder

    member inline _.TryWith
        (body : FlatListBuffer<'T>, [<InlineIfLambda>] handler : exn -> FlatListBuffer<'T>)
        : FlatListBuffer<'T>
        =
        fun builder ->
            try
                body builder
            with ex ->
                handler ex builder

    member inline _.TryFinally (body : FlatListBuffer<'T>, [<InlineIfLambda>] compensation : unit -> unit) : FlatListBuffer<'T> =
        fun builder ->
            try
                body builder
            finally
                compensation ()

    member inline _.Using (resource : 'Resource, [<InlineIfLambda>] body : 'Resource -> FlatListBuffer<'T>) : FlatListBuffer<'T> =
        fun builder ->
            use resource = resource
            body resource builder

    member _.Run (buffer : FlatListBuffer<'T>) : FlatList<'T> =
        let builder = ImmutableArray.CreateBuilder<'T>()
        buffer builder
        builder.DrainToImmutable ()

#warnon 1204
