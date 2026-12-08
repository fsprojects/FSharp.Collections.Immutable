namespace FSharp.Collections.Immutable.Tests

open System
open System.Collections.Generic
open System.Runtime.InteropServices
open FSharp.Collections.Immutable
open Microsoft.VisualStudio.TestTools.UnitTesting

/// A comparer that is not one of the .NET libraries, which finds strings equal when they differ in case and finds null
/// equal to "x". A dictionary cannot find the elements that such a comparer finds equal, so that the removal of values has
/// to search for each of them, whatever the number of the values.
type internal NullAsXComparer () =

    static member Normalize (value : string | null) =
        match value with
        | null -> "x"
        | text -> text

    interface IEqualityComparer<string | null> with

        member _.Equals (left, right) =
            String.Equals (NullAsXComparer.Normalize left, NullAsXComparer.Normalize right, StringComparison.OrdinalIgnoreCase)

        member _.GetHashCode value = StringComparer.OrdinalIgnoreCase.GetHashCode (NullAsXComparer.Normalize value)

/// <summary>
/// A comparer that derives from <see cref="T:System.StringComparer"/>, as the code of any assembly may, and finds equal
/// what the given comparer finds equal.
/// </summary>
type internal DerivedStringComparer (comparer : IEqualityComparer<string | null>) =
    inherit StringComparer ()

    override _.Compare (_ : string | null, _ : string | null) : int = raise (NotSupportedException ())
    override _.Equals (left, right) = comparer.Equals (left, right)
    override _.GetHashCode value = comparer.GetHashCode value

/// <summary>
/// An element that counts the calls of its <see cref="M:System.Object.GetHashCode"/>, which only the removal that counts
/// the values makes: the search of the BCL asks <see cref="M:System.Object.Equals(System.Object)"/>. The counter belongs
/// to one test, so that the tests do not count each other's calls.
/// </summary>
[<Sealed>]
type internal HashProbe (value : int, hashes : int ref) =

    member _.Value = value

    override _.Equals (other : obj | null) =
        match other with
        | :? HashProbe as probe -> probe.Value = value
        | _ -> false

    override _.GetHashCode () =
        hashes.Value <- hashes.Value + 1
        value

    override _.ToString () = string value

/// An element whose identifier changes, and which finds itself equal to every element with the same identifier.
[<Sealed>]
type internal MutableItem (id : int) =

    member val Id = id with get, set

    override this.Equals (other : obj | null) =
        match other with
        | :? MutableItem as item -> item.Id = this.Id
        | _ -> false

    override this.GetHashCode () = this.Id

    override this.ToString () = string this.Id

/// A comparer by identifier of the elements that change it, which is not one of the .NET libraries.
type internal MutableItemComparer () =

    interface IEqualityComparer<MutableItem> with

        member _.Equals (left, right) =
            match left, right with
            | null, null -> true
            | null, _
            | _, null -> false
            | left, right -> left.Id = right.Id

        member _.GetHashCode item = item.Id

/// <summary>
/// A collection that has a count and is neither a list nor an array nor an
/// <see cref="T:System.Collections.Generic.ICollection`1"/>.
/// </summary>
type internal ReadOnlyOnly<'T> (items : 'T array) =

    interface IReadOnlyCollection<'T> with
        member _.Count = items.Length

    interface IEnumerable<'T> with
        member _.GetEnumerator () : IEnumerator<'T> = (items :> seq<'T>).GetEnumerator()

    interface System.Collections.IEnumerable with
        member _.GetEnumerator () : System.Collections.IEnumerator = items.GetEnumerator ()

/// <summary>
/// A collection that is an <see cref="T:System.Collections.Generic.ICollection`1"/> and not an
/// <see cref="T:System.Collections.Generic.IReadOnlyCollection`1"/>.
/// </summary>
type internal CollectionOnly<'T> (items : 'T array) =

    interface ICollection<'T> with
        member _.Count = items.Length
        member _.IsReadOnly = true
        member _.Add _ = raise (NotSupportedException ())
        member _.Clear () = raise (NotSupportedException ())
        member _.Contains _ = raise (NotSupportedException ())
        member _.CopyTo (array, arrayIndex) = Array.Copy (items, 0, array, arrayIndex, items.Length)
        member _.Remove _ = raise (NotSupportedException ())

    interface IEnumerable<'T> with
        member _.GetEnumerator () : IEnumerator<'T> = (items :> seq<'T>).GetEnumerator()

    interface System.Collections.IEnumerable with
        member _.GetEnumerator () : System.Collections.IEnumerator = items.GetEnumerator ()

/// <summary>
/// A collection that knows how many values it has, as both an <see cref="T:System.Collections.Generic.ICollection`1"/> and
/// an <see cref="T:System.Collections.Generic.IReadOnlyCollection`1"/> do, and yields one object for all of them, with a
/// new identifier for each.
/// </summary>
type internal ReusingCollection (count : int) =

    let reused = MutableItem 0

    let items = seq {
        for id in 0 .. count - 1 do
            reused.Id <- id
            yield reused
    }

    interface ICollection<MutableItem> with

        member _.Count = count
        member _.IsReadOnly = true
        member _.Add _ = raise (NotSupportedException ())
        member _.Clear () = raise (NotSupportedException ())
        member _.Contains _ = raise (NotSupportedException ())

        member _.CopyTo (array, arrayIndex) =
            items
            |> Seq.iteri (fun index item -> array[arrayIndex + index] <- item)

        member _.Remove _ = raise (NotSupportedException ())

    interface IReadOnlyCollection<MutableItem> with
        member _.Count = count

    interface IEnumerable<MutableItem> with
        member _.GetEnumerator () : IEnumerator<MutableItem> = items.GetEnumerator ()

    interface System.Collections.IEnumerable with
        member _.GetEnumerator () : System.Collections.IEnumerator = items.GetEnumerator ()

/// <summary>
/// A <see cref="T:System.Collections.Generic.List`1"/> of a derived class, which could implement the enumeration again.
/// </summary>
type internal DerivedResizeArray<'T> (items : 'T seq) =
    inherit System.Collections.Generic.List<'T> (items)

/// <summary>
/// A <see cref="T:System.Collections.Generic.HashSet`1"/> of a derived class, which could implement the enumeration
/// again.
/// </summary>
type internal DerivedHashSet<'T> (items : 'T seq) =
    inherit System.Collections.Generic.HashSet<'T> (items)

/// A collection that reports a count and yields another number of elements, as a collection that another thread changes
/// while it is read does. It is only a collection of a known count: it is not an ICollection, so that a function that
/// copies a collection with CopyTo does not take it.
type internal MisreportingCollection (count : int, items : int array) =
    interface IReadOnlyCollection<int> with
        member _.Count = count
        member _.GetEnumerator () : IEnumerator<int> = (items :> seq<int>).GetEnumerator()
        member _.GetEnumerator () : Collections.IEnumerator = items.GetEnumerator ()

/// The behaviour of `FlatList` that the shared contracts do not cover: default values, shared storage and the extras.
[<TestClass; FlatListTestCategory>]
type FlatListTests () =

    static let defaultArray = Unchecked.defaultof<FlatList<int>>

    static let nullArray = Unchecked.defaultof<int array>

    /// The array under a flat list, to tell whether two flat lists share their storage.
    static let underlying (array : FlatList<'T>) = ImmutableCollectionsMarshal.AsArray array

    /// The elements that remain when one element is removed for each of the values, which is what removing values means
    /// for any equality: the first element that equals the value and that no earlier value has removed.
    static let removeEach (equal : 'T -> 'T -> bool) (items : 'T array) (input : 'T array) =
        Array.fold (fun elements item -> FlatListOracles.removeFirst equal item elements) input items

    /// The bytes that a removal of the values allocates: the least of five calls after a first one, which compiles what
    /// they run. One call is not enough to measure, because a call may allocate some kilobytes once.
    static let allocatedByRemoval (remove : seq<'T> -> FlatList<'T> -> FlatList<'T>) (items : 'T array) (input : 'T array) =
        let source = FlatList.ofArray input
        remove items source |> ignore

        Seq.init
            5
            (fun _ ->
                let before = GC.GetAllocatedBytesForCurrentThread ()
                remove items source |> ignore
                GC.GetAllocatedBytesForCurrentThread () - before
            )
        |> Seq.min

    /// Asserts that the removal counted the values or searched for them, by the number of the hash codes that it asked for.
    static let assertCounted (counted : bool) (hashes : int) (message : string) =
        if counted then
            Assert.IsPositive (hashes, message)
        else
            Assert.AreEqual (0, hashes, message)

    /// The string comparers of the .NET libraries, by name, each with the equality that it stands for, which the oracle of
    /// the test uses.
    static let stringComparers : Map<string, IEqualityComparer<string | null> * (string | null -> string | null -> bool)> =
        Map.ofArray [|
            "ordinal", (StringComparer.Ordinal, (fun a b -> String.Equals (a, b, StringComparison.Ordinal)))
            "ignore case",
            (StringComparer.OrdinalIgnoreCase, (fun a b -> String.Equals (a, b, StringComparison.OrdinalIgnoreCase)))
            "invariant ignore case",
            (StringComparer.InvariantCultureIgnoreCase,
             (fun a b -> String.Equals (a, b, StringComparison.InvariantCultureIgnoreCase)))
        |]


    /// Maps the parameter names of the Array oracles to the ones of the flat list functions that name a sequence of
    /// values: Array.insertManyAt names its values source, as Seq.toArray does, where the flat list function names them values.
    static let valuesParamName (name : string) =
        match name with
        | "source" -> "values"
        | other -> other


    /// The functions that mirror an Array function, by name, with that function on a null array and the function on a
    /// default flat list. The rows of the test are the names: a function has no readable name in a row.
    static let arrayRejections =
        [|
            struct (nameof FlatList.allPairs,
                    (fun () -> Array.allPairs nullArray [| 1 |] |> ignore),
                    (fun () ->
                        FlatList.allPairs defaultArray (FlatList.singleton 1)
                        |> ignore
                    ))
            struct (nameof FlatList.append,
                    (fun () -> Array.append [| 1 |] nullArray |> ignore),
                    (fun () ->
                        FlatList.append (FlatList.singleton 1) defaultArray
                        |> ignore
                    ))
            struct (nameof FlatList.average,
                    (fun () -> Array.average (Unchecked.defaultof<float array>) |> ignore),
                    (fun () ->
                        FlatList.average (Unchecked.defaultof<FlatList<float>>)
                        |> ignore
                    ))
            struct (nameof FlatList.choose,
                    (fun () -> Array.choose Some nullArray |> ignore),
                    (fun () -> FlatList.choose ValueSome defaultArray |> ignore))
            struct (nameof FlatList.chunkBySize,
                    (fun () -> Array.chunkBySize 2 nullArray |> ignore),
                    (fun () -> FlatList.chunkBySize 2 defaultArray |> ignore))
            struct (nameof FlatList.contains,
                    (fun () -> Array.contains 1 nullArray |> ignore),
                    (fun () -> FlatList.contains 1 defaultArray |> ignore))
            struct (nameof FlatList.countBy,
                    (fun () -> Array.countBy id nullArray |> ignore),
                    (fun () -> FlatList.countBy id defaultArray |> ignore))
            struct (nameof FlatList.distinct,
                    (fun () -> Array.distinct nullArray |> ignore),
                    (fun () -> FlatList.distinct defaultArray |> ignore))
            struct (nameof FlatList.exactlyOne,
                    (fun () -> Array.exactlyOne nullArray |> ignore),
                    (fun () -> FlatList.exactlyOne defaultArray |> ignore))
            struct (nameof FlatList.except,
                    (fun () -> Array.except [ 1 ] nullArray |> ignore),
                    (fun () -> FlatList.except [ 1 ] defaultArray |> ignore))
            struct (nameof FlatList.exists,
                    (fun () -> Array.exists ((=) 1) nullArray |> ignore),
                    (fun () -> FlatList.exists ((=) 1) defaultArray |> ignore))
            struct (nameof FlatList.filter,
                    (fun () -> Array.filter ((=) 1) nullArray |> ignore),
                    (fun () -> FlatList.filter ((=) 1) defaultArray |> ignore))
            struct (nameof FlatList.fold,
                    (fun () -> Array.fold (+) 0 nullArray |> ignore),
                    (fun () -> FlatList.fold (+) 0 defaultArray |> ignore))
            struct (nameof FlatList.groupBy,
                    (fun () -> Array.groupBy id nullArray |> ignore),
                    (fun () -> FlatList.groupBy id defaultArray |> ignore))
            struct (nameof FlatList.head,
                    (fun () -> Array.head nullArray |> ignore),
                    (fun () -> FlatList.head defaultArray |> ignore))
            struct (nameof FlatList.indexed,
                    (fun () -> Array.indexed nullArray |> ignore),
                    (fun () -> FlatList.indexed defaultArray |> ignore))
            struct (nameof FlatList.insertAt,
                    (fun () -> Array.insertAt 0 1 nullArray |> ignore),
                    (fun () -> FlatList.insertAt 0 1 defaultArray |> ignore))
            struct (nameof FlatList.isEmpty,
                    (fun () -> Array.isEmpty nullArray |> ignore),
                    (fun () -> FlatList.isEmpty defaultArray |> ignore))
            struct (nameof FlatList.iter, (fun () -> Array.iter ignore nullArray), (fun () -> FlatList.iter ignore defaultArray))
            struct (nameof FlatList.map,
                    (fun () -> Array.map id nullArray |> ignore),
                    (fun () -> FlatList.map id defaultArray |> ignore))
            struct (nameof FlatList.mapFold,
                    (fun () -> Array.mapFold (fun s x -> x, s) 0 nullArray |> ignore),
                    (fun () ->
                        FlatList.mapFold (fun s x -> struct (x, s)) 0 defaultArray
                        |> ignore
                    ))
            struct (nameof FlatList.max,
                    (fun () -> Array.max nullArray |> ignore),
                    (fun () -> FlatList.max defaultArray |> ignore))
            struct (nameof FlatList.pairwise,
                    (fun () -> Array.pairwise nullArray |> ignore),
                    (fun () -> FlatList.pairwise defaultArray |> ignore))
            struct (nameof FlatList.partition,
                    (fun () -> Array.partition ((=) 1) nullArray |> ignore),
                    (fun () -> FlatList.partition ((=) 1) defaultArray |> ignore))
            struct (nameof FlatList.pick,
                    (fun () -> Array.pick Some nullArray |> ignore),
                    (fun () -> FlatList.pick ValueSome defaultArray |> ignore))
            struct (nameof FlatList.randomChoice,
                    (fun () -> Array.randomChoice nullArray |> ignore),
                    (fun () -> FlatList.randomChoice defaultArray |> ignore))
            struct (nameof FlatList.rev,
                    (fun () -> Array.rev nullArray |> ignore),
                    (fun () -> FlatList.rev defaultArray |> ignore))
            struct (nameof FlatList.skip,
                    (fun () -> Array.skip 0 nullArray |> ignore),
                    (fun () -> FlatList.skip 0 defaultArray |> ignore))
            struct (nameof FlatList.sort,
                    (fun () -> Array.sort nullArray |> ignore),
                    (fun () -> FlatList.sort defaultArray |> ignore))
            struct (nameof FlatList.splitAt,
                    (fun () -> Array.splitAt 0 nullArray |> ignore),
                    (fun () -> FlatList.splitAt 0 defaultArray |> ignore))
            struct (nameof FlatList.sum,
                    (fun () -> Array.sum nullArray |> ignore),
                    (fun () -> FlatList.sum defaultArray |> ignore))
            struct (nameof FlatList.tail,
                    (fun () -> Array.tail nullArray |> ignore),
                    (fun () -> FlatList.tail defaultArray |> ignore))
            struct (nameof FlatList.take,
                    (fun () -> Array.take 0 nullArray |> ignore),
                    (fun () -> FlatList.take 0 defaultArray |> ignore))
            struct (nameof FlatList.toList,
                    (fun () -> Array.toList nullArray |> ignore),
                    (fun () -> FlatList.toList defaultArray |> ignore))
            struct (nameof FlatList.tryFind,
                    (fun () -> Array.tryFind ((=) 1) nullArray |> ignore),
                    (fun () -> FlatList.tryFind ((=) 1) defaultArray |> ignore))
            struct (nameof FlatList.tryHead,
                    (fun () -> Array.tryHead nullArray |> ignore),
                    (fun () -> FlatList.tryHead defaultArray |> ignore))
            struct (nameof FlatList.unzip,
                    (fun () ->
                        Array.unzip (Unchecked.defaultof<(int * int) array>)
                        |> ignore
                    ),
                    (fun () ->
                        FlatList.unzip (Unchecked.defaultof<FlatList<struct (int * int)>>)
                        |> ignore
                    ))
            struct (nameof FlatList.windowed,
                    (fun () -> Array.windowed 2 nullArray |> ignore),
                    (fun () -> FlatList.windowed 2 defaultArray |> ignore))
            struct (nameof FlatList.zip,
                    (fun () -> Array.zip [| 1 |] nullArray |> ignore),
                    (fun () -> FlatList.zip (FlatList.singleton 1) defaultArray |> ignore))
        |]
        |> Array.map (fun struct (name, oracle, actual) -> name, struct (oracle, actual))
        |> Map.ofArray

    /// The functions without an Array counterpart, by name, with the parameter that names the default flat list that they
    /// reject and the function on a default flat list.
    static let otherRejections =
        [|
            struct (nameof FlatList.add, "array", (fun () -> FlatList.add 1 defaultArray |> ignore))
            struct (nameof FlatList.asMemory, "array", (fun () -> FlatList.asMemory defaultArray |> ignore))
            struct (nameof FlatList.binarySearch, "array", (fun () -> FlatList.binarySearch 1 defaultArray |> ignore))
            // The default flat list is checked before the range, which would be rejected as well
            struct (nameof FlatList.binarySearchRange,
                    "array",
                    (fun () -> FlatList.binarySearchRange -1 -1 1 defaultArray |> ignore))
            struct (nameof FlatList.binarySearchRangeWithComparer,
                    "array",
                    (fun () ->
                        FlatList.binarySearchRangeWithComparer Comparer<int>.Default -1 -1 1 defaultArray
                        |> ignore
                    ))
            struct (nameof FlatList.binarySearchWithComparer,
                    "array",
                    (fun () ->
                        FlatList.binarySearchWithComparer Comparer<int>.Default 1 defaultArray
                        |> ignore
                    ))
            struct (nameof FlatList.clear, "array", (fun () -> FlatList.clear defaultArray |> ignore))
            struct (nameof FlatList.blit, "source", (fun () -> FlatList.blit defaultArray 0 [| 0 |] 0 0))
            // Array.concat dereferences a null element array without a check; a default element is a default flat list
            struct (nameof FlatList.concat, "arrays", (fun () -> FlatList.concat [ defaultArray ] |> ignore))
            struct (nameof FlatList.transpose, "arrays", (fun () -> FlatList.transpose [ defaultArray ] |> ignore))
            // Array.collect dereferences a null result of the mapping; a default result is rejected as in concat
            struct (nameof FlatList.collect,
                    "mapping",
                    (fun () ->
                        FlatList.collect (fun _ -> defaultArray) (FlatList.singleton 1)
                        |> ignore
                    ))
            // A default flat list passed as a sequence is still a default flat list
            struct (nameof FlatList.ofSeq, "source", (fun () -> FlatList.ofSeq (defaultArray :> seq<int>) |> ignore))
            struct (nameof FlatList.indexOf, "array", (fun () -> FlatList.indexOf 1 defaultArray |> ignore))
            struct (nameof FlatList.indexOfRange, "array", (fun () -> FlatList.indexOfRange -1 -1 1 defaultArray |> ignore))
            struct (nameof FlatList.indexOfRangeWith,
                    "array",
                    (fun () ->
                        FlatList.indexOfRangeWith EqualityComparer<int>.Default -1 -1 1 defaultArray
                        |> ignore
                    ))
            struct (nameof FlatList.indexOfWith,
                    "array",
                    (fun () ->
                        FlatList.indexOfWith EqualityComparer<int>.Default 1 defaultArray
                        |> ignore
                    ))
            struct (nameof FlatList.lastIndexOf, "array", (fun () -> FlatList.lastIndexOf 1 defaultArray |> ignore))
            struct (nameof FlatList.lastIndexOfRange,
                    "array",
                    (fun () -> FlatList.lastIndexOfRange -1 -1 1 defaultArray |> ignore))
            struct (nameof FlatList.lastIndexOfRangeWith,
                    "array",
                    (fun () ->
                        FlatList.lastIndexOfRangeWith EqualityComparer<int>.Default -1 -1 1 defaultArray
                        |> ignore
                    ))
            struct (nameof FlatList.lastIndexOfWith,
                    "array",
                    (fun () ->
                        FlatList.lastIndexOfWith EqualityComparer<int>.Default 1 defaultArray
                        |> ignore
                    ))
            struct (nameof FlatList.length, "array", (fun () -> FlatList.length defaultArray |> ignore))
            struct (nameof FlatList.remove, "source", (fun () -> FlatList.remove 1 defaultArray |> ignore))
            struct (nameof FlatList.removeMany, "source", (fun () -> FlatList.removeMany [| 1 |] defaultArray |> ignore))
            struct (nameof FlatList.removeManyWith,
                    "source",
                    (fun () ->
                        FlatList.removeManyWith EqualityComparer<int>.Default [| 1 |] defaultArray
                        |> ignore
                    ))
            struct (nameof FlatList.removeWith,
                    "source",
                    (fun () ->
                        FlatList.removeWith EqualityComparer<int>.Default 1 defaultArray
                        |> ignore
                    ))
            struct (nameof FlatList.replace, "array", (fun () -> FlatList.replace 1 2 defaultArray |> ignore))
            struct (nameof FlatList.replaceWith,
                    "array",
                    (fun () ->
                        FlatList.replaceWith EqualityComparer<int>.Default 1 2 defaultArray
                        |> ignore
                    ))
            struct (nameof FlatList.skipLast, "array", (fun () -> FlatList.skipLast 0 defaultArray |> ignore))
            struct (nameof FlatList.sortRange, "array", (fun () -> FlatList.sortRange 0 0 defaultArray |> ignore))
            struct (nameof FlatList.sortRangeWith, "array", (fun () -> FlatList.sortRangeWith compare 0 0 defaultArray |> ignore))
            struct (nameof FlatList.sortRangeWithComparer,
                    "array",
                    (fun () ->
                        FlatList.sortRangeWithComparer Comparer<int>.Default 0 0 defaultArray
                        |> ignore
                    ))
            struct (nameof FlatList.sortWithComparer,
                    "array",
                    (fun () ->
                        FlatList.sortWithComparer Comparer<int>.Default defaultArray
                        |> ignore
                    ))
            struct (nameof FlatList.takeLast, "array", (fun () -> FlatList.takeLast 0 defaultArray |> ignore))
            struct (nameof FlatList.toBuilder, "array", (fun () -> FlatList.toBuilder defaultArray |> ignore))
            struct (nameof FlatList.toSeq, "array", (fun () -> FlatList.toSeq defaultArray |> ignore))
            struct (nameof FlatList.tryTail, "array", (fun () -> FlatList.tryTail defaultArray |> ignore))
            struct (nameof FlatList.update, "array", (fun () -> FlatList.update ignore defaultArray |> ignore))
        |]
        |> Array.map (fun struct (name, paramName, actual) -> name, struct (paramName, actual))
        |> Map.ofArray

    /// The functions that take a sequence, by name and by the input that they reject, with the parameter that names the
    /// input and the function on it. A default flat list converts to a sequence without a check and fails when the
    /// sequence is enumerated, so the other inputs are valid and the function would enumerate it.
    static let sequenceRejections =
        let defaultOuter = Unchecked.defaultof<FlatList<FlatList<int>>>
        let nullItems = Unchecked.defaultof<seq<int>>

        // The flat list of strings is a sequence of objects, which a type test for the flat list of objects does not see
        let widenedItems = FlatListOracles.defaultStringsAsObjects
        let objects = FlatList.ofArray [| "a" :> obj |]

        [|
            struct ($"%s{nameof FlatList.concat} (default outer)",
                    "arrays",
                    (fun () -> FlatList.concat (defaultOuter :> seq<_>) |> ignore))
            struct ($"%s{nameof FlatList.transpose} (default outer)",
                    "arrays",
                    (fun () -> FlatList.transpose (defaultOuter :> seq<_>) |> ignore))
            struct ($"%s{nameof FlatList.insertManyAt} (default values)",
                    "values",
                    (fun () ->
                        FlatList.insertManyAt 1 (defaultArray :> seq<_>) (FlatList.ofArray Inputs.Several)
                        |> ignore
                    ))
            // Array.insertManyAt checks the source before the values
            struct ($"%s{nameof FlatList.insertManyAt} (default source and values)",
                    "source",
                    (fun () ->
                        FlatList.insertManyAt 1 (defaultArray :> seq<_>) defaultArray
                        |> ignore
                    ))
            struct ($"%s{nameof FlatList.except} (default items)",
                    "itemsToExclude",
                    (fun () ->
                        FlatList.except (defaultArray :> seq<_>) (FlatList.ofArray Inputs.Several)
                        |> ignore
                    ))
            // Array.except returns an empty input without enumerating the items, but it checks the items for null first
            struct ($"%s{nameof FlatList.except} (default items, empty array)",
                    "itemsToExclude",
                    (fun () ->
                        FlatList.except (defaultArray :> seq<_>) FlatList.empty<int>
                        |> ignore
                    ))
            // Array.except checks the items to exclude before the array
            struct ($"%s{nameof FlatList.except} (default items and array)",
                    "itemsToExclude",
                    (fun () ->
                        FlatList.except (defaultArray :> seq<_>) defaultArray
                        |> ignore
                    ))
            struct ($"%s{nameof FlatList.removeMany} (default items)",
                    "items",
                    (fun () ->
                        FlatList.removeMany (defaultArray :> seq<_>) (FlatList.ofArray Inputs.Several)
                        |> ignore
                    ))
            // ImmutableArray.RemoveRange checks the flat list before the items
            struct ($"%s{nameof FlatList.removeMany} (default source and items)",
                    "source",
                    (fun () ->
                        FlatList.removeMany (defaultArray :> seq<_>) defaultArray
                        |> ignore
                    ))
            struct ($"%s{nameof FlatList.removeMany} (null items)",
                    "items",
                    (fun () ->
                        FlatList.removeMany nullItems (FlatList.ofArray Inputs.Several)
                        |> ignore
                    ))
            struct ($"%s{nameof FlatList.removeManyWith} (default items)",
                    "items",
                    (fun () ->
                        FlatList.removeManyWith
                            EqualityComparer<int>.Default
                            (defaultArray :> seq<_>)
                            (FlatList.ofArray Inputs.Several)
                        |> ignore
                    ))
            struct ($"%s{nameof FlatList.removeManyWith} (default source and items)",
                    "source",
                    (fun () ->
                        FlatList.removeManyWith EqualityComparer<int>.Default (defaultArray :> seq<_>) defaultArray
                        |> ignore
                    ))
            struct ($"%s{nameof FlatList.removeManyWith} (null items)",
                    "items",
                    (fun () ->
                        FlatList.removeManyWith EqualityComparer<int>.Default nullItems (FlatList.ofArray Inputs.Several)
                        |> ignore
                    ))
            struct ($"%s{nameof FlatList.ofSeq} (default flat list of strings as objects)",
                    "source",
                    (fun () -> FlatList.ofSeq widenedItems |> ignore))
            struct ($"%s{nameof FlatList.insertManyAt} (default flat list of strings as objects)",
                    "values",
                    (fun () -> FlatList.insertManyAt 1 widenedItems objects |> ignore))
            struct ($"%s{nameof FlatList.except} (default flat list of strings as objects)",
                    "itemsToExclude",
                    (fun () -> FlatList.except widenedItems objects |> ignore))
            struct ($"%s{nameof FlatList.removeMany} (default flat list of strings as objects)",
                    "items",
                    (fun () -> FlatList.removeMany widenedItems objects |> ignore))
            struct ($"%s{nameof FlatList.removeManyWith} (default flat list of strings as objects)",
                    "items",
                    (fun () ->
                        FlatList.removeManyWith EqualityComparer<obj>.Default widenedItems objects
                        |> ignore
                    ))
        |]
        |> Array.map (fun struct (name, paramName, actual) -> name, struct (paramName, actual))
        |> Map.ofArray

    /// The functions that take a sequence and mirror an Array function, by name, with that function on a null sequence and
    /// the function on a null sequence. The other inputs are valid.
    static let nullSequenceMirrors =
        let nullArrays = Unchecked.defaultof<seq<int array>>
        let nullOuter = Unchecked.defaultof<seq<FlatList<int>>>
        let nullItems = Unchecked.defaultof<seq<int>>

        [|
            struct (nameof FlatList.concat,
                    (fun () -> Array.concat nullArrays |> ignore),
                    (fun () -> FlatList.concat nullOuter |> ignore))
            struct (nameof FlatList.transpose,
                    (fun () -> Array.transpose nullArrays |> ignore),
                    (fun () -> FlatList.transpose nullOuter |> ignore))
            struct (nameof FlatList.except,
                    (fun () -> Array.except nullItems Inputs.Several |> ignore),
                    (fun () ->
                        FlatList.except nullItems (FlatList.ofArray Inputs.Several)
                        |> ignore
                    ))
            struct (nameof FlatList.insertManyAt,
                    (fun () -> Array.insertManyAt 1 nullItems Inputs.Several |> ignore),
                    (fun () ->
                        FlatList.insertManyAt 1 nullItems (FlatList.ofArray Inputs.Several)
                        |> ignore
                    ))
        |]
        |> Array.map (fun struct (name, oracle, actual) -> name, struct (oracle, actual))
        |> Map.ofArray

    /// The functions that sort a range, by name, with the function and the sort of the range in the oracle. The inputs
    /// have no two different elements with the same absolute value, and the comparer of `sortRangeWithComparer` orders by
    /// the absolute value, so the result does not depend on the stability of the sort.
    static let rangeSorts : Map<string, struct ((int -> int -> FlatList<int> -> FlatList<int>) * (int array -> int array))> =
        Map.ofArray [|
            nameof FlatList.sortRange, struct (FlatList.sortRange, Array.sortWith compare)
            nameof FlatList.sortRangeWith,
            struct (FlatList.sortRangeWith FlatListOracles.descending, Array.sortWith FlatListOracles.descending)
            nameof FlatList.sortRangeWithComparer,
            struct (FlatList.sortRangeWithComparer (Comparer<int>.Create(Comparison<int> FlatListOracles.byAbsolute)),
                    Array.sortWith FlatListOracles.byAbsolute)
        |]

    /// The functions that take a range, by name, on the whole range of the input with several elements.
    static let wholeRanges : Map<string, FlatList<int> -> FlatList<int>> =
        Map.ofArray [|
            nameof FlatList.take, FlatList.take 8
            nameof FlatList.takeLast, FlatList.takeLast 8
            nameof FlatList.takeWhile, FlatList.takeWhile (fun _ -> true)
            nameof FlatList.truncate, FlatList.truncate 100
            nameof FlatList.skip, FlatList.skip -1
            nameof FlatList.skipLast, FlatList.skipLast 0
            nameof FlatList.skipWhile, FlatList.skipWhile (fun _ -> false)
            nameof FlatList.sub, (fun array -> FlatList.sub array 0 array.Length)
        |]

    /// The functions that take a range, by name, on a partial range of the input with several elements.
    static let partialRanges : Map<string, FlatList<int> -> FlatList<int>> =
        Map.ofArray [|
            nameof FlatList.take, FlatList.take 3
            nameof FlatList.skip, FlatList.skip 3
            nameof FlatList.sub, (fun array -> FlatList.sub array 3 3)
            ($"%s{nameof FlatList.splitAt} (first part)",
             fun array ->
                 let struct (before, _) = FlatList.splitAt 3 array
                 before)
            ($"%s{nameof FlatList.splitAt} (second part)",
             fun array ->
                 let struct (_, after) = FlatList.splitAt 3 array
                 after)
        |]

    /// The shapes of a sequence of values, by name, each with the function that makes it from the values. The rows of the
    /// tests are the names: a function has no readable name in a row.
    static let sequenceShapes : Map<string, int array -> seq<int>> =
        Map.ofArray [|
            "array", (fun values -> Array.copy values :> seq<_>)
            "list", (fun values -> List.ofArray values :> seq<_>)
            "lazy sequence", (fun values -> Seq.map id values)
            "ResizeArray", (fun values -> ResizeArray values :> seq<_>)
            "flat list", (fun values -> FlatList.ofArray values :> seq<_>)
        |]

    /// The shapes of a sequence of flat lists, by name, each with the function that makes it from the flat lists.
    static let outerShapes : Map<string, FlatList<int> array -> seq<FlatList<int>>> =
        Map.ofArray [|
            "array", (fun parts -> Array.copy parts :> seq<_>)
            "list", (fun parts -> List.ofArray parts :> seq<_>)
            "lazy sequence", (fun parts -> Seq.map id parts)
            "ResizeArray", (fun parts -> ResizeArray parts :> seq<_>)
            "flat list", (fun parts -> FlatList.ofArray parts :> seq<_>)
            "sequence expression",
            (fun parts -> seq {
                for part in parts do
                    yield part
            })
        |]

    /// The elements of the flat lists that concat joins, by name.
    static let partsCases : Map<string, int array array> =
        Map.ofArray [|
            "no flat lists", [||]
            "one empty flat list", [| [||] |]
            "empty flat lists", [| [||]; [||] |]
            "one flat list", [| [| 1; 2 |] |]
            "one flat list among empty ones", [| [||]; [| 3 |]; [||] |]
            "several flat lists", [| [| 1; 2 |]; [| 3 |]; [| 4; 5; 6 |] |]
            "several flat lists with empty ones", [| [| 1; 2 |]; [||]; [| 3 |]; [||]; [| 4; 5; 6 |] |]
        |]

    /// The elements of the flat lists that transpose turns, by name: the flat lists have one length.
    static let rectangles : Map<string, int array array> =
        Map.ofArray [|
            "no flat lists", [||]
            "empty flat lists", [| [||]; [||] |]
            "one flat list", [| [| 1; 2; 3 |] |]
            "flat lists of one element", [| [| 1 |]; [| 2 |]; [| 3 |] |]
            "two flat lists of three", [| [| 1; 2; 3 |]; [| 4; 5; 6 |] |]
            "three flat lists of two", [| [| 1; 2 |]; [| 3; 4 |]; [| 5; 6 |] |]
        |]

    /// The elements of the flat lists that transpose rejects, by name: the lengths differ.
    static let ragged : Map<string, int array array> =
        Map.ofArray [|
            "a shorter second flat list", [| [| 1; 2; 3 |]; [| 4; 5 |] |]
            "a longer second flat list", [| [| 1; 2 |]; [| 3; 4; 5 |] |]
            "a third flat list that differs", [| [| 1; 2 |]; [| 3; 4 |]; [| 5 |]; [| 6; 7; 8 |] |]
            "an empty first flat list", [| [||]; [| 1 |] |]
        |]

    /// Strings whose ordinal order differs from their order in the current culture.
    static let strings () = [| "b"; "A"; "a"; "B" |]

    /// The names of the functions that mirror an Array function, as the rows of their test.
    static member ArrayRejections = arrayRejections.Keys

    /// The names of the functions without an Array counterpart, as the rows of their test.
    static member OtherRejections = otherRejections.Keys

    /// The names of the functions that take a sequence, as the rows of the test of the sequences that they reject.
    static member SequenceRejections = sequenceRejections.Keys

    /// The names of the functions that take a sequence and mirror an Array function, as the rows of the test of a null sequence.
    static member NullSequenceMirrors = nullSequenceMirrors.Keys

    /// Every range of every input, as the index of its first element and its length.
    static member SubRanges = seq {
        for input in Inputs.All do
            for startIndex in 0 .. input.Length do
                for count in 0 .. input.Length - startIndex do
                    struct (input, startIndex, count)
    }

    /// Every input with ranges that Array.sub rejects: a negative start or count, a count beyond the length, and a start
    /// beyond the length or at its end with an element to take.
    static member SubRangesOutOfRange = seq {
        for input in Inputs.All do
            let ranges =
                [|
                    struct (-1, 0)
                    struct (0, -1)
                    struct (-1, -1)
                    struct (0, input.Length + 1)
                    struct (input.Length + 1, 0)
                    struct (input.Length, 1)
                    struct (1, input.Length)
                |]
                |> Array.distinct

            for struct (startIndex, count) in ranges do
                struct (input, startIndex, count)
    }

    /// The ranges that the functions sort: none, one element, all of them, a prefix, a suffix and the inside of the input
    /// with several elements, and the ranges of the smaller inputs.
    static member SortRanges = seq {
        let ranges = [|
            struct (Inputs.Empty, 0, 0)
            struct (Inputs.Singleton, 0, 0)
            struct (Inputs.Singleton, 0, 1)
            struct (Inputs.Singleton, 1, 0)
            struct (Inputs.Several, 0, 0)
            struct (Inputs.Several, 0, 1)
            struct (Inputs.Several, 0, 8)
            struct (Inputs.Several, 8, 0)
            struct (Inputs.Several, 4, 0)
            struct (Inputs.Several, 0, 3)
            struct (Inputs.Several, 2, 4)
            struct (Inputs.Several, 5, 3)
            struct (Inputs.Several, 7, 1)
        |]

        for name in rangeSorts.Keys do
            for struct (input, index, count) in ranges do
                struct (name, input, index, count)
    }

    /// The ranges of the input with several elements that the sorts reject, with the parameter that the BCL names.
    static member SortRangesOutOfRange = seq {
        let ranges = [|
            struct (-1, 1, "index")
            struct (0, -1, "count")
            struct (0, 9, "count")
            struct (5, 4, "count")
            struct (9, 0, "count")
        |]

        for name in rangeSorts.Keys do
            for struct (index, count, paramName) in ranges do
                struct (name, index, count, paramName)
    }

    /// The ranges of the input with several elements that need no sorting: they have at most one element.
    static member SortRangesWithoutSorting = seq {
        for name in rangeSorts.Keys do
            for struct (index, count) in [| struct (0, 0); struct (2, 1); struct (8, 0) |] do
                struct (name, index, count)
    }

    /// Every input with each value to remove: the first of two equal elements, the only element, the last element, and
    /// a value that no input has.
    static member RemovalValues = seq {
        for input in Inputs.All do
            for value in [| 42; 5; -3; 8; 7; 1000 |] do
                struct (input, value)
    }

    /// Every input with values that none of them has.
    static member AbsentValues = seq {
        for input in Inputs.All do
            for value in [| 1000; 99 |] do
                struct (input, value)
    }

    /// Every input with the values to remove: none, one, a value as often as the input with several elements has it and
    /// more often, and several values of which some are missing.
    static member RemovalItems = seq {
        for input in Inputs.All do
            for items in [| [||]; [| 5 |]; [| 5; 5 |]; [| 5; 5; 5 |]; [| -3; 5; 1000 |]; [| 7; 5; -3; 8; 5; 0 |] |] do
                struct (input, items)
    }

    /// Every input with sequences of values that none of them has.
    static member AbsentItems = seq {
        for input in Inputs.All do
            for items in [| [||]; [| 1000 |]; [| 1000; 99 |] |] do
                struct (input, items)
    }

    /// The values to remove from the strings with a case-insensitive comparer: equal in the same case, equal in another
    /// case, and missing.
    static member NameValues = seq {
        "a"
        "b"
        "B"
        "C"
        "d"
    }

    /// The sequences of values to remove from the strings with a case-insensitive comparer.
    static member NameItems : seq<TestDataRow<string array>> = seq {
        TestDataRow Array.empty<string>
        TestDataRow [| "B" |]
        TestDataRow [| "b"; "B" |]
        TestDataRow [| "B"; "b"; "b" |]
        TestDataRow [| "C"; "d"; "A" |]
    }

    /// Every input with an element, with each of its different elements: the value to replace.
    static member ReplacedValues = seq {
        for input in Inputs.NonEmpty do
            for oldValue in Array.distinct input do
                struct (input, oldValue)
    }

    /// The values to replace in the strings with a case-insensitive comparer: equal in the same case and in another case.
    static member ReplacedNames = seq {
        "a"
        "b"
        "B"
        "C"
    }

    /// The names of the functions that take a range, as the rows of the test of the whole range.
    static member WholeRanges = wholeRanges.Keys

    /// The names of the functions that take a range, as the rows of the test of a partial range.
    static member PartialRanges = partialRanges.Keys

    /// Every index of the strings that binarySearch searches.
    static member StringIndices = seq { 0 .. (strings ()).Length - 1 }

    /// A number of values to remove that is searched for, and one that is counted where the comparer allows it.
    static member SearchedAndCounted = seq {
        100
        600
    }

    /// The names of the string comparers of the .NET libraries.
    static member StringComparerNames = stringComparers.Keys

    /// Every string comparer of the .NET libraries with a number of values that is searched for and one that is counted.
    static member StringComparerCounts = seq {
        for name in FlatListTests.StringComparerNames do
            for count in FlatListTests.SearchedAndCounted do
                struct (name, count)
    }

    /// The kinds of comparers that are not of the .NET libraries, each with both numbers of values.
    static member OwnComparerCounts = seq {
        for kind in [ "IEqualityComparer"; "StringComparer" ] do
            for count in FlatListTests.SearchedAndCounted do
                struct (kind, count)
    }

    /// The shapes of the values, each with a number of them and whether the removal counts that many in that shape.
    static member ValueShapes = seq {
        for shape in [ "array"; "list"; "flat list"; "ResizeArray"; "HashSet" ] do
            struct (shape, 100, false)
            struct (shape, 600, true)

        for shape in [ "ImmutableList"; "ImmutableHashSet"; "ImmutableSortedSet" ] do
            struct (shape, 600, true)

        for shape in [ "derived ResizeArray"; "derived HashSet"; "read-only collection"; "collection"; "lazy sequence" ] do
            struct (shape, 600, false)
    }

    /// The kinds of primitive elements, each with a length of the flat list and whether the values are counted for it.
    static member PrimitiveLengths = seq {
        struct ("integers", 1, false)

        for kind in [ "integers"; "enumeration" ] do
            struct (kind, 1_023, false)
            struct (kind, 1_024, true)
    }

    /// Every shape of a sequence of values with every input, every index to insert at in it, and values: none, one and
    /// several.
    static member SequenceShapesAtIndices = seq {
        for shape in sequenceShapes.Keys do
            for input in Inputs.All do
                for index in 0 .. input.Length do
                    for values in [| [||]; [| 98 |]; [| 98; 99; 100 |] |] do
                        struct (shape, input, index, values)
    }

    /// Every shape of a sequence of flat lists with every set of flat lists to join.
    static member OuterShapesAndParts = seq {
        for shape in outerShapes.Keys do
            for name in partsCases.Keys do
                struct (shape, name)
    }

    /// Every shape of a sequence of flat lists with every set of flat lists of one length to transpose.
    static member OuterShapesAndRectangles = seq {
        for shape in outerShapes.Keys do
            for name in rectangles.Keys do
                struct (shape, name)
    }

    /// Every shape of a sequence of flat lists with every set of flat lists of different lengths.
    static member OuterShapesAndRagged = seq {
        for shape in outerShapes.Keys do
            for name in ragged.Keys do
                struct (shape, name)
    }

    /// The count that a collection reports and the elements that it yields: fewer elements than the count, more, and a
    /// count of none.
    static member MisreportedCounts = seq {
        struct (3, [| 98 |])
        struct (1, [| 98; 99 |])
        struct (0, [| 98; 99 |])
    }

    [<TestMethod>]
    member _.``create repeats the value`` () =
        CollectionAssert.AreEqual ([| 7; 7; 7 |], FlatList.toArray (FlatList.create 3 7), "FlatList.create must repeat the value")
        Assert.IsEmpty (FlatList.create 0 7, "FlatList.create 0 must be empty")

    [<TestMethod>]
    member _.``create throws for a negative count as Array does`` () =
        ExceptionAssert.Same (
            id,
            (fun () -> Array.create -1 7 |> ignore),
            (fun () -> FlatList.create -1 7 |> ignore),
            "FlatList.create -1 must throw as Array.create does"
        )

    [<TestMethod>]
    member _.``clear returns the empty flat list itself`` () =
        Assert.AreSame (
            underlying FlatList.empty<int>,
            underlying (FlatList.clear (FlatList.ofArray Inputs.Several)),
            "FlatList.clear must return FlatList.empty"
        )
        Assert.IsTrue (
            FlatList.isEmpty (FlatList.clear FlatList.empty<int>),
            "FlatList.clear of an empty flat list must be empty"
        )

    [<TestMethod>]
    member _.``isDefault and isDefaultOrEmpty tell a default value from an empty one`` () =
        Assert.IsTrue (FlatList.isDefault defaultArray, "isDefault must be true for a default value")
        Assert.IsFalse (FlatList.isDefault FlatList.empty<int>, "isDefault must be false for an empty flat list")
        Assert.IsTrue (FlatList.isDefaultOrEmpty defaultArray, "isDefaultOrEmpty must be true for a default value")
        Assert.IsTrue (FlatList.isDefaultOrEmpty FlatList.empty<int>, "isDefaultOrEmpty must be true for an empty flat list")
        Assert.IsFalse (
            FlatList.isDefaultOrEmpty (FlatList.singleton 1),
            "isDefaultOrEmpty must be false for a non-empty flat list"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.ArrayRejections)>]
    member _.``functions reject a default flat list as Array rejects a null array`` (name : string) =
        let struct (oracle, actual) = arrayRejections[name]
        ExceptionAssert.Same (id, oracle, actual, $"FlatList.%s{name} must reject a default flat list")

    [<TestMethod; DynamicData(nameof FlatListTests.OtherRejections)>]
    member _.``functions without an Array counterpart reject a default flat list`` (name : string) =
        let struct (paramName, actual) = otherRejections[name]
        FlatListAssert.RejectsNull ($"FlatList.%s{name}", paramName, actual)

    [<TestMethod; DynamicData(nameof FlatListTests.SequenceRejections)>]
    member _.``functions that take a sequence reject a default flat list given as the sequence and a null sequence``
        (name : string)
        =
        let struct (paramName, actual) = sequenceRejections[name]
        FlatListAssert.RejectsNull ($"FlatList.%s{name}", paramName, actual)

    [<TestMethod>]
    member _.``a flat list of strings that is not default passes as a sequence of objects`` () =
        let widened = FlatListOracles.stringsAsObjects (FlatList.ofArray [| "a"; "b" |])
        let asObjects (strings : string array) = strings |> Array.map (fun item -> item :> obj)
        let objects = FlatList.ofArray (asObjects [| "c" |])
        let removable = FlatList.ofArray (asObjects [| "a"; "c"; "b" |])

        CollectionAssert.AreEqual (
            asObjects [| "a"; "b" |],
            FlatList.toArray (FlatList.ofSeq widened),
            "FlatList.ofSeq must take the elements of a flat list of strings as objects"
        )

        CollectionAssert.AreEqual (
            asObjects [| "a"; "b"; "c" |],
            FlatList.toArray (FlatList.insertManyAt 0 widened objects),
            "FlatList.insertManyAt must take the elements of a flat list of strings as objects"
        )

        CollectionAssert.AreEqual (
            asObjects [| "c" |],
            FlatList.toArray (FlatList.except widened removable),
            "FlatList.except must take the elements of a flat list of strings as objects"
        )

        CollectionAssert.AreEqual (
            asObjects [| "c" |],
            FlatList.toArray (FlatList.removeMany widened removable),
            "FlatList.removeMany must take the elements of a flat list of strings as objects"
        )
    [<TestMethod; DynamicData(nameof FlatListTests.NullSequenceMirrors)>]
    member _.``functions that take a sequence reject a null sequence as Array does`` (name : string) =
        let struct (oracle, actual) = nullSequenceMirrors[name]

        ExceptionAssert.Same (
            valuesParamName,
            oracle,
            actual,
            $"FlatList.%s{name} must reject a null sequence as Array.%s{name} does"
        )

    [<TestMethod; DataRow(-1, "null"); DataRow(9, "null"); DataRow(-1, "default"); DataRow(9, "default")>]
    member _.``insertManyAt rejects an index out of range before the values as Array.insertManyAt does``
        (index : int, kind : string)
        =
        // The input has 8 elements, so the indices -1 and 9 are out of range. Array.insertManyAt checks the index
        // before it enumerates the values, and the default flat list is as good as a null sequence for the oracle
        let values =
            match kind with
            | "null" -> Unchecked.defaultof<seq<int>>
            | _ -> defaultArray :> seq<_>

        ExceptionAssert.Same (
            id,
            (fun () -> Array.insertManyAt index values Inputs.Several |> ignore),
            (fun () ->
                FlatList.insertManyAt index values (FlatList.ofArray Inputs.Several)
                |> ignore
            ),
            "FlatList.insertManyAt must check the index before the values as Array.insertManyAt does"
        )

    [<TestMethod>]
    member _.``countBy counts null keys like any other key`` () =
        let array = FlatList.ofArray Inputs.Several
        let keyOf (item : int) = if item > 0 then Some (item % 2) else None

        CollectionAssert.AreEqual (
            Array.countBy keyOf Inputs.Several
            |> Array.map (fun (key, count) -> struct (key, count)),
            FlatList.countBy keyOf array |> FlatList.toArray,
            "FlatList.countBy must count the key None, which is null, as Array.countBy does"
        )

    [<TestMethod>]
    member _.``asSpan views the elements`` () =
        let array = FlatList.ofArray Inputs.Several
        let span = FlatList.asSpan array
        CollectionAssert.AreEqual (Inputs.Several, span.ToArray (), "FlatList.asSpan must view the elements")

    [<TestMethod>]
    member _.``asMemory views the underlying array without a copy`` () =
        let array = FlatList.ofArray Inputs.Several
        let memory = FlatList.asMemory array
        let isArray, segment = MemoryMarshal.TryGetArray memory
        Assert.IsTrue (isArray, "FlatList.asMemory must view an array")
        Assert.AreSame (underlying array, segment.Array, "FlatList.asMemory must view the underlying array")
        Assert.HasCount (Inputs.Several.Length, segment, "FlatList.asMemory must view every element")

    [<TestMethod>]
    member _.``binarySearch finds a value or the complement of its insertion point`` () =
        let array = FlatList.ofArray [| 1; 3; 5; 7 |]
        Assert.AreEqual<int>(2, FlatList.binarySearch 5 array, "FlatList.binarySearch must find 5 at index 2")
        Assert.AreEqual<int>(
            ~~~2,
            FlatList.binarySearch 4 array,
            "FlatList.binarySearch must return the complement of the insertion point of 4"
        )
        Assert.AreEqual<int>(
            ~~~4,
            FlatList.binarySearch 9 array,
            "FlatList.binarySearch must return the complement of the length for 9"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.StringIndices)>]
    member _.``binarySearch uses the order of sort, which is ordinal for strings`` (index : int) =
        let array = FlatList.ofArray (strings ()) |> FlatList.sort
        CollectionAssert.AreEqual ([| "A"; "B"; "a"; "b" |], FlatList.toArray array, "FlatList.sort must order strings ordinally")

        Assert.AreEqual<int>(
            index,
            FlatList.binarySearch array[index] array,
            "FlatList.binarySearch must find every element of a sorted flat list at its index"
        )

    [<TestMethod>]
    member _.``blit copies a range into an array`` () =
        let target = Array.zeroCreate<int> 5
        FlatList.blit (FlatList.ofArray Inputs.Several) 2 target 1 3
        CollectionAssert.AreEqual ([| 0; 8; 5; 0; 0 |], target, "FlatList.blit must copy three elements from index 2 to index 1")

    [<TestMethod>]
    member _.``blit throws for a range out of range as Array does`` () =
        let source = Inputs.Several

        ExceptionAssert.Same (
            id,
            (fun () -> Array.blit source 6 (Array.zeroCreate 5) 0 3),
            (fun () -> FlatList.blit (FlatList.ofArray source) 6 (Array.zeroCreate 5) 0 3),
            "FlatList.blit beyond the source must throw as Array.blit does"
        )

    [<TestMethod; DataRow(0, 0, 0); DataRow(99, 99, 99)>]
    member _.``blit rejects a null array before the ranges and names its parameter``
        (sourceIndex : int, targetIndex : int, count : int)
        =
        // Array.blit names the parameter of Array.Copy, destinationArray
        let target = Unchecked.defaultof<int array>

        FlatListAssert.RejectsNull (
            "FlatList.blit",
            "target",
            (fun () -> FlatList.blit (FlatList.ofArray Inputs.Several) sourceIndex target targetIndex count)
        )

    [<TestMethod>]
    member _.``ofList rejects a null list where Array.ofList dereferences it`` () =
        FlatListAssert.RejectsNull (
            "FlatList.ofList",
            "list",
            (fun () -> FlatList.ofList (Unchecked.defaultof<int list>) |> ignore)
        )

    [<TestMethod>]
    member _.``ofSeq of a flat list shares its storage`` () =
        let array = FlatList.ofArray Inputs.Several
        Assert.AreSame (underlying array, underlying (FlatList.ofSeq array), "FlatList.ofSeq of a flat list must not copy it")

    [<TestMethod; DynamicData(nameof FlatListTests.WholeRanges)>]
    member _.``range functions return the input itself for the whole range`` (name : string) =
        let array = FlatList.ofArray Inputs.Several

        Assert.AreSame (
            underlying array,
            underlying (wholeRanges[name] array),
            $"FlatList.%s{name} of the whole range must return the input"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.PartialRanges)>]
    member _.``range functions copy a partial range`` (name : string) =
        let array = FlatList.ofArray Inputs.Several

        Assert.AreNotSame (
            underlying array,
            underlying (partialRanges[name] array),
            $"FlatList.%s{name} of a partial range must copy it"
        )

    [<TestMethod>]
    member _.``append returns the other flat list when one is empty`` () =
        let array = FlatList.ofArray Inputs.Several
        Assert.AreSame (
            underlying array,
            underlying (FlatList.append array FlatList.empty),
            "FlatList.append of an empty second flat list must return the first one"
        )
        Assert.AreSame (
            underlying array,
            underlying (FlatList.append FlatList.empty array),
            "FlatList.append of an empty first flat list must return the second one"
        )

    [<TestMethod>]
    member _.``sortWithComparer returns a sorted input itself`` () =
        let array = FlatList.ofArray [| 1; 2; 3 |]
        Assert.AreSame (
            underlying array,
            underlying (FlatList.sortWithComparer Comparer<int>.Default array),
            "FlatList.sortWithComparer must not copy a sorted flat list"
        )

    // ---- sub ----

    [<TestMethod; DynamicData(nameof FlatListTests.SubRanges)>]
    member _.``sub returns the range of the elements as Array.sub does`` (input : int array, startIndex : int, count : int) =
        CollectionAssert.AreEqual (
            Array.sub input startIndex count,
            FlatList.toArray (FlatList.sub (FlatList.ofArray input) startIndex count),
            "FlatList.sub must return the range of the elements as Array.sub does"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.SubRangesOutOfRange)>]
    member _.``sub throws for a range out of range as Array.sub does`` (input : int array, startIndex : int, count : int) =
        let oracle () = Array.sub input startIndex count |> ignore

        let actual () =
            FlatList.sub (FlatList.ofArray input) startIndex count
            |> ignore

        ExceptionAssert.Same (id, oracle, actual, "FlatList.sub must throw as Array.sub does for a range out of range")

        // ExceptionAssert compares the first line of the messages. The second line names the argument and, for a range
        // beyond the end, the length: "count = 9, array.Length = 8"
        Assert.AreEqual<string>(
            FlatListOracles.messageDetail oracle,
            FlatListOracles.messageDetail actual,
            "FlatList.sub must write the arguments of the message as Array.sub does"
        )

    [<TestMethod; DataRow(0, 0); DataRow(-1, 0); DataRow(0, -1); DataRow(9, 9)>]
    member _.``sub rejects a default flat list before the range as Array.sub rejects a null array``
        (startIndex : int, count : int)
        =
        ExceptionAssert.Same (
            id,
            (fun () -> Array.sub nullArray startIndex count |> ignore),
            (fun () -> FlatList.sub defaultArray startIndex count |> ignore),
            "FlatList.sub must reject a default flat list as Array.sub rejects a null array"
        )

    [<TestMethod; DataRow 0; DataRow 3; DataRow 8>]
    member _.``sub returns the empty flat list for an empty range`` (startIndex : int) =
        let array = FlatList.ofArray Inputs.Several

        Assert.AreSame (
            underlying FlatList.empty<int>,
            underlying (FlatList.sub array startIndex 0),
            "FlatList.sub of an empty range must return the empty flat list"
        )

    // ---- sortRange, sortRangeWith and sortRangeWithComparer ----

    [<TestMethod; DynamicData(nameof FlatListTests.SortRanges)>]
    member _.``functions that sort a range sort the range and keep the other elements``
        (name : string, input : int array, index : int, count : int)
        =
        let struct (sortRange, sortPart) = rangeSorts[name]

        let expected =
            Array.concat [|
                Array.sub input 0 index
                sortPart (Array.sub input index count)
                Array.sub input (index + count) (input.Length - index - count)
            |]

        CollectionAssert.AreEqual (
            expected,
            FlatList.toArray (sortRange index count (FlatList.ofArray input)),
            $"FlatList.%s{name} must sort the range and keep the other elements"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.SortRangesOutOfRange)>]
    member _.``functions that sort a range throw for a range out of range as the BCL does``
        (name : string, index : int, count : int, paramName : string)
        =
        let struct (sortRange, _) = rangeSorts[name]

        let ex =
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                Action (fun () ->
                    sortRange index count (FlatList.ofArray Inputs.Several)
                    |> ignore
                ),
                $"FlatList.%s{name} must throw ArgumentOutOfRangeException for a range out of range"
            )

        Assert.AreEqual<string | null>(paramName, ex.ParamName, $"FlatList.%s{name} must name the parameter that the BCL names")

    [<TestMethod; DynamicData(nameof FlatListTests.SortRangesWithoutSorting)>]
    member _.``functions that sort a range return the input itself for a range of at most one element``
        (name : string, index : int, count : int)
        =
        let struct (sortRange, _) = rangeSorts[name]
        let array = FlatList.ofArray Inputs.Several

        Assert.AreSame (
            underlying array,
            underlying (sortRange index count array),
            $"FlatList.%s{name} must not copy a range that needs no sorting"
        )

    [<TestMethod>]
    member _.``sortRange returns the input itself when the range is already sorted`` () =
        let array = FlatList.ofArray [| 1; 2; 3; 9; 5 |]

        Assert.AreSame (
            underlying array,
            underlying (FlatList.sortRange 0 3 array),
            "FlatList.sortRange must not copy a range that is already sorted"
        )

    [<TestMethod>]
    member _.``sortRange orders strings ordinally, as F# generic comparison does`` () =
        let array = FlatList.ofArray (strings ())

        CollectionAssert.AreEqual (
            [| "A"; "B"; "a"; "b" |],
            FlatList.toArray (FlatList.sortRange 0 4 array),
            "FlatList.sortRange must sort strings ordinally"
        )

    // ---- remove, removeWith, removeMany and removeManyWith ----

    [<TestMethod; DynamicData(nameof FlatListTests.RemovalValues)>]
    member _.``remove removes the first equal element`` (input : int array, value : int) =
        CollectionAssert.AreEqual (
            FlatListOracles.removeFirst (=) value input,
            FlatList.toArray (FlatList.remove value (FlatList.ofArray input)),
            "FlatList.remove must remove the first equal element"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.AbsentValues)>]
    member _.``remove returns the input itself when no element equals the value`` (input : int array, value : int) =
        let array = FlatList.ofArray input

        Assert.AreSame (
            underlying array,
            underlying (FlatList.remove value array),
            "FlatList.remove must not copy a flat list that has no equal element"
        )

    [<TestMethod>]
    member _.``remove compares in the default equality, which tells b from B`` () =
        CollectionAssert.AreEqual (
            [| "a"; "b"; "c" |],
            FlatList.toArray (FlatList.remove "B" (FlatList.ofArray (FlatListOracles.names ()))),
            "FlatList.remove must not find B equal to b"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.NameValues)>]
    member _.``removeWith removes the first element that the comparer finds equal`` (value : string) =
        CollectionAssert.AreEqual (
            FlatListOracles.removeFirst FlatListOracles.equalIgnoringCase value (FlatListOracles.names ()),
            FlatList.toArray (
                FlatList.removeWith StringComparer.OrdinalIgnoreCase value (FlatList.ofArray (FlatListOracles.names ()))
            ),
            "FlatList.removeWith must remove the first element that the comparer finds equal"
        )

    [<TestMethod; DataRow "d"; DataRow "D">]
    member _.``removeWith returns the input itself when no element is equal`` (value : string) =
        let array = FlatList.ofArray (FlatListOracles.names ())

        Assert.AreSame (
            underlying array,
            underlying (FlatList.removeWith StringComparer.OrdinalIgnoreCase value array),
            "FlatList.removeWith must not copy a flat list that has no equal element"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.RemovalItems)>]
    member _.``removeMany removes one element for each value`` (input : int array, items : int array) =
        let expected =
            Array.fold (fun elements item -> FlatListOracles.removeFirst (=) item elements) input items

        CollectionAssert.AreEqual (
            expected,
            FlatList.toArray (FlatList.removeMany items (FlatList.ofArray input)),
            "FlatList.removeMany must remove one element for each value"
        )

    [<TestMethod>]
    member _.``removeMany takes the values as any sequence`` () =
        let array = FlatList.ofArray Inputs.Several
        // The values 5, -3 and 5 remove the first 5, the first -3 and the second 5
        let expected = [| 8; 0; -3; 12; 7 |]

        CollectionAssert.AreEqual (
            expected,
            FlatList.toArray (FlatList.removeMany [| 5; -3; 5 |] array),
            "FlatList.removeMany must take the values as an array"
        )

        CollectionAssert.AreEqual (
            expected,
            FlatList.toArray (FlatList.removeMany [ 5; -3; 5 ] array),
            "FlatList.removeMany must take the values as a list"
        )

        CollectionAssert.AreEqual (
            expected,
            FlatList.toArray (FlatList.removeMany (Seq.map id [| 5; -3; 5 |]) array),
            "FlatList.removeMany must take the values as a lazy sequence"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.AbsentItems)>]
    member _.``removeMany returns the input itself when no value is in it`` (input : int array, items : int array) =
        let array = FlatList.ofArray input

        Assert.AreSame (
            underlying array,
            underlying (FlatList.removeMany items array),
            "FlatList.removeMany must not copy a flat list that has none of the values"
        )

    [<TestMethod>]
    member _.``removeMany compares in the default equality, which tells b from B`` () =
        CollectionAssert.AreEqual (
            [| "a"; "b"; "c" |],
            FlatList.toArray (FlatList.removeMany [| "B" |] (FlatList.ofArray (FlatListOracles.names ()))),
            "FlatList.removeMany must not find B equal to b"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.NameItems)>]
    member _.``removeManyWith removes one element for each value that the comparer finds equal`` (items : string array) =
        let expected =
            Array.fold
                (fun elements item -> FlatListOracles.removeFirst FlatListOracles.equalIgnoringCase item elements)
                (FlatListOracles.names ())
                items

        CollectionAssert.AreEqual (
            expected,
            FlatList.toArray (
                FlatList.removeManyWith StringComparer.OrdinalIgnoreCase items (FlatList.ofArray (FlatListOracles.names ()))
            ),
            "FlatList.removeManyWith must remove one element for each value that the comparer finds equal"
        )

    // From 512 values on, the values are counted in a dictionary where the comparer allows it and the flat list is long
    // enough, 1 024 elements for the numbers and 256 for the other types, and otherwise the flat list is searched for each
    // value. The flat lists of the next tests are long enough, and their rows are below, at and above 512 values

    [<TestMethod; DataRow 0; DataRow 1; DataRow 7; DataRow 511; DataRow 512; DataRow 513; DataRow 1500>]
    member _.``removeMany removes one element for each value, whether it counts the values or not`` (count : int) =
        // Each number is in the input two or three times, and the values have some numbers more often than the input has
        // them and some that it does not have
        let input = Array.init 1_400 (fun index -> index % 600)
        let items = Array.init count (fun index -> index * 7 % 700)

        Assert.AreSequenceEqual (
            removeEach (=) items input,
            FlatList.removeMany items (FlatList.ofArray input),
            $"FlatList.removeMany must remove one element for each of %d{count} values"
        )

    [<TestMethod; DataRow 100; DataRow 511; DataRow 512; DataRow 1500>]
    member _.``removeManyWith removes one element for each value in the default comparer`` (count : int) =
        let input = Array.init 1_400 (fun index -> index % 600)
        let items = Array.init count (fun index -> index * 7 % 700)

        Assert.AreSequenceEqual (
            removeEach (=) items input,
            FlatList.removeManyWith EqualityComparer<int>.Default items (FlatList.ofArray input),
            $"FlatList.removeManyWith must remove one element for each of %d{count} values in the default comparer"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.StringComparerCounts)>]
    member _.``removeManyWith removes one element for each value that a string comparer finds equal``
        (name : string, count : int)
        =
        let comparer, equal = stringComparers[name]
        // The case of each string varies, so that the comparers tell the strings apart in different ways, and some elements
        // and values are null, which these comparers cannot hash
        let make index nullEvery (number : int) : string | null =
            if index % nullEvery = 0 then null
            elif index % 3 = 0 then $"item {number}".ToUpperInvariant()
            else $"item {number}"

        let input = Array.init 700 (fun index -> make index 13 (index % 300))
        let items = Array.init count (fun index -> make (index + 1) 17 (index * 7 % 400))

        Assert.AreSequenceEqual (
            removeEach equal items input,
            FlatList.removeManyWith<string | null> comparer items (FlatList.ofArray input),
            $"FlatList.removeManyWith must remove one element for each of %d{count} values in the comparer %s{name}"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.StringComparerNames)>]
    member _.``removeManyWith counts the values with a string comparer of the .NET libraries`` (name : string) =
        let comparer, _ = stringComparers[name]

        // None of the values is in the flat list, so that a search allocates next to nothing, where counting takes a
        // dictionary of thousands of bytes
        let allocated =
            allocatedByRemoval
                (FlatList.removeManyWith comparer)
                (Array.init 600 (fun index -> $"value {index}"))
                (Array.init 600 (fun index -> $"element {index}"))

        Assert.IsGreaterThan (
            5_000L,
            allocated,
            $"FlatList.removeManyWith must count the values with the comparer %s{name}, which takes a dictionary"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.SearchedAndCounted)>]
    member _.``removeMany removes the null elements for the null values`` (count : int) =
        // A dictionary has no null key, so that the nulls are counted aside: null is in the input and in the values
        let input = Array.init 700 (fun index -> if index % 11 = 0 then null else $"item {index % 300}")
        let items = Array.init count (fun index -> if index % 9 = 0 then null else $"item {index * 7 % 400}")

        Assert.AreSequenceEqual (
            removeEach (fun (a : string | null) b -> String.Equals (a, b, StringComparison.Ordinal)) items input,
            FlatList.removeMany items (FlatList.ofArray input),
            $"FlatList.removeMany must remove one null element for each of the null values among %d{count} values"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.SearchedAndCounted)>]
    member _.``removeMany removes the nullable elements that have no value for the values that have none`` (count : int) =
        let nullable index (limit : int) =
            if index % 6 = 0 then
                Nullable ()
            else
                Nullable (index % limit)

        let input = Array.init 700 (fun index -> nullable index 300)
        let items = Array.init count (fun index -> nullable (index * 7) 400)

        Assert.AreSequenceEqual (
            removeEach (fun (a : Nullable<int>) b -> a.Equals b) items input,
            FlatList.removeMany items (FlatList.ofArray input),
            $"FlatList.removeMany must remove the nullable elements without a value for the values without one among %d{count}"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.SearchedAndCounted)>]
    member _.``removeMany finds NaN and the zeros equal as the default comparer does`` (count : int) =
        // The default comparer finds NaN equal to NaN and 0.0 equal to -0.0, which F# equality does not
        let numbers = [| nan; 0.0; -0.0; 1.0; 2.5 |]
        let input = Array.init 1_400 (fun index -> numbers[index % numbers.Length] + float (index % 7 / 6))
        let items = Array.init count (fun index -> numbers[index * 3 % numbers.Length] + float (index % 5 / 4))

        Assert.AreSequenceEqual (
            removeEach (fun (a : float) b -> a.Equals b) items input,
            FlatList.removeMany items (FlatList.ofArray input),
            $"FlatList.removeMany must find NaN and the zeros equal as the default comparer does, with %d{count} values"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.OwnComparerCounts)>]
    member _.``removeManyWith searches for each value when its comparer is not one of the .NET libraries``
        (kind : string, count : int)
        =
        // The comparer finds null equal to "x" and "X", which a dictionary cannot find, so that counting the values would
        // keep the elements that the comparer finds equal to them
        let input =
            Array.init
                700
                (fun index ->
                    if index % 5 = 0 then null
                    elif index % 7 = 0 then "X"
                    else $"item {index % 300}"
                )
        let items =
            Array.init
                count
                (fun index ->
                    if index % 4 = 0 then null
                    elif index % 6 = 0 then "x"
                    else $"ITEM {index * 7 % 400}"
                )

        let comparer : IEqualityComparer<string | null> =
            match kind with
            | "IEqualityComparer" -> NullAsXComparer ()
            | "StringComparer" -> DerivedStringComparer (NullAsXComparer ())
            | other -> failwith $"Unknown kind of the comparer: %s{other}"

        let equal (a : string | null) (b : string | null) =
            String.Equals (NullAsXComparer.Normalize a, NullAsXComparer.Normalize b, StringComparison.OrdinalIgnoreCase)

        Assert.AreSequenceEqual (
            removeEach equal items input,
            FlatList.removeManyWith<string | null> comparer items (FlatList.ofArray input),
            $"FlatList.removeManyWith must find the elements equal that its own comparer finds equal among %d{count} values"
        )

    [<TestMethod; DataRow 0; DataRow 7; DataRow 600>]
    member _.``removeMany returns the input itself when none of the many values is in it`` (count : int) =
        let array = FlatList.ofArray (Array.init 1_400 (fun index -> index % 300))
        let items = Array.init count (fun index -> 1000 + index)

        Assert.AreSame (
            underlying array,
            underlying (FlatList.removeMany items array),
            $"FlatList.removeMany must not copy a flat list that has none of %d{count} values"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.SearchedAndCounted)>]
    member _.``removeMany reads a lazy sequence of values once`` (count : int) =
        let reads = ref 0
        let values = Array.init count (fun index -> index * 7 % 400)

        let items = seq {
            reads.Value <- reads.Value + 1
            yield! values
        }

        let input = Array.init 700 (fun index -> index % 300)

        Assert.AreSequenceEqual (
            removeEach (=) values input,
            FlatList.removeMany items (FlatList.ofArray input),
            "FlatList.removeMany must remove one element for each value of a lazy sequence"
        )

        Assert.AreEqual (1, reads.Value, "FlatList.removeMany must enumerate a lazy sequence of values once")

    [<TestMethod; DynamicData(nameof FlatListTests.ValueShapes)>]
    member _.``removeMany counts 512 values or more that a collection is known to hold and searches for the others``
        (shape : string, count : int, counted : bool)
        =
        // Only the counting asks the elements for their hash code, which the probes count
        let hashes = ref 0
        let probe number = HashProbe (number, hashes)
        let input = Array.init 700 (fun index -> probe (index % 300))
        // The values differ, so that a set holds as many of them as an array does
        let items = Array.init count probe

        let values : seq<HashProbe> =
            match shape with
            | "array" -> items
            | "list" -> List.ofArray items
            | "flat list" -> FlatList.ofArray items
            | "ResizeArray" -> ResizeArray items
            | "HashSet" -> System.Collections.Generic.HashSet<HashProbe> items
            | "ImmutableList" -> System.Collections.Immutable.ImmutableList.CreateRange items
            | "ImmutableHashSet" -> System.Collections.Immutable.ImmutableHashSet.CreateRange items
            | "ImmutableSortedSet" ->
                let byValue = Comparer<HashProbe>.Create (fun left right -> compare left.Value right.Value)
                System.Collections.Immutable.ImmutableSortedSet.CreateRange (byValue, items)
            | "derived ResizeArray" -> DerivedResizeArray items
            | "derived HashSet" -> DerivedHashSet items
            | "read-only collection" -> ReadOnlyOnly items
            | "collection" -> CollectionOnly items
            | "lazy sequence" -> Seq.map id items
            | other -> failwith $"Unknown shape of the values: %s{other}"

        // The sets have hashed the values to hold them
        hashes.Value <- 0
        let result = FlatList.removeMany values (FlatList.ofArray input)
        let way = if counted then "count" else "search for"

        Assert.AreSequenceEqual (
            removeEach (fun (a : HashProbe) (b : HashProbe) -> a.Value = b.Value) items input,
            result,
            $"FlatList.removeMany must remove one element for each of %d{count} values in a %s{shape}"
        )

        assertCounted counted hashes.Value $"FlatList.removeMany must %s{way} %d{count} values in a %s{shape}"

    [<TestMethod>]
    member _.``removeMany stops reading the flat list when every value has removed an element`` () =
        let hashes = ref 0
        let probe number = HashProbe (number, hashes)
        // The values are the first 600 elements, so that nothing is left to find after them
        let input = Array.init 10_000 (fun index -> probe (if index < 600 then index else 1_000 + index))
        let items = Array.init 600 probe
        let result = FlatList.removeMany items (FlatList.ofArray input)

        Assert.AreSequenceEqual (
            removeEach (fun (a : HashProbe) (b : HashProbe) -> a.Value = b.Value) items input,
            result,
            "FlatList.removeMany must remove the first 600 elements for 600 values"
        )

        Assert.IsLessThan (
            input.Length,
            hashes.Value,
            "FlatList.removeMany must not hash the elements that follow the last one that it removes"
        )

    [<TestMethod>]
    member _.``removeMany does not count the values of an empty flat list`` () =
        let hashes = ref 0
        let items = Array.init 600 (fun number -> HashProbe (number, hashes))
        let empty : FlatList<HashProbe> = FlatList.empty
        let result = FlatList.removeMany items empty

        Assert.IsEmpty (result, "FlatList.removeMany must find nothing to remove from an empty flat list")
        Assert.AreEqual (0, hashes.Value, "FlatList.removeMany must not hash the values that it cannot remove from anything")

    [<TestMethod; DataRow(1, false); DataRow(255, false); DataRow(256, true)>]
    member _.``removeMany counts the values for a flat list of 256 elements or more`` (length : int, counted : bool) =
        let hashes = ref 0
        let probe number = HashProbe (number, hashes)
        let input = Array.init length probe
        // None of the values is in the flat list, which is where counting costs the most in a short one
        let items = Array.init 600 (fun index -> probe (10_000 + index))
        let result = FlatList.removeMany items (FlatList.ofArray input)
        let way = if counted then "count" else "search for"

        Assert.HasCount (length, result, "FlatList.removeMany must remove none of the elements")
        assertCounted counted hashes.Value $"FlatList.removeMany must %s{way} the values of %d{length} elements"

    [<TestMethod; DynamicData(nameof FlatListTests.PrimitiveLengths)>]
    member _.``removeMany counts the values for a flat list of 1 024 primitive elements or more``
        (kind : string, length : int, counted : bool)
        =
        // Counting allocates a dictionary for the 600 values, thousands of bytes, and a search for values that are not in
        // the flat list next to nothing
        let allocated =
            match kind with
            | "integers" ->
                allocatedByRemoval FlatList.removeMany (Array.init 600 (fun index -> 10_000 + index)) (Array.init length id)
            | "enumeration" ->
                allocatedByRemoval
                    FlatList.removeMany
                    (Array.create 600 (enum<DayOfWeek> 100))
                    (Array.init length (fun index -> enum<DayOfWeek>(index % 7)))
            | other -> failwith $"Unknown kind of the elements: %s{other}"

        if counted then
            Assert.IsGreaterThan (
                5_000L,
                allocated,
                $"FlatList.removeMany must count the values of %d{length} elements, which takes a dictionary"
            )
        else
            Assert.IsLessThan (
                5_000L,
                allocated,
                $"FlatList.removeMany must search for the values of %d{length} elements, without a dictionary"
            )

    [<TestMethod>]
    member _.``removeMany gives the default comparer each value of a collection that it does not know as it was yielded`` () =
        // The collection says that it has 600 values and yields one object for all of them, so that a copy of the values in
        // an array would hold the object under its last identifier only
        let source = FlatList.ofArray (Array.init 1_000 MutableItem)
        let result = FlatList.removeMany (ReusingCollection 600) source

        Assert.AreSequenceEqual (
            Array.init 400 (fun index -> MutableItem (600 + index)),
            result,
            "FlatList.removeMany must remove the elements with the identifiers that the collection yielded one after another"
        )

    [<TestMethod>]
    member _.``removeManyWith gives its comparer each value as the sequence yielded it`` () =
        let source = FlatList.ofArray (Array.init 10 MutableItem)
        let reused = MutableItem 0

        // One object is yielded twice with a new identifier each time: a buffer of the values would hold it twice with the
        // last one
        let items = seq {
            for id in [ 3; 5 ] do
                reused.Id <- id
                yield reused
        }

        let result = FlatList.removeManyWith (MutableItemComparer ()) items source

        Assert.AreSequenceEqual (
            [| 0; 1; 2; 4; 6; 7; 8; 9 |] |> Array.map MutableItem,
            result,
            "FlatList.removeManyWith must remove the elements with the identifiers that the sequence yielded one after another"
        )

    [<TestMethod>]
    member _.``removeMany gives the default comparer each value of a lazy sequence as it was yielded`` () =
        // 600 values in a collection would be counted, where the dictionary would hold the object under its last identifier
        let source = FlatList.ofArray (Array.init 1_000 MutableItem)
        let reused = MutableItem 0

        let items = seq {
            for id in 0..599 do
                reused.Id <- id
                yield reused
        }

        let result = FlatList.removeMany items source

        Assert.AreSequenceEqual (
            Array.init 400 (fun index -> MutableItem (600 + index)),
            result,
            "FlatList.removeMany must remove the elements with the identifiers that the sequence yielded one after another"
        )

    [<TestMethod>]
    member _.``removeMany does not reserve memory for each of many equal values`` () =
        let source = FlatList.ofArray (Array.init 2_000 id)
        let items = Array.create 1_000_000 7
        // The first call compiles what the second one runs, so that the second one is measured alone
        FlatList.removeMany items source |> ignore
        let before = GC.GetAllocatedBytesForCurrentThread ()
        let result = FlatList.removeMany items source
        let allocated = GC.GetAllocatedBytesForCurrentThread () - before

        Assert.HasCount (1_999, result, "FlatList.removeMany must remove the one element that equals the million values")

        // A dictionary that reserves an entry for each value takes 23 MB for them
        Assert.IsLessThan (
            8_000_000L,
            allocated,
            "FlatList.removeMany must not reserve an entry of its dictionary for each of a million equal values"
        )

    // ---- insertManyAt and concat ----

    [<TestMethod; DynamicData(nameof FlatListTests.SequenceShapesAtIndices)>]
    member _.``insertManyAt takes the values as any sequence``
        (shape : string, input : int array, index : int, values : int array)
        =
        CollectionAssert.AreEqual (
            Array.insertManyAt index values input,
            FlatList.toArray (FlatList.insertManyAt index (sequenceShapes[shape] values) (FlatList.ofArray input)),
            $"FlatList.insertManyAt must insert values that are given as a %s{shape}"
        )

    [<TestMethod; DynamicData(nameof Inputs.All, typeof<Inputs>)>]
    member _.``insertManyAt copies an array of values`` (input : int array) =
        // The overload of InsertRange for an array keeps the array of the caller when the flat list is empty, so a write
        // to the array after the call would change the flat list
        let values = [| 98; 99 |]
        let result = FlatList.insertManyAt 0 values (FlatList.ofArray input)
        values[0] <- 0

        CollectionAssert.AreEqual (
            Array.append [| 98; 99 |] input,
            FlatList.toArray result,
            "FlatList.insertManyAt must copy an array of values"
        )

    [<TestMethod>]
    member _.``insertManyAt returns a flat list of values that goes into an empty flat list`` () =
        // A flat list cannot change, so nothing needs a copy of the values
        let values = FlatList.ofArray Inputs.Several

        Assert.AreSame (
            underlying values,
            underlying (FlatList.insertManyAt 0 values FlatList.empty),
            "FlatList.insertManyAt must return a flat list of values that goes into an empty flat list"
        )

    [<TestMethod>]
    member _.``insertManyAt into an empty flat list of objects gives an array of objects for strings given as objects`` () =
        // An array of strings, and a flat list of strings, are sequences of objects by covariance, and the result must
        // not be built on their array of strings. The array passes the type test for an array of objects, and
        // InsertRange, which gets it as a sequence, copies it into a new array of objects. The flat list of strings is
        // not a flat list of objects, so it goes to Array.insertManyAt
        let strings = [| "a"; "b" |]
        let flatListOfStrings = FlatListOracles.stringsAsObjects (FlatList.ofArray strings)
        let arrayOfStrings = nonNull (box strings) :?> seq<obj>

        Assert.IsExactInstanceOfType<obj array>(
            underlying (FlatList.insertManyAt 0 flatListOfStrings FlatList.empty),
            "FlatList.insertManyAt must give an array of objects for a flat list of strings given as objects"
        )
        |> ignore

        Assert.IsExactInstanceOfType<obj array>(
            underlying (FlatList.insertManyAt 0 arrayOfStrings FlatList.empty),
            "FlatList.insertManyAt must give an array of objects for an array of strings given as objects"
        )
        |> ignore

    [<TestMethod; DynamicData(nameof FlatListTests.MisreportedCounts)>]
    member _.``insertManyAt takes the elements that a collection yields, not the count that it reports``
        (count : int, items : int array)
        =
        // InsertRange takes the count of a collection and then enumerates it, which loses or invents elements when the
        // count is wrong, so only the values with a count that cannot change go to it
        let input = Inputs.Several

        CollectionAssert.AreEqual (
            Array.insertManyAt 3 items input,
            FlatList.toArray (FlatList.insertManyAt 3 (MisreportingCollection (count, items)) (FlatList.ofArray input)),
            $"FlatList.insertManyAt must insert the elements of a collection that reports a count of %d{count}"
        )

    [<TestMethod>]
    member _.``insertManyAt reads a lazy sequence once`` () =
        let reads = ref 0

        let values = seq {
            reads.Value <- reads.Value + 1
            yield 98
            yield 99
        }

        let result = FlatList.insertManyAt 3 values (FlatList.ofArray Inputs.Several)

        Assert.AreEqual (1, reads.Value, "FlatList.insertManyAt must enumerate a lazy sequence once")

        CollectionAssert.AreEqual (
            Array.insertManyAt 3 [| 98; 99 |] Inputs.Several,
            FlatList.toArray result,
            "FlatList.insertManyAt must insert the elements of a lazy sequence"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.OuterShapesAndParts)>]
    member _.``concat takes the flat lists as any sequence`` (shape : string, name : string) =
        let parts = partsCases[name]

        CollectionAssert.AreEqual (
            Array.concat parts,
            FlatList.toArray (FlatList.concat (outerShapes[shape](Array.map FlatList.ofArray parts))),
            $"FlatList.concat must join %s{name} that are given as a %s{shape}"
        )

    [<TestMethod; DataRow 0; DataRow 1; DataRow 3>]
    member _.``concat returns the only flat list with elements itself`` (empties : int) =
        let only = FlatList.ofArray [| 1; 2 |]
        let around = Array.create empties FlatList.empty
        let parts = Array.concat [| around; [| only |]; around |]

        Assert.AreSame (
            underlying only,
            underlying (FlatList.concat parts),
            $"FlatList.concat must not copy the only flat list with elements, with %d{empties} empty ones around it"
        )

    [<TestMethod>]
    member _.``concat reads a lazy sequence once`` () =
        let reads = ref 0

        let parts = seq {
            reads.Value <- reads.Value + 1
            yield FlatList.ofArray [| 1; 2 |]
            yield FlatList.ofArray [| 3 |]
        }

        CollectionAssert.AreEqual (
            [| 1; 2; 3 |],
            FlatList.toArray (FlatList.concat parts),
            "FlatList.concat must join the flat lists of a lazy sequence"
        )

        Assert.AreEqual (1, reads.Value, "FlatList.concat must enumerate a lazy sequence once")

    [<TestMethod; DataRow 32768; DataRow 65536; DataRow 65537>]
    member _.``concat throws for a total length that does not fit an array as Array.concat does`` (count : int) =
        // The same flat list is in every part, so that the input is small and the output would not fit: the lengths add
        // up to 2^31 for the first count, 2^32 for the second and a little more for the third. Array.concat adds them up
        // in an int, so that it throws OverflowException for the first and ArgumentException for the others
        let part = Array.zeroCreate<int> 65536
        let flatList = FlatList.ofArray part

        ExceptionAssert.Same (
            id,
            (fun () -> Array.concat (Array.create count part) |> ignore),
            (fun () -> FlatList.concat (Array.create count flatList) |> ignore),
            $"FlatList.concat of %d{count} flat lists of 65536 elements must throw what Array.concat throws"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.OuterShapesAndRectangles)>]
    member _.``transpose takes the flat lists as any sequence`` (shape : string, name : string) =
        let rows = rectangles[name]
        let flatLists = outerShapes[shape](Array.map FlatList.ofArray rows)

        CollectionAssert.AreEqual (
            Array.transpose rows,
            FlatList.transpose flatLists
            |> FlatList.toArray
            |> Array.map FlatList.toArray,
            $"FlatList.transpose must turn %s{name} that are given as a %s{shape}"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.OuterShapesAndRagged)>]
    member _.``transpose throws for flat lists of different lengths as Array.transpose does`` (shape : string, name : string) =
        let rows = ragged[name]
        let flatLists = outerShapes[shape](Array.map FlatList.ofArray rows)

        let expected =
            Assert.ThrowsExactly<ArgumentException>(
                Action (fun () -> Array.transpose rows |> ignore),
                "Array.transpose must reject flat lists of different lengths"
            )

        let actual =
            Assert.ThrowsExactly<ArgumentException>(
                Action (fun () -> FlatList.transpose flatLists |> ignore),
                $"FlatList.transpose must reject %s{name} that are given as a %s{shape}"
            )

        // The message names the first flat list and the one that differs, such as array.[2], and so does the parameter
        Assert.AreEqual<string>(
            expected.Message,
            actual.Message,
            $"FlatList.transpose must report %s{name} in the message of Array.transpose"
        )

        Assert.AreEqual<string | null>(
            expected.ParamName,
            actual.ParamName,
            $"FlatList.transpose must name the parameter of Array.transpose for %s{name}"
        )

    [<TestMethod>]
    member _.``transpose rejects a default flat list before it compares the lengths`` () =
        // The second flat list is shorter, and the third is a default flat list: Array.transpose reads the sequence, which
        // rejects the default flat list, before it compares the lengths
        let rows = [| FlatList.ofArray [| 1; 2 |]; FlatList.ofArray [| 3 |]; defaultArray |]

        let ex =
            Assert.ThrowsExactly<ArgumentNullException>(
                Action (fun () -> FlatList.transpose rows |> ignore),
                "FlatList.transpose must reject a default flat list before it compares the lengths"
            )

        Assert.AreEqual<string | null>("arrays", ex.ParamName, "FlatList.transpose must name the sequence of the flat lists")

    [<TestMethod>]
    member _.``transpose reads a lazy sequence once`` () =
        let reads = ref 0

        let rows = seq {
            reads.Value <- reads.Value + 1
            yield FlatList.ofArray [| 1; 2 |]
            yield FlatList.ofArray [| 3; 4 |]
        }

        CollectionAssert.AreEqual (
            [| [| 1; 3 |]; [| 2; 4 |] |],
            FlatList.transpose rows
            |> FlatList.toArray
            |> Array.map FlatList.toArray,
            "FlatList.transpose must turn the flat lists of a lazy sequence"
        )

        Assert.AreEqual (1, reads.Value, "FlatList.transpose must enumerate a lazy sequence once")

    // ---- replace and replaceWith ----

    [<TestMethod; DynamicData(nameof FlatListTests.ReplacedValues)>]
    member _.``replace replaces the first equal element`` (input : int array, oldValue : int) =
        CollectionAssert.AreEqual (
            Assert.WantValueSome (
                FlatListOracles.replaceFirst (=) oldValue 99 input,
                "The test data must contain the value to replace"
            ),
            FlatList.toArray (FlatList.replace oldValue 99 (FlatList.ofArray input)),
            "FlatList.replace must replace the first equal element"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.AbsentValues)>]
    member _.``replace throws for a value that no element equals as the BCL does`` (input : int array, value : int) =
        ExceptionAssert.Same (
            id,
            (fun () -> (FlatList.ofArray input).Replace(value, 0) |> ignore),
            (fun () -> FlatList.replace value 0 (FlatList.ofArray input) |> ignore),
            "FlatList.replace must throw as ImmutableArray.Replace does when no element equals the value"
        )

    [<TestMethod; DataRow 5; DataRow 7>]
    member _.``replace returns a new flat list also when the new value equals the old one`` (value : int) =
        let array = FlatList.ofArray Inputs.Several
        let replaced = FlatList.replace value value array

        CollectionAssert.AreEqual (Inputs.Several, FlatList.toArray replaced, "FlatList.replace must keep the elements")

        Assert.AreNotSame (
            underlying array,
            underlying replaced,
            "FlatList.replace must return a new flat list, as ImmutableArray.Replace does"
        )

    [<TestMethod>]
    member _.``replace compares in the default equality, which tells b from B`` () =
        CollectionAssert.AreEqual (
            [| "a"; "b"; "X"; "c" |],
            FlatList.toArray (FlatList.replace "B" "X" (FlatList.ofArray (FlatListOracles.names ()))),
            "FlatList.replace must not find B equal to b"
        )

    [<TestMethod; DynamicData(nameof FlatListTests.ReplacedNames)>]
    member _.``replaceWith replaces the first element that the comparer finds equal`` (oldValue : string) =
        let names = FlatListOracles.names ()

        CollectionAssert.AreEqual (
            Assert.WantValueSome (
                FlatListOracles.replaceFirst FlatListOracles.equalIgnoringCase oldValue "X" names,
                "The test data must contain a string that the comparer finds equal"
            ),
            FlatList.toArray (FlatList.replaceWith StringComparer.OrdinalIgnoreCase oldValue "X" (FlatList.ofArray names)),
            "FlatList.replaceWith must replace the first element that the comparer finds equal"
        )

    [<TestMethod; DataRow "d"; DataRow "D">]
    member _.``replaceWith throws for a value that no element equals as the BCL does`` (oldValue : string) =
        let array = FlatList.ofArray (FlatListOracles.names ())

        ExceptionAssert.Same (
            id,
            (fun () ->
                array.Replace (oldValue, "X", StringComparer.OrdinalIgnoreCase)
                |> ignore
            ),
            (fun () ->
                FlatList.replaceWith StringComparer.OrdinalIgnoreCase oldValue "X" array
                |> ignore
            ),
            "FlatList.replaceWith must throw as ImmutableArray.Replace does when no element equals the value"
        )

    [<TestMethod>]
    member _.``replaceWith takes null for the default comparer`` () =
        let comparer = Unchecked.defaultof<IEqualityComparer<string>>

        CollectionAssert.AreEqual (
            [| "a"; "b"; "X"; "c" |],
            FlatList.toArray (FlatList.replaceWith comparer "B" "X" (FlatList.ofArray (FlatListOracles.names ()))),
            "FlatList.replaceWith must compare in the default equality for a null comparer"
        )
