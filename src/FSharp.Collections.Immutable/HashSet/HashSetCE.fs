namespace FSharp.Collections.Immutable

open System
open System.Collections.Immutable

// System.Collections.Generic is not opened: its HashSet would shadow the HashSet abbreviation of this namespace.

[<CompilerMessage("This construct is for use by compiled F# code and should not be used directly", 1204, IsHidden = true)>]
type HashSetBuffer<'T> = HashSet<'T>.Builder -> unit

// The members of the expression are the compiled F# code that the message of the abbreviation is about
#nowarn 1204

[<Sealed>]
type HashSetCE<'T> (comparer : System.Collections.Generic.IEqualityComparer<'T>) =

    // The builder checks its comparer when it is created, as CustomComparerHashSet does, not when an expression runs
    do checkNotNull (nameof comparer) comparer

    new () = HashSetCE<'T>(System.Collections.Generic.EqualityComparer<'T>.Default)

    member inline _.Zero () : HashSetBuffer<'T> = ignore

    member inline _.Yield (item : 'T) : HashSetBuffer<'T> = fun builder -> builder.Add item |> ignore

    // Each input is checked before the buffer is returned, so that the exception names the parameter of the expression and
    // not the parameter of UnionWith (other); a default flat list given as a sequence is rejected as FlatListCE rejects it
    member inline _.YieldFrom (items : seq<'T>) : HashSetBuffer<'T> =
        checkNotNullOrDefaultSeq (nameof items) items
        fun builder -> builder.UnionWith items

    member inline _.YieldFrom (items : 'T array) : HashSetBuffer<'T> =
        checkNotNull (nameof items) items
        fun builder -> builder.UnionWith items

    member inline _.YieldFrom (items : HashSet<'T>) : HashSetBuffer<'T> =
        checkNotNull (nameof items) items
        fun builder -> builder.UnionWith items

    // A function cannot keep a span, so the elements of the span are copied before the function is made
    member inline this.YieldFrom (items : ReadOnlySpan<'T>) : HashSetBuffer<'T> = this.YieldFrom (items.ToArray ())

    member inline this.YieldFrom (items : Span<'T>) : HashSetBuffer<'T> =
        this.YieldFrom (Span<'T>.op_Implicit items : ReadOnlySpan<'T>)

    member inline _.YieldFrom (items : ReadOnlyMemory<'T>) : HashSetBuffer<'T> =
        fun builder ->
            let span = items.Span

            for index = 0 to span.Length - 1 do
                builder.Add span[index] |> ignore

    member inline this.YieldFrom (items : Memory<'T>) : HashSetBuffer<'T> =
        this.YieldFrom (Memory<'T>.op_Implicit items : ReadOnlyMemory<'T>)

    // The body of another expression is a function of the builder, so it adds to what the expression has already
    member inline _.YieldFrom (buffer : HashSetBuffer<'T>) : HashSetBuffer<'T> = buffer

    member inline _.Combine (first : HashSetBuffer<'T>, second : HashSetBuffer<'T>) : HashSetBuffer<'T> =
        fun builder ->
            first builder
            second builder

    member inline _.Delay ([<InlineIfLambda>] delayed : unit -> HashSetBuffer<'T>) : HashSetBuffer<'T> =
        fun builder -> delayed () builder

    member inline _.For (source : seq<'U>, [<InlineIfLambda>] body : 'U -> HashSetBuffer<'T>) : HashSetBuffer<'T> =
        // A null source would throw NullReferenceException and a default flat list InvalidOperationException when the loop
        // enumerates; the expression rejects both as yield! does
        checkNotNullOrDefaultSeq (nameof source) source

        fun builder ->
            for item in source do
                body item builder

    // A function cannot keep a span, so the loop reads a copy of its items
    member inline _.For (source : ReadOnlySpan<'U>, [<InlineIfLambda>] body : 'U -> HashSetBuffer<'T>) : HashSetBuffer<'T> =
        let items = source.ToArray ()

        fun builder ->
            for item in items do
                body item builder

    member inline this.For (source : Span<'U>, [<InlineIfLambda>] body : 'U -> HashSetBuffer<'T>) : HashSetBuffer<'T> =
        this.For ((Span<'U>.op_Implicit source : ReadOnlySpan<'U>), body)

    member inline _.For (source : ReadOnlyMemory<'U>, [<InlineIfLambda>] body : 'U -> HashSetBuffer<'T>) : HashSetBuffer<'T> =
        fun builder ->
            let span = source.Span

            for index = 0 to span.Length - 1 do
                body span[index] builder

    member inline this.For (source : Memory<'U>, [<InlineIfLambda>] body : 'U -> HashSetBuffer<'T>) : HashSetBuffer<'T> =
        this.For ((Memory<'U>.op_Implicit source : ReadOnlyMemory<'U>), body)

    member inline _.While ([<InlineIfLambda>] guard : unit -> bool, body : HashSetBuffer<'T>) : HashSetBuffer<'T> =
        fun builder ->
            while guard () do
                body builder

    member inline _.TryWith
        (body : HashSetBuffer<'T>, [<InlineIfLambda>] handler : exn -> HashSetBuffer<'T>)
        : HashSetBuffer<'T>
        =
        fun builder ->
            try
                body builder
            with ex ->
                handler ex builder

    member inline _.TryFinally (body : HashSetBuffer<'T>, [<InlineIfLambda>] compensation : unit -> unit) : HashSetBuffer<'T> =
        fun builder ->
            try
                body builder
            finally
                compensation ()

    member inline _.Using (resource : 'Resource, [<InlineIfLambda>] body : 'Resource -> HashSetBuffer<'T>) : HashSetBuffer<'T> =
        fun builder ->
            use resource = resource
            body resource builder

    member _.Run (buffer : HashSetBuffer<'T>) : HashSet<'T> =
        let builder = ImmutableHashSet.CreateBuilder<'T> comparer
        buffer builder
        builder.ToImmutable ()

#warnon 1204
