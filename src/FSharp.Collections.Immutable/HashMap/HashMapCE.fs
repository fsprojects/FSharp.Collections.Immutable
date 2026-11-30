namespace FSharp.Collections.Immutable

open System
open System.Collections.Generic
open System.Collections.Immutable

[<CompilerMessage("This construct is for use by compiled F# code and should not be used directly", 1204, IsHidden = true)>]
type HashMapBuffer<'Key, 'Value when 'Key : not null> = HashMap<'Key, 'Value>.Builder -> unit

// The members of the expression are the compiled F# code that the message of the abbreviation is about
#nowarn 1204

[<Sealed>]
type HashMapCE<'Key when 'Key : not null> (keyComparer : IEqualityComparer<'Key>) =

    do checkNotNull (nameof keyComparer) keyComparer

    new () = HashMapCE<'Key>(EqualityComparer<'Key>.Default)

    member inline _.Zero () : HashMapBuffer<'Key, 'Value> = ignore

    // Every binding goes through the indexer of the builder, which keeps the earlier binding of a key for a value that the
    // value comparer finds equal
    member inline _.Yield (pair : struct ('Key * 'Value)) : HashMapBuffer<'Key, 'Value> =
        fun builder ->
            let struct (key, value) = pair
            builder[key] <- value

    member inline _.Yield (pair : KeyValuePair<'Key, 'Value>) : HashMapBuffer<'Key, 'Value> =
        fun builder -> builder[pair.Key] <- pair.Value

    member inline _.YieldFrom (pairs : seq<struct ('Key * 'Value)>) : HashMapBuffer<'Key, 'Value> =
        // A default flat list given as a sequence fails when it is enumerated; the expression rejects it, as the functions
        // of the module do, when yield! runs and not when the buffer does
        checkNotNullOrDefaultSeq (nameof pairs) pairs

        fun builder ->
            for struct (key, value) in pairs do
                builder[key] <- value

    member inline _.YieldFrom (pairs : struct ('Key * 'Value) array) : HashMapBuffer<'Key, 'Value> =
        // A null array fails when the buffer runs; the expression rejects it when yield! runs, as it rejects a sequence
        checkNotNull (nameof pairs) pairs

        fun builder ->
            for struct (key, value) in pairs do
                builder[key] <- value

    member inline _.YieldFrom (pairs : seq<KeyValuePair<'Key, 'Value>>) : HashMapBuffer<'Key, 'Value> =
        checkNotNullOrDefaultSeq (nameof pairs) pairs

        fun builder ->
            for pair in pairs do
                builder[pair.Key] <- pair.Value

    member inline _.YieldFrom (table : HashMap<'Key, 'Value>) : HashMapBuffer<'Key, 'Value> =
        // A null hash map fails when the buffer runs; the expression rejects it when yield! runs, as it rejects a sequence
        checkNotNull (nameof table) table

        fun builder ->
            for pair in table do
                builder[pair.Key] <- pair.Value

    // A function cannot keep a span, so the bindings of the span are copied before the function is made
    member inline _.YieldFrom (pairs : ReadOnlySpan<struct ('Key * 'Value)>) : HashMapBuffer<'Key, 'Value> =
        let items = pairs.ToArray ()

        fun builder ->
            for index = 0 to items.Length - 1 do
                let struct (key, value) = items[index]
                builder[key] <- value

    member inline this.YieldFrom (pairs : Span<struct ('Key * 'Value)>) : HashMapBuffer<'Key, 'Value> =
        this.YieldFrom (Span<struct ('Key * 'Value)>.op_Implicit pairs : ReadOnlySpan<struct ('Key * 'Value)>)

    member inline _.YieldFrom (pairs : ReadOnlyMemory<struct ('Key * 'Value)>) : HashMapBuffer<'Key, 'Value> =
        fun builder ->
            let span = pairs.Span

            for index = 0 to span.Length - 1 do
                let struct (key, value) = span[index]
                builder[key] <- value

    member inline this.YieldFrom (pairs : Memory<struct ('Key * 'Value)>) : HashMapBuffer<'Key, 'Value> =
        this.YieldFrom (Memory<struct ('Key * 'Value)>.op_Implicit pairs : ReadOnlyMemory<struct ('Key * 'Value)>)

    // A function cannot keep a span, so the bindings of the span are copied before the function is made
    member inline _.YieldFrom (pairs : ReadOnlySpan<KeyValuePair<'Key, 'Value>>) : HashMapBuffer<'Key, 'Value> =
        let items = pairs.ToArray ()

        fun builder ->
            for index = 0 to items.Length - 1 do
                let pair = items[index]
                builder[pair.Key] <- pair.Value

    member inline this.YieldFrom (pairs : Span<KeyValuePair<'Key, 'Value>>) : HashMapBuffer<'Key, 'Value> =
        this.YieldFrom (Span<KeyValuePair<'Key, 'Value>>.op_Implicit pairs : ReadOnlySpan<KeyValuePair<'Key, 'Value>>)

    member inline _.YieldFrom (pairs : ReadOnlyMemory<KeyValuePair<'Key, 'Value>>) : HashMapBuffer<'Key, 'Value> =
        fun builder ->
            let span = pairs.Span

            for index = 0 to span.Length - 1 do
                let pair = span[index]
                builder[pair.Key] <- pair.Value

    member inline this.YieldFrom (pairs : Memory<KeyValuePair<'Key, 'Value>>) : HashMapBuffer<'Key, 'Value> =
        this.YieldFrom (Memory<KeyValuePair<'Key, 'Value>>.op_Implicit pairs : ReadOnlyMemory<KeyValuePair<'Key, 'Value>>)

    // The body of another expression is a function of the builder, so it adds to what the expression has already
    member inline _.YieldFrom (buffer : HashMapBuffer<'Key, 'Value>) : HashMapBuffer<'Key, 'Value> = buffer

    member inline _.Combine
        (first : HashMapBuffer<'Key, 'Value>, second : HashMapBuffer<'Key, 'Value>)
        : HashMapBuffer<'Key, 'Value>
        =
        fun builder ->
            first builder
            second builder

    member inline _.Delay ([<InlineIfLambda>] delayed : unit -> HashMapBuffer<'Key, 'Value>) : HashMapBuffer<'Key, 'Value> =
        fun builder -> delayed () builder

    member inline _.For
        (source : seq<'T>, [<InlineIfLambda>] body : 'T -> HashMapBuffer<'Key, 'Value>)
        : HashMapBuffer<'Key, 'Value>
        =
        // A default flat list is a sequence that fails when it is enumerated; the expression rejects it as yield! does
        checkNotNullOrDefaultSeq (nameof source) source

        fun builder ->
            for item in source do
                body item builder

    // A function cannot keep a span, so the loop reads a copy of its items
    member inline _.For
        (source : ReadOnlySpan<'T>, [<InlineIfLambda>] body : 'T -> HashMapBuffer<'Key, 'Value>)
        : HashMapBuffer<'Key, 'Value>
        =
        let items = source.ToArray ()

        fun builder ->
            for item in items do
                body item builder

    member inline this.For
        (source : Span<'T>, [<InlineIfLambda>] body : 'T -> HashMapBuffer<'Key, 'Value>)
        : HashMapBuffer<'Key, 'Value>
        =
        this.For ((Span<'T>.op_Implicit source : ReadOnlySpan<'T>), body)

    member inline _.For
        (source : ReadOnlyMemory<'T>, [<InlineIfLambda>] body : 'T -> HashMapBuffer<'Key, 'Value>)
        : HashMapBuffer<'Key, 'Value>
        =
        fun builder ->
            let span = source.Span

            for index = 0 to span.Length - 1 do
                body span[index] builder

    member inline this.For
        (source : Memory<'T>, [<InlineIfLambda>] body : 'T -> HashMapBuffer<'Key, 'Value>)
        : HashMapBuffer<'Key, 'Value>
        =
        this.For ((Memory<'T>.op_Implicit source : ReadOnlyMemory<'T>), body)

    member inline _.While
        ([<InlineIfLambda>] guard : unit -> bool, body : HashMapBuffer<'Key, 'Value>)
        : HashMapBuffer<'Key, 'Value>
        =
        fun builder ->
            while guard () do
                body builder

    member inline _.TryWith
        (body : HashMapBuffer<'Key, 'Value>, [<InlineIfLambda>] handler : exn -> HashMapBuffer<'Key, 'Value>)
        : HashMapBuffer<'Key, 'Value>
        =
        fun builder ->
            try
                body builder
            with ex ->
                handler ex builder

    member inline _.TryFinally
        (body : HashMapBuffer<'Key, 'Value>, [<InlineIfLambda>] compensation : unit -> unit)
        : HashMapBuffer<'Key, 'Value>
        =
        fun builder ->
            try
                body builder
            finally
                compensation ()

    member inline _.Using
        (resource : 'Resource, [<InlineIfLambda>] body : 'Resource -> HashMapBuffer<'Key, 'Value>)
        : HashMapBuffer<'Key, 'Value>
        =
        fun builder ->
            use resource = resource
            body resource builder

    member _.Run (buffer : HashMapBuffer<'Key, 'Value>) : HashMap<'Key, 'Value> =
        let builder = ImmutableDictionary.CreateBuilder<'Key, 'Value> keyComparer
        buffer builder
        builder.ToImmutable ()

#warnon 1204
