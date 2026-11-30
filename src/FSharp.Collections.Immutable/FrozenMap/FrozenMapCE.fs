namespace FSharp.Collections.Immutable

open System
open System.Collections.Frozen
open System.Collections.Generic

[<CompilerMessage("This construct is for use by compiled F# code and should not be used directly", 1204, IsHidden = true)>]
type FrozenMapBuffer<'Key, 'Value when 'Key : not null> = Dictionary<'Key, 'Value> -> unit

// The members of the expression are the compiled F# code that the message of the abbreviation is about
#nowarn 1204

[<Sealed>]
type FrozenMapCE<'Key when 'Key : not null> (keyComparer : IEqualityComparer<'Key>) =

    do checkNotNull (nameof keyComparer) keyComparer

    new () = FrozenMapCE<'Key>(EqualityComparer<'Key>.Default)

    member inline _.Zero () : FrozenMapBuffer<'Key, 'Value> = ignore

    // Every binding goes through the indexer of the dictionary, which replaces the value of an earlier binding of a key and
    // keeps its key, as ToFrozenDictionary does
    member inline _.Yield (pair : struct ('Key * 'Value)) : FrozenMapBuffer<'Key, 'Value> =
        fun bindings ->
            let struct (key, value) = pair
            bindings[key] <- value

    member inline _.Yield (pair : KeyValuePair<'Key, 'Value>) : FrozenMapBuffer<'Key, 'Value> =
        fun bindings -> bindings[pair.Key] <- pair.Value

    member inline _.YieldFrom (pairs : seq<struct ('Key * 'Value)>) : FrozenMapBuffer<'Key, 'Value> =
        // A default flat list given as a sequence fails when it is enumerated; the expression rejects it, as the functions
        // of the module do, when yield! runs and not when the buffer does
        checkNotNullOrDefaultSeq (nameof pairs) pairs

        fun bindings ->
            for struct (key, value) in pairs do
                bindings[key] <- value

    member inline _.YieldFrom (pairs : struct ('Key * 'Value) array) : FrozenMapBuffer<'Key, 'Value> =
        // A null array fails with NullReferenceException when the buffer enumerates it; the expression rejects it when
        // yield! runs, as it does a null sequence
        checkNotNull (nameof pairs) pairs

        fun bindings ->
            for struct (key, value) in pairs do
                bindings[key] <- value

    member inline _.YieldFrom (pairs : seq<KeyValuePair<'Key, 'Value>>) : FrozenMapBuffer<'Key, 'Value> =
        checkNotNullOrDefaultSeq (nameof pairs) pairs

        fun bindings ->
            for pair in pairs do
                bindings[pair.Key] <- pair.Value

    member inline _.YieldFrom (table : FrozenMap<'Key, 'Value>) : FrozenMapBuffer<'Key, 'Value> =
        checkNotNull (nameof table) table

        fun bindings ->
            for pair in table do
                bindings[pair.Key] <- pair.Value

    // A function cannot keep a span, so the bindings of the span are copied before the function is made
    member inline _.YieldFrom (pairs : ReadOnlySpan<struct ('Key * 'Value)>) : FrozenMapBuffer<'Key, 'Value> =
        let items = pairs.ToArray ()

        fun bindings ->
            for index = 0 to items.Length - 1 do
                let struct (key, value) = items[index]
                bindings[key] <- value

    member inline this.YieldFrom (pairs : Span<struct ('Key * 'Value)>) : FrozenMapBuffer<'Key, 'Value> =
        this.YieldFrom (Span<struct ('Key * 'Value)>.op_Implicit pairs : ReadOnlySpan<struct ('Key * 'Value)>)

    member inline _.YieldFrom (pairs : ReadOnlyMemory<struct ('Key * 'Value)>) : FrozenMapBuffer<'Key, 'Value> =
        fun bindings ->
            let span = pairs.Span

            for index = 0 to span.Length - 1 do
                let struct (key, value) = span[index]
                bindings[key] <- value

    member inline this.YieldFrom (pairs : Memory<struct ('Key * 'Value)>) : FrozenMapBuffer<'Key, 'Value> =
        this.YieldFrom (Memory<struct ('Key * 'Value)>.op_Implicit pairs : ReadOnlyMemory<struct ('Key * 'Value)>)

    // A function cannot keep a span, so the bindings of the span are copied before the function is made
    member inline _.YieldFrom (pairs : ReadOnlySpan<KeyValuePair<'Key, 'Value>>) : FrozenMapBuffer<'Key, 'Value> =
        let items = pairs.ToArray ()

        fun bindings ->
            for index = 0 to items.Length - 1 do
                let pair = items[index]
                bindings[pair.Key] <- pair.Value

    member inline this.YieldFrom (pairs : Span<KeyValuePair<'Key, 'Value>>) : FrozenMapBuffer<'Key, 'Value> =
        this.YieldFrom (Span<KeyValuePair<'Key, 'Value>>.op_Implicit pairs : ReadOnlySpan<KeyValuePair<'Key, 'Value>>)

    member inline _.YieldFrom (pairs : ReadOnlyMemory<KeyValuePair<'Key, 'Value>>) : FrozenMapBuffer<'Key, 'Value> =
        fun bindings ->
            let span = pairs.Span

            for index = 0 to span.Length - 1 do
                let pair = span[index]
                bindings[pair.Key] <- pair.Value

    member inline this.YieldFrom (pairs : Memory<KeyValuePair<'Key, 'Value>>) : FrozenMapBuffer<'Key, 'Value> =
        this.YieldFrom (Memory<KeyValuePair<'Key, 'Value>>.op_Implicit pairs : ReadOnlyMemory<KeyValuePair<'Key, 'Value>>)

    // The body of another expression is a function of the bindings, so it adds to what the expression has already
    member inline _.YieldFrom (buffer : FrozenMapBuffer<'Key, 'Value>) : FrozenMapBuffer<'Key, 'Value> = buffer

    member inline _.Combine
        (first : FrozenMapBuffer<'Key, 'Value>, second : FrozenMapBuffer<'Key, 'Value>)
        : FrozenMapBuffer<'Key, 'Value>
        =
        fun bindings ->
            first bindings
            second bindings

    member inline _.Delay ([<InlineIfLambda>] delayed : unit -> FrozenMapBuffer<'Key, 'Value>) : FrozenMapBuffer<'Key, 'Value> =
        fun bindings -> delayed () bindings

    member inline _.For
        (source : seq<'T>, [<InlineIfLambda>] body : 'T -> FrozenMapBuffer<'Key, 'Value>)
        : FrozenMapBuffer<'Key, 'Value>
        =
        // A default flat list is a sequence that fails when it is enumerated; the expression rejects it as yield! does
        checkNotNullOrDefaultSeq (nameof source) source

        fun bindings ->
            for item in source do
                body item bindings

    // A function cannot keep a span, so the loop reads a copy of its items
    member inline _.For
        (source : ReadOnlySpan<'T>, [<InlineIfLambda>] body : 'T -> FrozenMapBuffer<'Key, 'Value>)
        : FrozenMapBuffer<'Key, 'Value>
        =
        let items = source.ToArray ()

        fun bindings ->
            for item in items do
                body item bindings

    member inline this.For
        (source : Span<'T>, [<InlineIfLambda>] body : 'T -> FrozenMapBuffer<'Key, 'Value>)
        : FrozenMapBuffer<'Key, 'Value>
        =
        this.For ((Span<'T>.op_Implicit source : ReadOnlySpan<'T>), body)

    member inline _.For
        (source : ReadOnlyMemory<'T>, [<InlineIfLambda>] body : 'T -> FrozenMapBuffer<'Key, 'Value>)
        : FrozenMapBuffer<'Key, 'Value>
        =
        fun bindings ->
            let span = source.Span

            for index = 0 to span.Length - 1 do
                body span[index] bindings

    member inline this.For
        (source : Memory<'T>, [<InlineIfLambda>] body : 'T -> FrozenMapBuffer<'Key, 'Value>)
        : FrozenMapBuffer<'Key, 'Value>
        =
        this.For ((Memory<'T>.op_Implicit source : ReadOnlyMemory<'T>), body)

    member inline _.While
        ([<InlineIfLambda>] guard : unit -> bool, body : FrozenMapBuffer<'Key, 'Value>)
        : FrozenMapBuffer<'Key, 'Value>
        =
        fun bindings ->
            while guard () do
                body bindings

    member inline _.TryWith
        (body : FrozenMapBuffer<'Key, 'Value>, [<InlineIfLambda>] handler : exn -> FrozenMapBuffer<'Key, 'Value>)
        : FrozenMapBuffer<'Key, 'Value>
        =
        fun bindings ->
            try
                body bindings
            with ex ->
                handler ex bindings

    member inline _.TryFinally
        (body : FrozenMapBuffer<'Key, 'Value>, [<InlineIfLambda>] compensation : unit -> unit)
        : FrozenMapBuffer<'Key, 'Value>
        =
        fun bindings ->
            try
                body bindings
            finally
                compensation ()

    member inline _.Using
        (resource : 'Resource, [<InlineIfLambda>] body : 'Resource -> FrozenMapBuffer<'Key, 'Value>)
        : FrozenMapBuffer<'Key, 'Value>
        =
        fun bindings ->
            use resource = resource
            body resource bindings

    member _.Run (buffer : FrozenMapBuffer<'Key, 'Value>) : FrozenMap<'Key, 'Value> =
        let bindings = Dictionary<'Key, 'Value> keyComparer
        buffer bindings
        // ToFrozenDictionary reads a dictionary whose comparer equals the given one without building another one
        FrozenDictionary.ToFrozenDictionary (bindings, keyComparer)

#warnon 1204
