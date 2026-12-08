namespace FSharp.Collections.Immutable

open System.Collections.Generic

[<AbstractClass; Sealed>]
type Seq =

    // ---- Conversion ----

    [<CompiledName "ToHashMap">]
    static member toHashMap (elements : seq<KeyValuePair<'Key, 'Value>>) : HashMap<'Key, 'Value> when 'Key : not null =
        HashMap.ofSeq elements

    [<CompiledName "ToHashMap">]
    static member toHashMap (elements : seq<'Key * 'Value>) : HashMap<'Key, 'Value> when 'Key : not null = HashMap.ofSeq elements

    [<CompiledName "ToHashMap">]
    static member toHashMap (elements : seq<struct ('Key * 'Value)>) : HashMap<'Key, 'Value> when 'Key : not null =
        HashMap.ofSeq elements

    [<CompiledName "ToSortedMap">]
    static member toSortedMap
        (elements : seq<KeyValuePair<'Key, 'Value>>)
        : SortedMap<'Key, 'Value> when 'Key : not null and 'Key : comparison
        =
        SortedMap.ofSeq elements

    [<CompiledName "ToSortedMap">]
    static member toSortedMap
        (elements : seq<'Key * 'Value>)
        : SortedMap<'Key, 'Value> when 'Key : not null and 'Key : comparison
        =
        SortedMap.ofSeq elements

    [<CompiledName "ToSortedMap">]
    static member toSortedMap
        (elements : seq<struct ('Key * 'Value)>)
        : SortedMap<'Key, 'Value> when 'Key : not null and 'Key : comparison
        =
        SortedMap.ofSeq elements

[<RequireQualifiedAccess>]
module Seq =

    // ---- Conversion ----

    [<CompiledName "ToFlatList">]
    let toFlatList (source : seq<'T>) = FlatList.ofSeq source
