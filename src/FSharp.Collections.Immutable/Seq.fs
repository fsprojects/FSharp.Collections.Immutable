[<RequireQualifiedAccess>]
module FSharp.Collections.Immutable.Seq

// ---- Conversion ----

[<CompiledName "ToFlatList">]
let toFlatList (source : seq<'T>) = FlatList.ofSeq source

[<CompiledName "ToHashSet">]
let toHashSet (elements : seq<'T>) = HashSet.ofSeq elements

[<CompiledName "ToSortedSet">]
let toSortedSet (elements : seq<'T>) = SortedSet.ofSeq elements
