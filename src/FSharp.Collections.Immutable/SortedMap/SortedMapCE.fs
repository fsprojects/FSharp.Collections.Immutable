namespace FSharp.Collections.Immutable

open System
open System.Collections.Generic
open System.Collections.Immutable

[<CompilerMessage("This construct is for use by compiled F# code and should not be used directly", 1204, IsHidden = true)>]
type SortedMapBuffer<'Key, 'Value when 'Key : not null> = SortedMap<'Key, 'Value>.Builder -> unit

// The members of the expression are the compiled F# code that the message of the abbreviation is about
#nowarn 1204

[<Sealed>]
type SortedMapCE<'Key when 'Key : not null and 'Key : comparison> (keyComparer : IComparer<'Key>) =

    do checkNotNull (nameof keyComparer) keyComparer

    new () = SortedMapCE<'Key>(DefaultComparer<'Key>.Instance)

    member inline _.Zero () : SortedMapBuffer<'Key, 'Value> = ignore

    // Every binding goes through the indexer of the builder, which keeps the earlier binding of a key for a value that the
    // value comparer finds equal
    member inline _.Yield (pair : struct ('Key * 'Value)) : SortedMapBuffer<'Key, 'Value> =
        fun builder ->
            let struct (key, value) = pair
            builder[key] <- value

    member inline _.Yield (pair : KeyValuePair<'Key, 'Value>) : SortedMapBuffer<'Key, 'Value> =
        fun builder -> builder[pair.Key] <- pair.Value

    member inline _.YieldFrom (pairs : seq<struct ('Key * 'Value)>) : SortedMapBuffer<'Key, 'Value> =
        // A default flat list given as a sequence fails when it is enumerated; the expression rejects it, as the functions
        // of the module do, when yield! runs and not when the buffer does
        checkNotNullOrDefaultSeq (nameof pairs) pairs

        fun builder ->
            for struct (key, value) in pairs do
                builder[key] <- value

    member inline _.YieldFrom (pairs : struct ('Key * 'Value) array) : SortedMapBuffer<'Key, 'Value> =
        // A null array would fail with NullReferenceException when the buffer runs; the expression rejects it by the name of
        // the parameter, when yield! runs
        checkNotNull (nameof pairs) pairs

        fun builder ->
            for struct (key, value) in pairs do
                builder[key] <- value

    member inline _.YieldFrom (pairs : seq<KeyValuePair<'Key, 'Value>>) : SortedMapBuffer<'Key, 'Value> =
        checkNotNullOrDefaultSeq (nameof pairs) pairs

        fun builder ->
            for pair in pairs do
                builder[pair.Key] <- pair.Value

    member inline _.YieldFrom (table : SortedMap<'Key, 'Value>) : SortedMapBuffer<'Key, 'Value> =
        checkNotNull (nameof table) table

        fun builder ->
            for pair in table do
                builder[pair.Key] <- pair.Value

    // A function cannot keep a span, so the bindings of the span are copied before the function is made
    member inline _.YieldFrom (pairs : ReadOnlySpan<struct ('Key * 'Value)>) : SortedMapBuffer<'Key, 'Value> =
        let items = pairs.ToArray ()

        fun builder ->
            for index = 0 to items.Length - 1 do
                let struct (key, value) = items[index]
                builder[key] <- value

    member inline this.YieldFrom (pairs : Span<struct ('Key * 'Value)>) : SortedMapBuffer<'Key, 'Value> =
        this.YieldFrom (Span<struct ('Key * 'Value)>.op_Implicit pairs : ReadOnlySpan<struct ('Key * 'Value)>)

    member inline _.YieldFrom (pairs : ReadOnlyMemory<struct ('Key * 'Value)>) : SortedMapBuffer<'Key, 'Value> =
        fun builder ->
            let span = pairs.Span

            for index = 0 to span.Length - 1 do
                let struct (key, value) = span[index]
                builder[key] <- value

    member inline this.YieldFrom (pairs : Memory<struct ('Key * 'Value)>) : SortedMapBuffer<'Key, 'Value> =
        this.YieldFrom (Memory<struct ('Key * 'Value)>.op_Implicit pairs : ReadOnlyMemory<struct ('Key * 'Value)>)

    // A function cannot keep a span, so the bindings of the span are copied before the function is made
    member inline _.YieldFrom (pairs : ReadOnlySpan<KeyValuePair<'Key, 'Value>>) : SortedMapBuffer<'Key, 'Value> =
        let items = pairs.ToArray ()

        fun builder ->
            for index = 0 to items.Length - 1 do
                let pair = items[index]
                builder[pair.Key] <- pair.Value

    member inline this.YieldFrom (pairs : Span<KeyValuePair<'Key, 'Value>>) : SortedMapBuffer<'Key, 'Value> =
        this.YieldFrom (Span<KeyValuePair<'Key, 'Value>>.op_Implicit pairs : ReadOnlySpan<KeyValuePair<'Key, 'Value>>)

    member inline _.YieldFrom (pairs : ReadOnlyMemory<KeyValuePair<'Key, 'Value>>) : SortedMapBuffer<'Key, 'Value> =
        fun builder ->
            let span = pairs.Span

            for index = 0 to span.Length - 1 do
                let pair = span[index]
                builder[pair.Key] <- pair.Value

    member inline this.YieldFrom (pairs : Memory<KeyValuePair<'Key, 'Value>>) : SortedMapBuffer<'Key, 'Value> =
        this.YieldFrom (Memory<KeyValuePair<'Key, 'Value>>.op_Implicit pairs : ReadOnlyMemory<KeyValuePair<'Key, 'Value>>)

    // The body of another expression is a function of the builder, so it adds to what the expression has already
    member inline _.YieldFrom (buffer : SortedMapBuffer<'Key, 'Value>) : SortedMapBuffer<'Key, 'Value> = buffer

    member inline _.Combine
        (first : SortedMapBuffer<'Key, 'Value>, second : SortedMapBuffer<'Key, 'Value>)
        : SortedMapBuffer<'Key, 'Value>
        =
        fun builder ->
            first builder
            second builder

    member inline _.Delay ([<InlineIfLambda>] delayed : unit -> SortedMapBuffer<'Key, 'Value>) : SortedMapBuffer<'Key, 'Value> =
        fun builder -> delayed () builder

    member inline _.For
        (source : seq<'T>, [<InlineIfLambda>] body : 'T -> SortedMapBuffer<'Key, 'Value>)
        : SortedMapBuffer<'Key, 'Value>
        =
        // A default flat list is a sequence that fails when it is enumerated; the expression rejects it as yield! does
        checkNotNullOrDefaultSeq (nameof source) source

        fun builder ->
            for item in source do
                body item builder

    // A function cannot keep a span, so the loop reads a copy of its items
    member inline _.For
        (source : ReadOnlySpan<'T>, [<InlineIfLambda>] body : 'T -> SortedMapBuffer<'Key, 'Value>)
        : SortedMapBuffer<'Key, 'Value>
        =
        let items = source.ToArray ()

        fun builder ->
            for item in items do
                body item builder

    member inline this.For
        (source : Span<'T>, [<InlineIfLambda>] body : 'T -> SortedMapBuffer<'Key, 'Value>)
        : SortedMapBuffer<'Key, 'Value>
        =
        this.For ((Span<'T>.op_Implicit source : ReadOnlySpan<'T>), body)

    member inline _.For
        (source : ReadOnlyMemory<'T>, [<InlineIfLambda>] body : 'T -> SortedMapBuffer<'Key, 'Value>)
        : SortedMapBuffer<'Key, 'Value>
        =
        fun builder ->
            let span = source.Span

            for index = 0 to span.Length - 1 do
                body span[index] builder

    member inline this.For
        (source : Memory<'T>, [<InlineIfLambda>] body : 'T -> SortedMapBuffer<'Key, 'Value>)
        : SortedMapBuffer<'Key, 'Value>
        =
        this.For ((Memory<'T>.op_Implicit source : ReadOnlyMemory<'T>), body)

    member inline _.While
        ([<InlineIfLambda>] guard : unit -> bool, body : SortedMapBuffer<'Key, 'Value>)
        : SortedMapBuffer<'Key, 'Value>
        =
        fun builder ->
            while guard () do
                body builder

    member inline _.TryWith
        (body : SortedMapBuffer<'Key, 'Value>, [<InlineIfLambda>] handler : exn -> SortedMapBuffer<'Key, 'Value>)
        : SortedMapBuffer<'Key, 'Value>
        =
        fun builder ->
            try
                body builder
            with ex ->
                handler ex builder

    member inline _.TryFinally
        (body : SortedMapBuffer<'Key, 'Value>, [<InlineIfLambda>] compensation : unit -> unit)
        : SortedMapBuffer<'Key, 'Value>
        =
        fun builder ->
            try
                body builder
            finally
                compensation ()

    member inline _.Using
        (resource : 'Resource, [<InlineIfLambda>] body : 'Resource -> SortedMapBuffer<'Key, 'Value>)
        : SortedMapBuffer<'Key, 'Value>
        =
        fun builder ->
            use resource = resource
            body resource builder

    member _.Run (buffer : SortedMapBuffer<'Key, 'Value>) : SortedMap<'Key, 'Value> =
        let builder = ImmutableSortedDictionary.CreateBuilder<'Key, 'Value> keyComparer
        buffer builder
        builder.ToImmutable ()

#warnon 1204
