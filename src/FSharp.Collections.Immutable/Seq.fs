[<RequireQualifiedAccess>]
module FSharp.Collections.Immutable.Seq

// ---- Conversion ----

[<CompiledName "ToFlatList">]
let toFlatList (source : seq<'T>) = FlatList.ofSeq source

[<CompiledName "ToIndexedList">]
let toIndexedList (source : seq<'T>) = IndexedList.ofSeq source

[<CompiledName "ToQueue">]
let toQueue (source : seq<'T>) = Queue.ofSeq source
