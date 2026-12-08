[<RequireQualifiedAccess>]
module FSharp.Collections.Immutable.Seq

// ---- Conversion ----

[<CompiledName "ToFlatList">]
let toFlatList (source : seq<'T>) = FlatList.ofSeq source

[<CompiledName "ToFrozenSet">]
let toFrozenSet (elements : seq<'T>) = FrozenSet.ofSeq elements

[<CompiledName "ToHashSet">]
let toHashSet (elements : seq<'T>) = HashSet.ofSeq elements
