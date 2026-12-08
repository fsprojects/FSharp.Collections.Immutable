[<RequireQualifiedAccess>]
module FSharp.Collections.Immutable.FlatList

open System
open System.Collections.Generic
open System.Collections.Immutable
open System.Runtime.InteropServices

// Most functions unwrap the underlying array without a copy, call the FSharp.Core Array function, and wrap its fresh
// result without a copy, so that they have the semantics and the exceptions of the Array module.

// ---- Creation ----

[<CompiledName "Create">]
let create count (value : 'T) = Array.create count value |> wrapArray

[<GeneralizableValue>]
[<CompiledName "Empty">]
let empty<'T> : FlatList<'T> = ImmutableArray<'T>.Empty

[<CompiledName "Initialize">]
let init count (initializer : int -> 'T) = Array.init count initializer |> wrapArray

[<CompiledName "OfArray">]
let ofArray (array : 'T array) = Array.copy array |> wrapArray

[<CompiledName "OfList">]
let ofList (list : 'T list) =
    // Array.ofList dereferences a null list without a check; a null input throws ArgumentNullException here
    checkNotNull (nameof list) list
    Array.ofList list |> wrapArray

[<CompiledName "OfReadOnlySpan">]
let ofReadOnlySpan (span : ReadOnlySpan<'T>) = ImmutableArray.Create<'T> span

[<CompiledName "OfSeq">]
let ofSeq (source : seq<'T>) =
    match source with
    // An immutable array needs no copy; a default one is a default FlatList, which no function accepts
    | :? ImmutableArray<'T> as array ->
        checkNotDefault (nameof source) array
        array
    | _ ->
        // A default flat list of a derived type is also a sequence of its base type, and Array.ofSeq would fail on it
        checkNotNullOrDefaultSeq (nameof source) source
        Array.ofSeq source |> wrapArray

[<CompiledName "OfSpan">]
let ofSpan (span : Span<'T>) = ImmutableArray.Create<'T> span

[<CompiledName "Replicate">]
let replicate count (initial : 'T) = Array.replicate count initial |> wrapArray

[<CompiledName "Singleton">]
let singleton (value : 'T) = ImmutableArray.Create<'T> value

[<CompiledName "Unfold">]
let unfold (generator : 'State -> struct ('T * 'State) voption) (state : 'State) =
    let builder = ImmutableArray.CreateBuilder<'T>()
    let mutable state = state
    let mutable go = true

    while go do
        match generator state with
        | ValueSome (struct (item, next)) ->
            builder.Add item
            state <- next
        | ValueNone -> go <- false

    builder.DrainToImmutable ()

// ---- Builder ----

[<CompiledName "Build">]
let build (action : FlatList<'T>.Builder -> unit) =
    let builder = ImmutableArray.CreateBuilder<'T>()
    action builder
    builder.DrainToImmutable ()

[<CompiledName "CreateBuilder">]
let builder () : FlatList<'T>.Builder = ImmutableArray.CreateBuilder<'T>()

[<CompiledName "CreateBuilderWithCapacity">]
let builderWith (capacity : int) : FlatList<'T>.Builder = ImmutableArray.CreateBuilder<'T> capacity

[<CompiledName "MoveFromBuilder">]
let moveFromBuilder (builder : FlatList<'T>.Builder) =
    checkNotNull (nameof builder) builder
    builder.MoveToImmutable ()

[<CompiledName "OfBuilder">]
let ofBuilder (builder : FlatList<'T>.Builder) =
    checkNotNull (nameof builder) builder
    builder.ToImmutable ()

[<CompiledName "ToBuilder">]
let toBuilder (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.ToBuilder ()

[<CompiledName "Update">]
let update (action : FlatList<'T>.Builder -> unit) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    let builder = array.ToBuilder ()
    action builder
    builder.DrainToImmutable ()

// ---- Properties ----

[<CompiledName "IsEmpty">]
let isEmpty (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.IsEmpty

[<CompiledName "Length">]
let length (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.Length

// ---- Access ----

[<CompiledName "ExactlyOne">]
let exactlyOne (array : FlatList<'T>) = Array.exactlyOne (unwrapArray (nameof array) array)

[<CompiledName "Head">]
let head (array : FlatList<'T>) = Array.head (unwrapArray (nameof array) array)

[<CompiledName "Item">]
let item index (array : FlatList<'T>) = Array.item index (unwrapArray (nameof array) array)

[<CompiledName "Last">]
let last (array : FlatList<'T>) = Array.last (unwrapArray (nameof array) array)

[<CompiledName "Tail">]
let tail (array : FlatList<'T>) = Array.tail (unwrapArray (nameof array) array) |> wrapArray

[<CompiledName "TryExactlyOne">]
let tryExactlyOne (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    if array.Length = 1 then ValueSome array[0] else ValueNone

[<CompiledName "TryHead">]
let tryHead (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    if array.IsEmpty then ValueNone else ValueSome array[0]

[<CompiledName "TryItem">]
let tryItem index (array : FlatList<'T>) =
    checkNotDefault (nameof array) array

    if index < 0 || index >= array.Length then
        ValueNone
    else
        ValueSome array[index]

[<CompiledName "TryLast">]
let tryLast (array : FlatList<'T>) =
    checkNotDefault (nameof array) array

    if array.IsEmpty then
        ValueNone
    else
        ValueSome array[array.Length - 1]

[<CompiledName "TryTail">]
let tryTail (array : FlatList<'T>) =
    let source = unwrapArray (nameof array) array

    if source.Length = 0 then
        ValueNone
    else
        ValueSome (Array.tail source |> wrapArray)

// ---- Search ----

// Array.BinarySearch calls the count of a range length. The functions of this module report it as count, the name of
// their own parameter, with the type and the message of the BCL; the check of a range beyond the end stays with the BCL
let private checkBinarySearchRange index count =
    if index < 0 then
        raise (ArgumentOutOfRangeException (nameof index, ErrorStrings.NeedNonNegativeNumber))

    if count < 0 then
        raise (ArgumentOutOfRangeException (nameof count, ErrorStrings.NeedNonNegativeNumber))

[<CompiledName "BinarySearch">]
let binarySearch (value : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    ImmutableArray.BinarySearch (array, value, DefaultComparer<'T>.Instance)

[<CompiledName "BinarySearchRange">]
let binarySearchRange index count (value : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    checkBinarySearchRange index count
    ImmutableArray.BinarySearch (array, index, count, value, DefaultComparer<'T>.Instance)

[<CompiledName "BinarySearchRangeWithComparer">]
let binarySearchRangeWithComparer (comparer : IComparer<'T>) index count (value : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    checkBinarySearchRange index count
    ImmutableArray.BinarySearch (array, index, count, value, comparer)

[<CompiledName "BinarySearchWithComparer">]
let binarySearchWithComparer (comparer : IComparer<'T>) (value : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    ImmutableArray.BinarySearch (array, value, comparer)

// The expansion of the inline Array.contains is a function of its own: in the last branch of contains it makes the F#
// compiler cut contains into two methods, and the call of the second one is a call that the runtime does not inline
let private containsByEquality (value : 'T) (items : 'T array) = Array.contains value items

// Array.contains is inline, so in a generic function it compares each element through the generic equality, which is
// a few times slower than the search of the BCL, and tens to hundreds of times slower for the types that the BCL
// searches with vector instructions: the shorter the element and the longer the array, the wider the gap.
// Array.IndexOf gives the answer of the equality of F# for the types of ElementTypes.isBitwise and for the enumerations
// (the BCL searches these with vector instructions), for the types of ElementTypes.isEquatableByValue, and for a float
// or a float32 once a nan is left out. Every other type keeps the equality of F#.
[<CompiledName "Contains">]
let contains (value : 'T) (array : FlatList<'T>) =
    let items = unwrapArray (nameof array) array

    if
        ElementTypes.isBitwise<'T>()
        || typeof<'T>.IsEnum
        || ElementTypes.isEquatableByValue<'T>()
    then
        Array.IndexOf<'T>(items, value) >= 0
    elif ElementTypes.hasIeeeEquality<'T>() then
        // F# finds nan unequal to every value, and the default comparer of the BCL finds it equal to itself: nothing
        // equals a nan
        not (ElementTypes.isUnequalToItself value)
        && Array.IndexOf<'T>(items, value) >= 0
    else
        containsByEquality value items

[<CompiledName "Exists">]
let exists predicate (array : FlatList<'T>) = Array.exists predicate (unwrapArray (nameof array) array)

[<CompiledName "Exists2">]
let exists2 predicate (array1 : FlatList<'T1>) (array2 : FlatList<'T2>) =
    Array.exists2 predicate (unwrapArray (nameof array1) array1) (unwrapArray (nameof array2) array2)

[<CompiledName "Find">]
let find predicate (array : FlatList<'T>) = Array.find predicate (unwrapArray (nameof array) array)

[<CompiledName "FindBack">]
let findBack predicate (array : FlatList<'T>) = Array.findBack predicate (unwrapArray (nameof array) array)

[<CompiledName "FindIndex">]
let findIndex predicate (array : FlatList<'T>) = Array.findIndex predicate (unwrapArray (nameof array) array)

[<CompiledName "FindIndexBack">]
let findIndexBack predicate (array : FlatList<'T>) = Array.findIndexBack predicate (unwrapArray (nameof array) array)

[<CompiledName "ForAll">]
let forall predicate (array : FlatList<'T>) = Array.forall predicate (unwrapArray (nameof array) array)

[<CompiledName "ForAll2">]
let forall2 predicate (array1 : FlatList<'T1>) (array2 : FlatList<'T2>) =
    Array.forall2 predicate (unwrapArray (nameof array1) array1) (unwrapArray (nameof array2) array2)

[<CompiledName "IndexOf">]
let indexOf (value : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.IndexOf value

[<CompiledName "IndexOfRange">]
let indexOfRange (startIndex : int) (count : int) (value : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.IndexOf (value, startIndex, count)

[<CompiledName "IndexOfRangeWith">]
let indexOfRangeWith (comparer : IEqualityComparer<'T>) (startIndex : int) (count : int) (value : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.IndexOf (value, startIndex, count, comparer)

[<CompiledName "IndexOfWith">]
let indexOfWith (comparer : IEqualityComparer<'T>) (value : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.IndexOf (value, 0, array.Length, comparer)

[<CompiledName "LastIndexOf">]
let lastIndexOf (value : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.LastIndexOf value

[<CompiledName "LastIndexOfRange">]
let lastIndexOfRange (startIndex : int) (count : int) (value : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.LastIndexOf (value, startIndex, count)

[<CompiledName "LastIndexOfRangeWith">]
let lastIndexOfRangeWith (comparer : IEqualityComparer<'T>) (startIndex : int) (count : int) (value : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.LastIndexOf (value, startIndex, count, comparer)

[<CompiledName "LastIndexOfWith">]
let lastIndexOfWith (comparer : IEqualityComparer<'T>) (value : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array

    // The BCL rejects the start index -1 of an empty array, so an empty array answers without asking it
    if array.IsEmpty then
        -1
    else
        array.LastIndexOf (value, array.Length - 1, array.Length, comparer)

[<CompiledName "Pick">]
let pick (chooser : 'T -> 'U voption) (array : FlatList<'T>) =
    let source = unwrapArray (nameof array) array
    let mutable result = ValueNone
    let mutable index = 0

    while result.IsNone && index < source.Length do
        result <- chooser source[index]
        index <- index + 1

    match result with
    | ValueSome value -> value
    | ValueNone -> Raise.indexNotFound ()

[<CompiledName "TryFind">]
let tryFind predicate (array : FlatList<'T>) =
    let source = unwrapArray (nameof array) array
    let mutable result = ValueNone
    let mutable index = 0

    while result.IsNone && index < source.Length do
        if predicate source[index] then
            result <- ValueSome source[index]

        index <- index + 1

    result

[<CompiledName "TryFindBack">]
let tryFindBack predicate (array : FlatList<'T>) =
    let source = unwrapArray (nameof array) array
    let mutable result = ValueNone
    let mutable index = source.Length - 1

    while result.IsNone && index >= 0 do
        if predicate source[index] then
            result <- ValueSome source[index]

        index <- index - 1

    result

[<CompiledName "TryFindIndex">]
let tryFindIndex predicate (array : FlatList<'T>) =
    let source = unwrapArray (nameof array) array
    let mutable result = ValueNone
    let mutable index = 0

    while result.IsNone && index < source.Length do
        if predicate source[index] then
            result <- ValueSome index

        index <- index + 1

    result

[<CompiledName "TryFindIndexBack">]
let tryFindIndexBack predicate (array : FlatList<'T>) =
    let source = unwrapArray (nameof array) array
    let mutable result = ValueNone
    let mutable index = source.Length - 1

    while result.IsNone && index >= 0 do
        if predicate source[index] then
            result <- ValueSome index

        index <- index - 1

    result

[<CompiledName "TryPick">]
let tryPick (chooser : 'T -> 'U voption) (array : FlatList<'T>) =
    let source = unwrapArray (nameof array) array
    let mutable result = ValueNone
    let mutable index = 0

    while result.IsNone && index < source.Length do
        result <- chooser source[index]
        index <- index + 1

    result

// ---- Transformation ----

[<CompiledName "Add">]
let add (value : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.Add value

[<CompiledName "AllPairs">]
let allPairs (array1 : FlatList<'T1>) (array2 : FlatList<'T2>) =
    Arrays.allPairs structPair (unwrapArray (nameof array1) array1) (unwrapArray (nameof array2) array2)
    |> wrapArray

[<CompiledName "Append">]
let append (array1 : FlatList<'T>) (array2 : FlatList<'T>) =
    checkNotDefault (nameof array1) array1
    checkNotDefault (nameof array2) array2
    array1.AddRange array2

[<CompiledName "Choose">]
let choose (chooser : 'T -> 'U voption) (array : FlatList<'T>) =
    let source = unwrapArray (nameof array) array
    let builder = ImmutableArray.CreateBuilder<'U>()

    for item in source do
        match chooser item with
        | ValueSome value -> builder.Add value
        | ValueNone -> ()

    builder.DrainToImmutable ()

[<CompiledName "ChunkBySize">]
let chunkBySize chunkSize (array : FlatList<'T>) =
    Array.chunkBySize chunkSize (unwrapArray (nameof array) array)
    |> Array.map wrapArray
    |> wrapArray

[<CompiledName "Collect">]
let collect (mapping : 'T -> FlatList<'U>) (array : FlatList<'T>) =
    let source = unwrapArray (nameof array) array
    let builder = ImmutableArray.CreateBuilder<'U>()

    for item in source do
        let items = mapping item
        // Array.collect dereferences a null result; a default result is a default FlatList, rejected as in concat
        checkNotDefault (nameof mapping) items
        builder.AddRange items

    builder.DrainToImmutable ()

/// The flat lists of a sequence in an array that the caller reads in place. Array.concat and Array.transpose read an array
/// of arrays in place and take a snapshot of any other sequence, which is also what the functions need that read the flat
/// lists more than once. The array under a flat list cannot change.
let private flatListsOf (arrays : seq<FlatList<'T>>) =
    match arrays with
    | :? FlatList<FlatList<'T>> as outer -> unwrapArray (nameof arrays) outer
    | :? (FlatList<'T> array) as outer -> outer
    | _ -> Seq.toArray arrays

/// Joins flat lists into one, in their order. The flat lists are read twice, to add up their lengths and to copy them, so
/// the array must not change meanwhile. A default flat list throws ArgumentNullException for the parameter of the name.
let private joinFlatLists (name : string) (parts : FlatList<'T> array) =
    let mutable total = 0L
    let mutable nonEmpty = 0
    let mutable last = empty

    for part in parts do
        checkNotDefault name part

        if part.Length > 0 then
            total <- total + int64 part.Length
            nonEmpty <- nonEmpty + 1
            last <- part

    if nonEmpty <= 1 then
        // Nothing to join: the only flat list with elements is the result, as append returns its other flat list
        last
    elif total > int64 Int32.MaxValue then
        // The result does not fit an array. Array.concat reports it as it does for any arrays: it adds up the lengths in
        // an int, which wraps around, so that it throws OverflowException or ArgumentException, depending on the total
        Array.concat (Array.map (unwrapArray name) parts)
        |> wrapArray
    else
        let result = Array.zeroCreate (int total)
        let mutable offset = 0

        for part in parts do
            part.CopyTo (result, offset)
            offset <- offset + part.Length

        wrapArray result

[<CompiledName "Concat">]
let concat (arrays : seq<FlatList<'T>>) =
    checkNotNullOrDefaultSeq (nameof arrays) arrays

    joinFlatLists (nameof arrays) (flatListsOf arrays)

[<CompiledName "Filter">]
let filter predicate (array : FlatList<'T>) =
    Array.filter predicate (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "Indexed">]
let indexed (array : FlatList<'T>) =
    Arrays.indexed structPair (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "InsertAt">]
let insertAt index (value : 'T) (source : FlatList<'T>) =
    Array.insertAt index value (unwrapArray (nameof source) source)
    |> wrapArray

[<CompiledName "InsertManyAt">]
let insertManyAt index (values : seq<'T>) (source : FlatList<'T>) =
    let array = unwrapArray (nameof source) source
    let inRange = index >= 0 && index <= array.Length

    // Array.insertManyAt checks the index before it enumerates the values, and it names the values source then, as
    // Seq.toArray does; the check of the values comes after the one of the index and names the parameter of this function
    if inRange then
        checkNotNullOrDefaultSeq (nameof values) values

    match values with
    // InsertRange copies the values straight into the result, where Array.insertManyAt copies them into a temporary array
    // first. It reads the count of the values before it enumerates them, so only the values with a count that cannot
    // change meanwhile go to it: an array and a flat list. They stay typed as a sequence on purpose: the overload of
    // InsertRange for an array keeps the array of the caller instead of copying it when the flat list is empty. A flat
    // list of values that goes into an empty flat list is returned as it is, without a copy
    | :? ('T array)
    | :? FlatList<'T> when inRange -> source.InsertRange (index, values)
    | _ -> Array.insertManyAt index values array |> wrapArray

[<CompiledName "Map">]
let map (mapping : 'T -> 'U) (array : FlatList<'T>) =
    Array.map mapping (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "Map2">]
let map2 (mapping : 'T1 -> 'T2 -> 'U) (array1 : FlatList<'T1>) (array2 : FlatList<'T2>) =
    Array.map2 mapping (unwrapArray (nameof array1) array1) (unwrapArray (nameof array2) array2)
    |> wrapArray

[<CompiledName "Map3">]
let map3 (mapping : 'T1 -> 'T2 -> 'T3 -> 'U) (array1 : FlatList<'T1>) (array2 : FlatList<'T2>) (array3 : FlatList<'T3>) =
    Array.map3
        mapping
        (unwrapArray (nameof array1) array1)
        (unwrapArray (nameof array2) array2)
        (unwrapArray (nameof array3) array3)
    |> wrapArray

[<CompiledName "MapIndexed">]
let mapi (mapping : int -> 'T -> 'U) (array : FlatList<'T>) =
    Array.mapi mapping (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "MapIndexed2">]
let mapi2 (mapping : int -> 'T1 -> 'T2 -> 'U) (array1 : FlatList<'T1>) (array2 : FlatList<'T2>) =
    Array.mapi2 mapping (unwrapArray (nameof array1) array1) (unwrapArray (nameof array2) array2)
    |> wrapArray

[<CompiledName "Pairwise">]
let pairwise (array : FlatList<'T>) =
    Arrays.pairwise structPair (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "Permute">]
let permute indexMap (array : FlatList<'T>) =
    Array.permute indexMap (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "Remove">]
let remove (item : 'T) (source : FlatList<'T>) =
    checkNotDefault (nameof source) source
    source.Remove item

[<CompiledName "RemoveAt">]
let removeAt index (source : FlatList<'T>) =
    Array.removeAt index (unwrapArray (nameof source) source)
    |> wrapArray

/// The number of values from which the removal counts them in a dictionary instead of searching for each of them. The
/// search of the BCL is vectorized for the integers, so that it is faster below about 500 integers, and below about 100
/// strings, and above it takes the time of each value for each element. At 512 counting is never much slower, and in a
/// long flat list it is faster from there on, dozens of times for thousands of strings.
[<Literal>]
let private countedValuesFrom = 512

/// The number of elements from which the removal counts the values. Counting builds a dictionary of all the values before
/// it reads the flat list, so that a short one is searched faster and without that memory: a million values against one
/// integer take seven times as long when they are counted, and 52 MB instead of 80 B. Values that match nothing are the
/// worst case of counting, which is faster than the search for strings and tuples from about 128 elements on.
[<Literal>]
let private countedElementsFrom = 256

/// The same number for the primitive types and the enumerations, which the BCL compares without a call, most of them with
/// SIMD instructions, so that counting pays off later for them: it is no slower from about 500 elements on, and clearly
/// faster from about a thousand.
[<Literal>]
let private countedPrimitivesFrom = 1_024

/// The most entries that the dictionary of the values reserves before it has seen them. The reservation saves the
/// garbage of the resizes when the values differ, as they usually do (4 000 distinct integers: 81 KB allocated instead of
/// 154 KB), but it takes the memory of every value, also of one that repeats (a million equal integers reserved 23 MB).
/// Above the limit, the dictionary grows with the values that differ.
[<Literal>]
let private reservedEntriesUpTo = 65_536

/// The assembly of the core library of .NET.
let private coreLibrary = typeof<obj>.Assembly

/// <summary>
/// Tells whether a comparer hashes as it equals, so that a dictionary finds the elements that it finds equal:
/// <see cref="P:System.Collections.Generic.EqualityComparer`1.Default"/> and the string comparers of the .NET libraries.
/// Any other comparer has only <see cref="M:System.Collections.Generic.IEqualityComparer`1.Equals(`0,`0)"/> to go by, and
/// one may find <see langword="null"/> equal to another element, which a dictionary cannot represent.
/// </summary>
/// <remarks>
/// <see cref="T:System.StringComparer"/> is abstract and any assembly may derive from it, so that the assembly of the
/// class of the comparer is checked too.
/// </remarks>
let private hashesAsItEquals (comparer : IEqualityComparer<'T>) =
    obj.ReferenceEquals (comparer, EqualityComparer<'T>.Default)
    || (
        match box comparer with
        | :? StringComparer as stringComparer -> obj.ReferenceEquals (stringComparer.GetType().Assembly, coreLibrary)
        | _ -> false
    )

/// <summary>
/// The comparer of the keys of the dictionary of values, which wraps them because a dictionary rejects a
/// <see langword="null"/> key and the elements of a flat list may be <see langword="null"/>. It finds such an element
/// equal only to another one, as the comparers that
/// <see cref="M:FSharp.Collections.Immutable.FlatList.hashesAsItEquals``1(System.Collections.Generic.IEqualityComparer{``0})"/>
/// accepts do.
/// </summary>
let private keyComparerOf (comparer : IEqualityComparer<'T>) = {

    new IEqualityComparer<Arrays.NullableKey<'T>> with

        member _.Equals (left, right) =
            // A value type has no null to tell apart, and the check is folded away for it
            if typeof<'T>.IsValueType then
                comparer.Equals (left.Key, right.Key)
            else
                match box left.Key, box right.Key with
                | null, null -> true
                | null, _
                | _, null -> false
                | _ -> comparer.Equals (left.Key, right.Key)

        member _.GetHashCode key =
            if typeof<'T>.IsValueType then
                comparer.GetHashCode key.Key
            else
                match box key.Key with
                | null -> 0
                | _ -> comparer.GetHashCode key.Key
}

/// <summary>
/// The array without one element for each of the values: the first element that equals the value and that no earlier value
/// has removed, as
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.RemoveRange(System.Collections.Generic.IEnumerable{`0},System.Collections.Generic.IEqualityComparer{`0})"/>
/// removes it. The values are counted in a dictionary, and one pass over the array removes the first elements of each
/// value, as many as the value has been counted. The array itself comes back when nothing is removed.
/// </summary>
let private removeByCounts (comparer : IEqualityComparer<'T>) (values : 'T array) (array : 'T array) =
    let counts =
        Dictionary<Arrays.NullableKey<'T>, int>(min values.Length reservedEntriesUpTo, keyComparerOf comparer)

    for value in values do
        let key : Arrays.NullableKey<'T> = { Key = value }
        let mutable count = 0
        counts[key] <- if counts.TryGetValue (key, &count) then count + 1 else 1

    let removed = ResizeArray<int>()
    let mutable index = 0

    // Each removal uses one count, so that no value is left to find after values.Length removals: the scan stops there and
    // the rest of the array is copied as it is, without a lookup for each element
    while index < array.Length && removed.Count < values.Length do
        let key : Arrays.NullableKey<'T> = { Key = array[index] }
        let mutable count = 0

        if counts.TryGetValue (key, &count) && count > 0 then
            counts[key] <- count - 1
            removed.Add index

        index <- index + 1

    if removed.Count = 0 then
        array
    else
        let result = Array.zeroCreate (array.Length - removed.Count)
        let mutable copied = 0
        let mutable start = 0

        for index in removed do
            Array.Copy (array, start, result, copied, index - start)
            copied <- copied + index - start
            start <- index + 1

        Array.Copy (array, start, result, copied, array.Length - start)
        result

/// Tells whether this many values are counted for the flat list that they are removed from: there are enough values and
/// enough elements for counting to pay off, and the comparer hashes as it equals.
let private isCounted (comparer : IEqualityComparer<'T>) (source : FlatList<'T>) (count : int) =
    let countedFrom =
        if typeof<'T>.IsPrimitive || typeof<'T>.IsEnum then
            countedPrimitivesFrom
        else
            countedElementsFrom

    count >= countedValuesFrom
    && source.Length >= countedFrom
    && hashesAsItEquals comparer

/// <summary>
/// The number of the values of a collection that holds them, so that an array of them holds what it yields one by one.
/// Only these types are known to: a collection of another type may yield one object again and again and change it between
/// the values, although it knows how many there are.
/// </summary>
/// <remarks>
/// <see cref="T:System.Collections.Generic.ICollection`1"/> and
/// <see cref="T:System.Collections.Generic.IReadOnlyCollection`1"/> are not matched for that reason: any class may
/// implement them, and they promise a count and an enumeration, nothing about the values.
/// </remarks>
[<return : Struct>]
let private (|HeldValues|_|) (items : seq<'T>) =
    match items with
    | :? ('T array) as values -> ValueSome values.Length
    | :? FlatList<'T> as values -> ValueSome values.Length
    | :? ('T list) as values -> ValueSome values.Length
    | :? System.Collections.Immutable.ImmutableList<'T> as values -> ValueSome values.Count
    | :? System.Collections.Immutable.ImmutableHashSet<'T> as values -> ValueSome values.Count
    | :? System.Collections.Immutable.ImmutableSortedSet<'T> as values -> ValueSome values.Count
    // These two are not sealed, and a class that derives from one of them may implement the enumeration again
    | :? ResizeArray<'T> as values when Type.(=) (items.GetType (), typeof<ResizeArray<'T>>) -> ValueSome values.Count
    | :? System.Collections.Generic.HashSet<'T> as values when
        Type.(=) (items.GetType (), typeof<System.Collections.Generic.HashSet<'T>>)
        ->
        ValueSome values.Count
    | _ -> ValueNone

/// <summary>
/// The flat list without one element for each of the values, in a comparer.
/// <see cref="M:System.Collections.Immutable.ImmutableArray`1.RemoveRange(System.Collections.Generic.IEnumerable{`0},System.Collections.Generic.IEqualityComparer{`0})"/>
/// searches the flat list for each value, which is O(n * m) for m values, so that many values are counted, which is
/// O(n + m), where the flat list and the comparer allow it. Counting needs all the values before the first element is
/// removed, so that only the values that are held already are counted. The search takes every other value as it reads it,
/// so that the comparer sees each value as it was yielded.
/// </summary>
let private removeValues (comparer : IEqualityComparer<'T>) (items : seq<'T>) (source : FlatList<'T>) =
    match items with
    | HeldValues count when isCounted comparer source count ->
        let values =
            match items with
            | :? ('T array) as values -> values
            | :? FlatList<'T> as values -> unwrapArray (nameof items) values
            | _ -> Seq.toArray items

        // When nothing is removed, the array under the flat list comes back, and so does the flat list that wraps it
        wrapArray (removeByCounts comparer values (unwrapArray (nameof source) source))
    // The same overload takes an array and a flat list: the one for an array was slower for short flat lists of strings
    | _ -> source.RemoveRange (items, comparer)

[<CompiledName "RemoveMany">]
let removeMany (items : seq<'T>) (source : FlatList<'T>) =
    checkNotDefault (nameof source) source
    checkNotNullOrDefaultSeq (nameof items) items
    removeValues EqualityComparer<'T>.Default items source

[<CompiledName "RemoveManyAt">]
let removeManyAt index count (source : FlatList<'T>) =
    Array.removeManyAt index count (unwrapArray (nameof source) source)
    |> wrapArray

[<CompiledName "RemoveManyWith">]
let removeManyWith (comparer : IEqualityComparer<'T>) (items : seq<'T>) (source : FlatList<'T>) =
    checkNotDefault (nameof source) source
    checkNotNullOrDefaultSeq (nameof items) items
    removeValues comparer items source

[<CompiledName "RemoveWith">]
let removeWith (comparer : IEqualityComparer<'T>) (item : 'T) (source : FlatList<'T>) =
    checkNotDefault (nameof source) source
    source.Remove (item, comparer)

[<CompiledName "Replace">]
let replace (oldValue : 'T) (newValue : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.Replace (oldValue, newValue)

[<CompiledName "ReplaceWith">]
let replaceWith (comparer : IEqualityComparer<'T>) (oldValue : 'T) (newValue : 'T) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.Replace (oldValue, newValue, comparer)

[<CompiledName "Reverse">]
let rev (array : FlatList<'T>) = Array.rev (unwrapArray (nameof array) array) |> wrapArray

[<CompiledName "Transpose">]
let transpose (arrays : seq<FlatList<'T>>) =
    checkNotNullOrDefaultSeq (nameof arrays) arrays

    let rows = flatListsOf arrays

    // The checks come in the order of Array.transpose: a default flat list is rejected where the sequence is read, then
    // each length is compared with the length of the first flat list, in the order of the flat lists
    for row in rows do
        checkNotDefault (nameof arrays) row

    if rows.Length = 0 then
        empty
    else
        let width = rows[0].Length

        for index = 1 to rows.Length - 1 do
            if rows[index].Length <> width then
                Raise.invalidArgDifferentArrayLength "array.[0]" width $"array.[%d{index}]" rows[index].Length

        // The columns are written straight into their arrays: Array.transpose builds an array of arrays, which the
        // function would wrap again
        let columns = Array.zeroCreate<FlatList<'T>> width

        for column = 0 to width - 1 do
            let items = Array.zeroCreate rows.Length

            for row = 0 to rows.Length - 1 do
                items[row] <- rows[row][column]

            columns[column] <- wrapArray items

        wrapArray columns

[<CompiledName "Unzip">]
let unzip (array : FlatList<struct ('T1 * 'T2)>) =
    let struct (first, second) = Arrays.unzip id (unwrapArray (nameof array) array)
    struct (wrapArray first, wrapArray second)

[<CompiledName "Unzip3">]
let unzip3 (array : FlatList<struct ('T1 * 'T2 * 'T3)>) =
    let struct (first, second, third) = Arrays.unzip3 id (unwrapArray (nameof array) array)
    struct (wrapArray first, wrapArray second, wrapArray third)

[<CompiledName "UpdateAt">]
let updateAt index (value : 'T) (source : FlatList<'T>) =
    Array.updateAt index value (unwrapArray (nameof source) source)
    |> wrapArray

[<CompiledName "Where">]
let where predicate (array : FlatList<'T>) =
    Array.filter predicate (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "Windowed">]
let windowed windowSize (array : FlatList<'T>) =
    Array.windowed windowSize (unwrapArray (nameof array) array)
    |> Array.map wrapArray
    |> wrapArray

[<CompiledName "Zip">]
let zip (array1 : FlatList<'T1>) (array2 : FlatList<'T2>) =
    let source1 = unwrapArray (nameof array1) array1
    let source2 = unwrapArray (nameof array2) array2
    ArrayChecks.sameLengths (nameof array1) source1 (nameof array2) source2
    Arrays.zip structPair source1 source2 |> wrapArray

[<CompiledName "Zip3">]
let zip3 (array1 : FlatList<'T1>) (array2 : FlatList<'T2>) (array3 : FlatList<'T3>) =
    let source1 = unwrapArray (nameof array1) array1
    let source2 = unwrapArray (nameof array2) array2
    let source3 = unwrapArray (nameof array3) array3
    ArrayChecks.sameLengths3 (nameof array1) source1 (nameof array2) source2 (nameof array3) source3

    Arrays.zip3 structTriple source1 source2 source3
    |> wrapArray

// ---- Folding ----

// The inline functions can use public members only, so they check and unwrap the array themselves
[<CompiledName "Average">]
let inline average (array : FlatList<'T>) : 'T =
    if array.IsDefault then
        nullArg (nameof array)

    Array.average (
        ImmutableCollectionsMarshal.AsArray array
        |> Unchecked.nonNull
    )

[<CompiledName "AverageBy">]
let inline averageBy ([<InlineIfLambda>] projection : 'T -> 'U) (array : FlatList<'T>) : 'U =
    if array.IsDefault then
        nullArg (nameof array)

    Array.averageBy
        projection
        (ImmutableCollectionsMarshal.AsArray array
         |> Unchecked.nonNull)

[<CompiledName "CompareWith">]
let compareWith comparer (array1 : FlatList<'T>) (array2 : FlatList<'T>) =
    Array.compareWith comparer (unwrapArray (nameof array1) array1) (unwrapArray (nameof array2) array2)

[<CompiledName "Fold">]
let fold (folder : 'State -> 'T -> 'State) (state : 'State) (array : FlatList<'T>) =
    Array.fold folder state (unwrapArray (nameof array) array)

[<CompiledName "Fold2">]
let fold2 (folder : 'State -> 'T1 -> 'T2 -> 'State) (state : 'State) (array1 : FlatList<'T1>) (array2 : FlatList<'T2>) =
    Array.fold2 folder state (unwrapArray (nameof array1) array1) (unwrapArray (nameof array2) array2)

[<CompiledName "FoldBack">]
let foldBack (folder : 'T -> 'State -> 'State) (array : FlatList<'T>) (state : 'State) =
    Array.foldBack folder (unwrapArray (nameof array) array) state

[<CompiledName "FoldBack2">]
let foldBack2 (folder : 'T1 -> 'T2 -> 'State -> 'State) (array1 : FlatList<'T1>) (array2 : FlatList<'T2>) (state : 'State) =
    Array.foldBack2 folder (unwrapArray (nameof array1) array1) (unwrapArray (nameof array2) array2) state

[<CompiledName "Iterate">]
let iter action (array : FlatList<'T>) = Array.iter action (unwrapArray (nameof array) array)

[<CompiledName "Iterate2">]
let iter2 action (array1 : FlatList<'T1>) (array2 : FlatList<'T2>) =
    Array.iter2 action (unwrapArray (nameof array1) array1) (unwrapArray (nameof array2) array2)

[<CompiledName "IterateIndexed">]
let iteri action (array : FlatList<'T>) = Array.iteri action (unwrapArray (nameof array) array)

[<CompiledName "IterateIndexed2">]
let iteri2 action (array1 : FlatList<'T1>) (array2 : FlatList<'T2>) =
    Array.iteri2 action (unwrapArray (nameof array1) array1) (unwrapArray (nameof array2) array2)

[<CompiledName "MapFold">]
let mapFold (mapping : 'State -> 'T -> struct ('Result * 'State)) (state : 'State) (array : FlatList<'T>) =
    let source = unwrapArray (nameof array) array
    let results = Array.zeroCreate source.Length
    let mutable state = state

    for index = 0 to source.Length - 1 do
        let struct (result, next) = mapping state source[index]
        results[index] <- result
        state <- next

    struct (wrapArray results, state)

[<CompiledName "MapFoldBack">]
let mapFoldBack (mapping : 'T -> 'State -> struct ('Result * 'State)) (array : FlatList<'T>) (state : 'State) =
    let source = unwrapArray (nameof array) array
    let results = Array.zeroCreate source.Length
    let mutable state = state

    for index = source.Length - 1 downto 0 do
        let struct (result, next) = mapping source[index] state
        results[index] <- result
        state <- next

    struct (wrapArray results, state)

// Inline, as Array.max is: the comparison is compiled for the element type of the caller. Inside a function that is not
// inline it is the generic comparison, which boxes both elements of every comparison of a value type. The helpers that
// the body calls are inline too, because a public inline function cannot call an internal function that is not.
// A long array of integers goes to the BCL, which finds its greatest or smallest element with vector instructions.
[<CompiledName "Max">]
let inline max (array : FlatList<'T>) : 'T when 'T : comparison =
    let items = unwrapArray (nameof array) array

    match Extremes.tryMax items with
    | ValueSome result -> result
    | ValueNone -> Array.max items

// maxBy and minBy are inline for the same reason: the keys are compared in their type, and a projection that is a lambda
// is inlined into the loop
[<CompiledName "MaxBy">]
let inline maxBy ([<InlineIfLambda>] projection : 'T -> 'U) (array : FlatList<'T>) : 'T when 'U : comparison =
    Array.maxBy projection (unwrapArray (nameof array) array)

[<CompiledName "Min">]
let inline min (array : FlatList<'T>) : 'T when 'T : comparison =
    let items = unwrapArray (nameof array) array

    match Extremes.tryMin items with
    | ValueSome result -> result
    | ValueNone -> Array.min items

[<CompiledName "MinBy">]
let inline minBy ([<InlineIfLambda>] projection : 'T -> 'U) (array : FlatList<'T>) : 'T when 'U : comparison =
    Array.minBy projection (unwrapArray (nameof array) array)

[<CompiledName "Reduce">]
let reduce reduction (array : FlatList<'T>) = Array.reduce reduction (unwrapArray (nameof array) array)

[<CompiledName "ReduceBack">]
let reduceBack reduction (array : FlatList<'T>) = Array.reduceBack reduction (unwrapArray (nameof array) array)

[<CompiledName "Scan">]
let scan (folder : 'State -> 'T -> 'State) (state : 'State) (array : FlatList<'T>) =
    Array.scan folder state (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "ScanBack">]
let scanBack (folder : 'T -> 'State -> 'State) (array : FlatList<'T>) (state : 'State) =
    Array.scanBack folder (unwrapArray (nameof array) array) state
    |> wrapArray

[<CompiledName "Sum">]
let inline sum (array : FlatList<'T>) : 'T =
    if array.IsDefault then
        nullArg (nameof array)

    Array.sum (
        ImmutableCollectionsMarshal.AsArray array
        |> Unchecked.nonNull
    )

[<CompiledName "SumBy">]
let inline sumBy ([<InlineIfLambda>] projection : 'T -> 'U) (array : FlatList<'T>) : 'U =
    if array.IsDefault then
        nullArg (nameof array)

    Array.sumBy
        projection
        (ImmutableCollectionsMarshal.AsArray array
         |> Unchecked.nonNull)

// ---- Partitioning and grouping ----

[<CompiledName "CountBy">]
let countBy (projection : 'T -> 'Key) (array : FlatList<'T>) =
    Arrays.countBy structPair projection (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "Distinct">]
let distinct (array : FlatList<'T>) =
    Array.distinct (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "DistinctBy">]
let distinctBy (projection : 'T -> 'Key) (array : FlatList<'T>) =
    Array.distinctBy projection (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "Except">]
let except (itemsToExclude : seq<'T>) (array : FlatList<'T>) =
    // FSharp.Core checks the items to exclude first
    checkNotNullOrDefaultSeq (nameof itemsToExclude) itemsToExclude
    Array.except itemsToExclude (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "GroupBy">]
let groupBy (projection : 'T -> 'Key) (array : FlatList<'T>) =
    Arrays.groupBy (fun key items -> struct (key, wrapArray items)) projection (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "Partition">]
let partition predicate (array : FlatList<'T>) =
    let accepted, rejected = Array.partition predicate (unwrapArray (nameof array) array)
    struct (wrapArray accepted, wrapArray rejected)

[<CompiledName "PartitionWith">]
let partitionWith (partitioner : 'T -> Choice<'T1, 'T2>) (array : FlatList<'T>) =
    let first, second = Array.partitionWith partitioner (unwrapArray (nameof array) array)
    struct (wrapArray first, wrapArray second)

// The range functions repeat the checks of Array.skip, Array.take and Array.splitAt and then slice: a slice copies the
// selected elements, unless the range is empty or covers the whole array

[<CompiledName "Skip">]
let skip count (array : FlatList<'T>) =
    checkNotDefault (nameof array) array

    if count > array.Length then
        Raise.invalidArgOutOfRange (nameof count) count "array.Length" array.Length

    if count = array.Length then
        empty
    else
        let count = Operators.max count 0
        array.Slice (count, array.Length - count)

[<CompiledName "SkipLast">]
let skipLast count (array : FlatList<'T>) =
    checkNotDefault (nameof array) array

    if count > array.Length then
        Raise.invalidArgOutOfRange (nameof count) count "array.Length" array.Length

    if count = array.Length then
        empty
    else
        array.Slice (0, array.Length - Operators.max count 0)

[<CompiledName "SkipWhile">]
let skipWhile predicate (array : FlatList<'T>) =
    let source = unwrapArray (nameof array) array
    let mutable index = 0

    while index < source.Length && predicate source[index] do
        index <- index + 1

    array.Slice (index, source.Length - index)

[<CompiledName "SplitAt">]
let splitAt index (array : FlatList<'T>) =
    checkNotDefault (nameof array) array

    if index < 0 then
        Raise.invalidArgInputMustBeNonNegative (nameof index) index

    if array.Length < index then
        Raise.notEnoughElements ()

    struct (array.Slice (0, index), array.Slice (index, array.Length - index))

[<CompiledName "SplitInto">]
let splitInto count (array : FlatList<'T>) =
    Array.splitInto count (unwrapArray (nameof array) array)
    |> Array.map wrapArray
    |> wrapArray

[<CompiledName "GetSubArray">]
let sub (array : FlatList<'T>) startIndex count =
    checkNotDefault (nameof array) array

    if startIndex < 0 then
        Raise.invalidArgInputMustBeNonNegative (nameof startIndex) startIndex

    if count < 0 then
        Raise.invalidArgInputMustBeNonNegative (nameof count) count

    // Array.sub compares the sum of the start index and the count with the length, which can overflow; the difference
    // cannot, because the start index is not negative
    if count > array.Length - startIndex then
        Raise.invalidArgOutOfRange (nameof count) count "array.Length" array.Length

    array.Slice (startIndex, count)

[<CompiledName "Take">]
let take count (array : FlatList<'T>) =
    checkNotDefault (nameof array) array

    if count < 0 then
        Raise.invalidArgInputMustBeNonNegative (nameof count) count

    if count = 0 then
        empty
    else
        if count > array.Length then
            Raise.notEnoughElements ()

        array.Slice (0, count)

[<CompiledName "TakeLast">]
let takeLast count (array : FlatList<'T>) =
    checkNotDefault (nameof array) array

    if count < 0 then
        Raise.invalidArgInputMustBeNonNegative (nameof count) count

    if count = 0 then
        empty
    else
        if count > array.Length then
            Raise.notEnoughElements ()

        array.Slice (array.Length - count, count)

[<CompiledName "TakeWhile">]
let takeWhile predicate (array : FlatList<'T>) =
    let source = unwrapArray (nameof array) array
    let mutable count = 0

    while count < source.Length && predicate source[count] do
        count <- count + 1

    array.Slice (0, count)

[<CompiledName "Truncate">]
let truncate count (array : FlatList<'T>) =
    checkNotDefault (nameof array) array

    if count <= 0 then
        empty
    else
        array.Slice (0, Operators.min count array.Length)

// ---- Sorting ----

[<CompiledName "Sort">]
let sort (array : FlatList<'T>) = Array.sort (unwrapArray (nameof array) array) |> wrapArray

[<CompiledName "SortBy">]
let sortBy (projection : 'T -> 'Key) (array : FlatList<'T>) =
    Array.sortBy projection (unwrapArray (nameof array) array)
    |> wrapArray

// Array.sortByDescending and Array.sortDescending are inline, so that the comparison is compiled for the element type of the
// caller. In a function that is not inline it is the generic comparison, which boxes both elements of every comparison of a
// value type.
[<CompiledName "SortByDescending">]
let inline sortByDescending
    ([<InlineIfLambda>] projection : 'T -> 'Key)
    (array : FlatList<'T>)
    : FlatList<'T> when 'Key : comparison =
    Sorting.sortByDescending projection (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "SortDescending">]
let inline sortDescending (array : FlatList<'T>) : FlatList<'T> when 'T : comparison =
    Sorting.sortDescending (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "SortRange">]
let sortRange index count (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.Sort (index, count, DefaultComparer<'T>.Instance)

[<CompiledName "SortRangeWith">]
let sortRangeWith (comparison : 'T -> 'T -> int) index count (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.Sort (index, count, Comparer<'T>.Create(Comparison<'T> comparison))

[<CompiledName "SortRangeWithComparer">]
let sortRangeWithComparer (comparer : IComparer<'T>) index count (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.Sort (index, count, comparer)

[<CompiledName "SortWith">]
let sortWith comparer (array : FlatList<'T>) =
    Array.sortWith comparer (unwrapArray (nameof array) array)
    |> wrapArray

[<CompiledName "SortWithComparer">]
let sortWithComparer (comparer : IComparer<'T>) (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.Sort comparer

// ---- Random ----

[<CompiledName "RandomChoice">]
let randomChoice (source : FlatList<'T>) = Array.randomChoice (unwrapArray (nameof source) source)

[<CompiledName "RandomChoiceBy">]
let randomChoiceBy randomizer (source : FlatList<'T>) = Array.randomChoiceBy randomizer (unwrapArray (nameof source) source)

[<CompiledName "RandomChoiceWith">]
let randomChoiceWith (random : Random) (source : FlatList<'T>) =
    Array.randomChoiceWith random (unwrapArray (nameof source) source)

[<CompiledName "RandomChoices">]
let randomChoices count (source : FlatList<'T>) =
    Array.randomChoices count (unwrapArray (nameof source) source)
    |> wrapArray

[<CompiledName "RandomChoicesBy">]
let randomChoicesBy randomizer count (source : FlatList<'T>) =
    Array.randomChoicesBy randomizer count (unwrapArray (nameof source) source)
    |> wrapArray

[<CompiledName "RandomChoicesWith">]
let randomChoicesWith (random : Random) count (source : FlatList<'T>) =
    Array.randomChoicesWith random count (unwrapArray (nameof source) source)
    |> wrapArray

[<CompiledName "RandomSample">]
let randomSample count (source : FlatList<'T>) =
    Array.randomSample count (unwrapArray (nameof source) source)
    |> wrapArray

[<CompiledName "RandomSampleBy">]
let randomSampleBy randomizer count (source : FlatList<'T>) =
    Array.randomSampleBy randomizer count (unwrapArray (nameof source) source)
    |> wrapArray

[<CompiledName "RandomSampleWith">]
let randomSampleWith (random : Random) count (source : FlatList<'T>) =
    Array.randomSampleWith random count (unwrapArray (nameof source) source)
    |> wrapArray

[<CompiledName "RandomShuffle">]
let randomShuffle (source : FlatList<'T>) =
    Array.randomShuffle (unwrapArray (nameof source) source)
    |> wrapArray

[<CompiledName "RandomShuffleBy">]
let randomShuffleBy randomizer (source : FlatList<'T>) =
    Array.randomShuffleBy randomizer (unwrapArray (nameof source) source)
    |> wrapArray

[<CompiledName "RandomShuffleWith">]
let randomShuffleWith (random : Random) (source : FlatList<'T>) =
    Array.randomShuffleWith random (unwrapArray (nameof source) source)
    |> wrapArray

// ---- Conversion ----

[<CompiledName "AsMemory">]
let asMemory (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.AsMemory ()

[<CompiledName "AsSpan">]
let asSpan (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.AsSpan ()

[<CompiledName "CopyTo">]
let blit (source : FlatList<'T>) sourceIndex (target : 'T array) targetIndex count =
    let items = unwrapArray (nameof source) source
    // Array.blit reports a null target under the name of the BCL, destinationArray; the name is the parameter's here
    checkNotNull (nameof target) target
    Array.blit items sourceIndex target targetIndex count

[<CompiledName "ToArray">]
let toArray (array : FlatList<'T>) = Array.copy (unwrapArray (nameof array) array)

[<CompiledName "ToList">]
let toList (array : FlatList<'T>) = Array.toList (unwrapArray (nameof array) array)

[<CompiledName "ToSeq">]
let toSeq (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array :> seq<'T>

// ---- Type-specific ----

[<CompiledName "Clear">]
let clear (array : FlatList<'T>) =
    checkNotDefault (nameof array) array
    array.Clear ()

[<CompiledName "IsDefault">]
let isDefault (array : FlatList<'T>) = array.IsDefault

[<CompiledName "IsDefaultOrEmpty">]
let isDefaultOrEmpty (array : FlatList<'T>) = array.IsDefaultOrEmpty

// Most functions unwrap the underlying array without a copy, call the Array.Parallel function, and wrap its fresh result
// without a copy, so that they have the semantics and the exceptions of Array.Parallel. Where the
// Array.Parallel function takes or returns options or builds a tuple per element or per group (choose, tryFind,
// tryFindIndex, tryPick, zip, groupBy), an algorithm of ParallelArrays with value options and struct tuples runs instead.
// Array.Parallel sorts a copy of its input, so the shared array is never changed.
[<RequireQualifiedAccess>]
module Parallel =

    // ---- Creation ----

    [<CompiledName "Initialize">]
    let init count (initializer : int -> 'T) = Array.Parallel.init count initializer |> wrapArray

    // ---- Search ----

    [<CompiledName "Exists">]
    let exists predicate (array : FlatList<'T>) = Array.Parallel.exists predicate (unwrapArray (nameof array) array)

    [<CompiledName "ForAll">]
    let forall predicate (array : FlatList<'T>) = Array.Parallel.forall predicate (unwrapArray (nameof array) array)

    [<CompiledName "TryFind">]
    let tryFind predicate (array : FlatList<'T>) =
        let source = unwrapArray (nameof array) array

        match ParallelArrays.tryFindIndex predicate source with
        | ValueSome index -> ValueSome source[index]
        | ValueNone -> ValueNone

    [<CompiledName "TryFindIndex">]
    let tryFindIndex predicate (array : FlatList<'T>) = ParallelArrays.tryFindIndex predicate (unwrapArray (nameof array) array)

    [<CompiledName "TryPick">]
    let tryPick (chooser : 'T -> 'U voption) (array : FlatList<'T>) =
        ParallelArrays.tryPick chooser (unwrapArray (nameof array) array)

    // ---- Transformation ----

    [<CompiledName "Choose">]
    let choose (chooser : 'T -> 'U voption) (array : FlatList<'T>) =
        ParallelArrays.choose chooser (unwrapArray (nameof array) array)
        |> wrapArray

    [<CompiledName "Collect">]
    let collect (mapping : 'T -> FlatList<'U>) (array : FlatList<'T>) =
        // As in Array.Parallel.collect, the mapping runs in parallel, and the results are copied in their order into one
        // array of their total length. Array.Parallel.collect dereferences a null result; a default flat list from the
        // mapping throws ArgumentNullException instead, as in the sequential collect.
        joinFlatLists (nameof mapping) (Array.Parallel.map mapping (unwrapArray (nameof array) array))

    [<CompiledName "Filter">]
    let filter predicate (array : FlatList<'T>) =
        Array.Parallel.filter predicate (unwrapArray (nameof array) array)
        |> wrapArray

    [<CompiledName "Map">]
    let map (mapping : 'T -> 'U) (array : FlatList<'T>) =
        Array.Parallel.map mapping (unwrapArray (nameof array) array)
        |> wrapArray

    [<CompiledName "MapIndexed">]
    let mapi (mapping : int -> 'T -> 'U) (array : FlatList<'T>) =
        Array.Parallel.mapi mapping (unwrapArray (nameof array) array)
        |> wrapArray

    [<CompiledName "Zip">]
    let zip (array1 : FlatList<'T1>) (array2 : FlatList<'T2>) =
        let source1 = unwrapArray (nameof array1) array1
        let source2 = unwrapArray (nameof array2) array2
        ArrayChecks.sameLengths (nameof array1) source1 (nameof array2) source2
        ParallelArrays.zip structPair source1 source2 |> wrapArray

    // ---- Folding ----

    // The inline functions can use public members only, so they check and unwrap the array themselves
    [<CompiledName "Average">]
    let inline average (array : FlatList<'T>) : 'T =
        if array.IsDefault then
            nullArg (nameof array)

        Array.Parallel.average (
            ImmutableCollectionsMarshal.AsArray array
            |> Unchecked.nonNull
        )

    [<CompiledName "AverageBy">]
    let inline averageBy ([<InlineIfLambda>] projection : 'T -> 'U) (array : FlatList<'T>) : 'U =
        if array.IsDefault then
            nullArg (nameof array)

        Array.Parallel.averageBy
            projection
            (ImmutableCollectionsMarshal.AsArray array
             |> Unchecked.nonNull)

    [<CompiledName "Iterate">]
    let iter action (array : FlatList<'T>) = Array.Parallel.iter action (unwrapArray (nameof array) array)

    [<CompiledName "IterateIndexed">]
    let iteri action (array : FlatList<'T>) = Array.Parallel.iteri action (unwrapArray (nameof array) array)

    // Inline, as Array.Parallel.max is: the comparison is compiled for the element type of the caller. Inside a function
    // that is not inline it is the generic comparison, which boxes both elements of every comparison of a value type.
    [<CompiledName "Max">]
    let inline max (array : FlatList<'T>) : 'T when 'T : comparison = Array.Parallel.max (unwrapArray (nameof array) array)

    [<CompiledName "MaxBy">]
    let inline maxBy ([<InlineIfLambda>] projection : 'T -> 'U) (array : FlatList<'T>) : 'T when 'U : comparison =
        Array.Parallel.maxBy projection (unwrapArray (nameof array) array)

    [<CompiledName "Min">]
    let inline min (array : FlatList<'T>) : 'T when 'T : comparison = Array.Parallel.min (unwrapArray (nameof array) array)

    [<CompiledName "MinBy">]
    let inline minBy ([<InlineIfLambda>] projection : 'T -> 'U) (array : FlatList<'T>) : 'T when 'U : comparison =
        Array.Parallel.minBy projection (unwrapArray (nameof array) array)

    [<CompiledName "Reduce">]
    let reduce reduction (array : FlatList<'T>) = Array.Parallel.reduce reduction (unwrapArray (nameof array) array)

    [<CompiledName "ReduceBy">]
    let reduceBy (projection : 'T -> 'U) reduction (array : FlatList<'T>) =
        Array.Parallel.reduceBy projection reduction (unwrapArray (nameof array) array)

    // Array.Parallel.sum dereferences a null array without a check; a default flat list throws ArgumentNullException,
    // which its documentation promises
    [<CompiledName "Sum">]
    let inline sum (array : FlatList<'T>) : 'T =
        if array.IsDefault then
            nullArg (nameof array)

        Array.Parallel.sum (
            ImmutableCollectionsMarshal.AsArray array
            |> Unchecked.nonNull
        )

    [<CompiledName "SumBy">]
    let inline sumBy ([<InlineIfLambda>] projection : 'T -> 'U) (array : FlatList<'T>) : 'U =
        if array.IsDefault then
            nullArg (nameof array)

        Array.Parallel.sumBy
            projection
            (ImmutableCollectionsMarshal.AsArray array
             |> Unchecked.nonNull)

    // ---- Partitioning and grouping ----

    [<CompiledName "GroupBy">]
    let groupBy (projection : 'T -> 'Key) (array : FlatList<'T>) =
        ParallelArrays.groupBy (fun key items -> struct (key, wrapArray items)) projection (unwrapArray (nameof array) array)
        |> wrapArray

    [<CompiledName "Partition">]
    let partition predicate (array : FlatList<'T>) =
        let accepted, rejected = Array.Parallel.partition predicate (unwrapArray (nameof array) array)
        struct (wrapArray accepted, wrapArray rejected)

    [<CompiledName "PartitionWith">]
    let partitionWith (partitioner : 'T -> Choice<'T1, 'T2>) (array : FlatList<'T>) =
        let first, second = Array.Parallel.partitionWith partitioner (unwrapArray (nameof array) array)
        struct (wrapArray first, wrapArray second)

    // ---- Sorting ----

    [<CompiledName "Sort">]
    let sort (array : FlatList<'T>) =
        Array.Parallel.sort (unwrapArray (nameof array) array)
        |> wrapArray

    [<CompiledName "SortBy">]
    let sortBy (projection : 'T -> 'Key) (array : FlatList<'T>) =
        Array.Parallel.sortBy projection (unwrapArray (nameof array) array)
        |> wrapArray

    [<CompiledName "SortByDescending">]
    let sortByDescending (projection : 'T -> 'Key) (array : FlatList<'T>) =
        Array.Parallel.sortByDescending projection (unwrapArray (nameof array) array)
        |> wrapArray

    [<CompiledName "SortDescending">]
    let sortDescending (array : FlatList<'T>) =
        Array.Parallel.sortDescending (unwrapArray (nameof array) array)
        |> wrapArray

    [<CompiledName "SortWith">]
    let sortWith comparer (array : FlatList<'T>) =
        Array.Parallel.sortWith comparer (unwrapArray (nameof array) array)
        |> wrapArray
