[<RequireQualifiedAccess>]
module FSharp.Collections.Immutable.Seq

// ---- Conversion ----

[<CompiledName "ToFlatList">]
let toFlatList (source : seq<'T>) = FlatList.ofSeq source

[<CompiledName "ToIndexedList">]
let toIndexedList (source : seq<'T>) = IndexedList.ofSeq source

[<CompiledName "ToStack">]
let toStack (source : seq<'T>) = Stack.ofSeq source
