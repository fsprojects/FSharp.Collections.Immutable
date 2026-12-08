[<RequireQualifiedAccess>]
module FSharp.Collections.Immutable.Seq

// ---- Conversion ----

[<CompiledName "ToEquatableArray">]
let toEquatableArray (source : seq<'T>) = EquatableArray.ofSeq source

[<CompiledName "ToFlatList">]
let toFlatList (source : seq<'T>) = FlatList.ofSeq source
