namespace FSharp.Collections.Immutable

open System.Collections.Generic

[<AbstractClass; Sealed>]
type Seq =

    // ---- Conversion ----

    [<CompiledName "ToFrozenMap">]
    static member toFrozenMap (elements : seq<KeyValuePair<'Key, 'Value>>) : FrozenMap<'Key, 'Value> when 'Key : not null =
        FrozenMap.ofSeq elements

    [<CompiledName "ToFrozenMap">]
    static member toFrozenMap (elements : seq<'Key * 'Value>) : FrozenMap<'Key, 'Value> when 'Key : not null =
        FrozenMap.ofSeq elements

    [<CompiledName "ToFrozenMap">]
    static member toFrozenMap (elements : seq<struct ('Key * 'Value)>) : FrozenMap<'Key, 'Value> when 'Key : not null =
        FrozenMap.ofSeq elements

    [<CompiledName "ToHashMap">]
    static member toHashMap (elements : seq<KeyValuePair<'Key, 'Value>>) : HashMap<'Key, 'Value> when 'Key : not null =
        HashMap.ofSeq elements

    [<CompiledName "ToHashMap">]
    static member toHashMap (elements : seq<'Key * 'Value>) : HashMap<'Key, 'Value> when 'Key : not null = HashMap.ofSeq elements

    [<CompiledName "ToHashMap">]
    static member toHashMap (elements : seq<struct ('Key * 'Value)>) : HashMap<'Key, 'Value> when 'Key : not null =
        HashMap.ofSeq elements

[<RequireQualifiedAccess>]
module Seq =

    // ---- Conversion ----

    [<CompiledName "ToFlatList">]
    let toFlatList (source : seq<'T>) = FlatList.ofSeq source
