# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

* `FlatList` has every function of the FSharp.Core `Array` module that applies to an immutable array, with its semantics and exceptions, plus `add`, `asMemory`, `asSpan`, `binarySearch`, `binarySearchRange`, `binarySearchRangeWithComparer`, `binarySearchWithComparer`, `clear`, `indexOf`, `indexOfRange`, `indexOfRangeWith`, `indexOfWith`, `lastIndexOf`, `lastIndexOfRange`, `lastIndexOfRangeWith`, `lastIndexOfWith`, `ofReadOnlySpan`, `ofSpan`, `remove`, `removeMany`, `removeManyWith`, `removeWith`, `replace`, `replaceWith`, `skipLast` and `takeLast`. `remove` and `removeMany` remove by value in `EqualityComparer<'T>.Default`, and the `With` variants take an equality comparer. The functions that wrap a member of `ImmutableArray<'T>` throw what the member throws.
* The `FSharp.Collections.Immutable.Option.FlatList` and `FSharp.Collections.Immutable.Tuple.FlatList` modules repeat the functions that use value options or struct tuples with options and reference tuples.
* The `FlatListBuilder` module works on the builder of a flat list: `add`, `addRange`, `blit`, `capacity`, `clear`, `contains`, `drainToFlatList`, `indexOf`, `indexOfRange`, `indexOfRangeWith`, `insertAt`, `insertManyAt`, `item`, `lastIndexOf`, `lastIndexOfRange`, `lastIndexOfRangeWith`, `length`, `remove`, `removeAll`, `removeAt`, `removeMany`, `removeManyAt`, `removeManyWith`, `removeWith`, `replace`, `replaceWith`, `rev`, `setCapacity`, `sort`, `sortRange`, `sortRangeWith`, `sortRangeWithComparer`, `sortWith`, `sortWithComparer`, `toArray` and `updateAt`. The functions that change the builder return it. `replace` and `replaceWith` leave the builder as it is when no element equals the old value, as `ImmutableArray<'T>.Builder.Replace` does, where `FlatList.replace` throws `ArgumentException`.
* `FlatList` runs as fast as the BCL where the BCL gives the result of the FSharp.Core function for every input. `contains` searches with `Array.IndexOf` in a flat list of Booleans, characters, integers, enumerations, floating-point numbers (`float`, `float32`, `Half` and `NFloat`), strings, decimals, dates and times, time spans and GUIDs. `max` and `min` find the greatest and the smallest element of a flat list of integers that holds at least 1 KiB with the vector search of `System.Linq.Enumerable`; integers of 8 bytes take that path only on hardware with AVX-512VL, which has the vector instruction for them. `sortDescending` sorts a flat list of Booleans, characters and integers with the sort of the BCL. `max`, `min`, `maxBy`, `minBy`, `sortDescending` and `sortByDescending` of `FlatList`, and `max`, `min`, `maxBy` and `minBy` of `FlatList.Parallel`, are inline, as the FSharp.Core functions are, so that the F# compiler compares the elements of a numeric type, a character, a Boolean, a string, a decimal, a date and a time or an enumeration without boxing them. Results and exceptions stay those of the FSharp.Core functions.
* `flatList { }` builds a flat list. A `for` loop in it reads a flat list or an array without boxing it. The compiler chooses the overload of `for` by the type of the source, so the type of the source must be known where the loop is written, as for `yield!`: a function parameter without a type annotation needs one. Its `yield!` and `for` take spans and memories too.
* `FlatList.Parallel` has every function of the FSharp.Core `Array.Parallel` module except the in-place sorts, with its semantics and exceptions. Its `tryFind`, `tryFindIndex` and `tryPick` return `voption`, `choose` and `tryPick` take functions that return `voption`, and `groupBy`, `partition`, `partitionWith` and `zip` return struct tuples; the `Parallel` modules of the `Option` and `Tuple` namespaces repeat them with options and reference tuples.
* `HashMap` has every function of the FSharp.Core `Map` module that applies to a hash map, with its semantics and exceptions, except `add`, which stays the `Add` of `ImmutableDictionary`, as in 1.0.0; plus `choose` and `singleton`, the builder functions `build` and `update`, and the wrappers of the `ImmutableDictionary` members `addRange`, `containsBinding`, `containsValue`, `ofReadOnlySpan`, `ofSeqBy`, `removeRange`, `setItem`, `setItems`, `tryGetKey` and `valueComparer`, which keep the semantics of the BCL.
* The transformations of `HashMap` keep the key comparer of the map, and the value comparer when the type of the values does not change.
* `HashMap.containsBinding` and `IMap.containsBinding` tell whether a key is bound to a value, comparing the value with the value comparer of the map, as `Contains` of a `KeyValuePair` does. `tryFind` followed by `=` compares with F# equality, which can differ from the value comparer, and an `IMap` does not expose its value comparer.
* `HashMap.ofReadOnlySpan` and `HashMap.ofSpan` create a hash map from a `ReadOnlySpan` or a `Span` of `KeyValuePair<'Key, 'Value>` with `ImmutableDictionary.CreateRangeWithOverwrite`, which takes a read-only span only, and the members `ofReadOnlySpan` and `ofSpan` of `CustomComparersHashMap` do so with its comparers. A repeated key never throws: the last binding wins, unless the value comparer finds the two values equal. F# converts a `Span` to the parameter of `ofReadOnlySpan` only when it has inferred the types of the call, which is why `ofSpan` exists; an array converts to either parameter under the same condition.
* `HashMap.build` creates a hash map with a builder that an action fills, `HashMap.update` changes a hash map with a builder, and the member `build` of `CustomComparersHashMap` does the first with its comparers.
* `HashMap.ofArray` and `HashMap.ofList` are new, and `HashMap.ofSeq`, which took `KeyValuePair`s, takes tuples too. The three take the bindings as `KeyValuePair`s, reference tuples or struct tuples: they are static members of `ImmutableDictionary<'Key, 'Value>` in the auto-opened `HashMapExtensions` module, one overload per shape, and every shape keeps the last binding of a repeated key, as `Map.ofSeq` does, unless the value comparer finds the two values equal. They take a dictionary, an F# `Map` or another hash map too. C# does not see them as members of `ImmutableDictionary`; it calls the public static methods `HashMapExtensions.OfArray`, `OfList` and `OfSeq`, or the members of the struct below. A reflection over the `HashMap` module does not list them. To reject another value of a repeated key, as `ImmutableDictionary.CreateRange` does, add the bindings to an empty map: `HashMap.empty |> HashMap.addRange pairs`.
* `HashMap.forComparers` and `HashMap.forKeyComparer` return a `CustomComparersHashMap<'Key, 'Value>` struct whose members `build`, `builder`, `empty`, `ofArray`, `ofList`, `ofReadOnlySpan`, `ofSeq`, `ofSeqBy`, `ofSpan` and `singleton` create hash maps with its comparers: `(HashMap.forKeyComparer StringComparer.OrdinalIgnoreCase).ofSeq pairs`. A `null` comparer throws `ArgumentNullException`.
* `ofSeq` of that struct also gives an existing hash map other comparers, as `WithComparers` does, with three differences. It takes O(1) only when the key comparer of the map is the instance of the struct, and rebuilds the map otherwise. Keys that the new comparer makes equal merge, the later binding winning, where `WithComparers` throws. And `forKeyComparer` resets the value comparer, where `WithComparers` keeps it; to keep it, pass the value comparer of the map: `HashMap.forComparers keyComparer (HashMap.valueComparer table)`.
* `HashMap.addRange` and `HashMap.setItems` take `KeyValuePair`s; the nested modules `HashMap.Tuple` and `HashMap.ValueTuple` take reference and struct tuples: `HashMap.Tuple.addRange pairs table`.
* `HashMap` and `IMap` keep the convention of `ImmutableDictionary` where it differs from `Map`: a new value of a key that the value comparer finds equal to the current one leaves the binding as it is, its key included, in `add`, `change`, `setItem`, `setItems`, `addRange`, the creation functions and members, and `hashMap { }`. `add` is the `Add` of `ImmutableDictionary`, as it was in 1.0.0: it throws `ArgumentException` for a key that is bound to a value that the value comparer finds different, and returns the input itself for the same binding; `setItem` replaces the value.
* `change` with a function that keeps an existing value adds a binding only when the key has none, as `ImmutableInterlocked.TryAdd` does. The other single-key idioms of the BCL need no new function: `tryFind` is `TryGetValue`, and `tryFind` followed by `ValueOption.defaultValue` is `GetValueOrDefault`. `ToImmutableDictionary` with an element selector has no function; to reject a repeated key like the BCL does, add the mapped pairs to an empty map, `HashMap.empty |> HashMap.addRange (source |> Seq.map (fun x -> KeyValuePair (key x, element x)))`, and `HashMap.ofSeq` of the mapped pairs lets the last binding win. Maps have no builder module: call `Add`, `AddRange`, `Remove`, `RemoveRange`, the indexer and the other members on the builder.
* The `IMap` module works on any `IImmutableDictionary<'Key, 'Value>` with the same functions, except the creation, builder and comparer functions and `containsValue`, which the interface does not declare, and has the nested modules `Tuple` and `ValueTuple` too. Its `add` is the `Add` of the interface and its `containsBinding` the `Contains` of a `KeyValuePair`. Its transformations keep the implementation and the comparers of the map; `map` and `choose` return a `HashMap`.
* The `FSharp.Collections.Immutable.Option` and `FSharp.Collections.Immutable.Tuple` namespaces have `HashMap` and `IMap` modules that repeat the functions that use value options or return struct tuples with options and reference tuples.
* `hashMap { }` builds a hash map from `yield struct (key, value)` and `yield KeyValuePair (key, value)`; `HashMapCE` takes a key comparer, and a `null` one throws `ArgumentNullException`. Its `yield!` and `for` take spans and memories too.
* `Seq.toHashMap` takes the bindings in the three shapes too: it is a static member of a type `Seq`, because a function of a module takes one shape.
* `FrozenMap` wraps `FrozenDictionary<'Key, 'Value>`, a map that is built once and read many times. It has the functions of the FSharp.Core `Map` module that read a map or transform the whole map, with their semantics and exceptions, plus `choose`, `containsValue` and `singleton`, and the wrappers `containsBinding`, `copyTo`, `keyComparer`, `ofReadOnlySpan`, `ofSeqBy` and `ofSpan` of the members of `FrozenDictionary`, which keep the semantics of the BCL. It has no function that adds or removes a binding: `choose`, `filter`, `map` and `partition` build a new frozen map with the key comparer of the input. `keys` and `values` return flat lists over the arrays of the map, without a copy, and `FlatList.asSpan` views them as spans.
* `FrozenMap.containsBinding` tells whether a key is bound to a value, as `Contains` of a `KeyValuePair` does. A frozen map has no value comparer, so it compares the value with `EqualityComparer<'Value>.Default`, as `containsValue` does. `tryFind` followed by `=` compares with F# equality, which differs for some types: `nan = nan` is `false`.
* `FrozenMap.ofReadOnlySpan` and `FrozenMap.ofSpan` create a frozen map from a `ReadOnlySpan<KeyValuePair<'Key, 'Value>>` or a `Span<KeyValuePair<'Key, 'Value>>` with `FrozenDictionary.Create`, and the members `ofReadOnlySpan` and `ofSpan` of `CustomComparersFrozenMap` do so with its key comparer. A repeated key never throws: the last binding wins and the first key stays. A `Span` or an array converts to the parameter of `ofReadOnlySpan` only when the types of the call are known; `ofSpan` takes a `Span` where they are not.
* `FrozenMap.copyTo` copies the bindings into an array of `KeyValuePair`s from an index, as `CopyTo` does, and throws what it throws: `ArgumentNullException` for a `null` array, `ArgumentOutOfRangeException` for an index below zero or beyond the length of the array, and `ArgumentException` when the array has no room for the bindings.
* `FrozenMap.ofArray`, `FrozenMap.ofList` and `FrozenMap.ofSeq` take the bindings as `KeyValuePair`s, reference tuples or struct tuples: they are static members of `FrozenDictionary<'Key, 'Value>` in the auto-opened `FrozenMapExtensions` module, one overload per shape, and every shape keeps the last binding of a repeated key, as `Map.ofSeq` does: the value of the last binding, and the key of the first one when the comparer finds distinct keys equal, as `ToFrozenDictionary` does. They take a dictionary, an F# `Map` or another frozen map too. C# does not see them as members of `FrozenDictionary`; it calls the public static methods `FrozenMapExtensions.OfArray`, `OfList` and `OfSeq`, or the members of the struct below. A reflection over the `FrozenMap` module does not list them.
* `FrozenMap.forKeyComparer` returns a `CustomComparersFrozenMap<'Key, 'Value>` struct whose members `empty`, `ofArray`, `ofList`, `ofReadOnlySpan`, `ofSeq`, `ofSeqBy`, `ofSpan` and `singleton` create frozen maps with its key comparer: `(FrozenMap.forKeyComparer StringComparer.OrdinalIgnoreCase).ofSeq pairs`. A `null` comparer throws `ArgumentNullException`.
* `ofSeq` of that struct also gives an existing frozen map another key comparer: `(FrozenMap.forKeyComparer comparer).ofSeq table`. A frozen map whose comparer equals the key comparer of the struct comes back itself, as `ToFrozenDictionary` does. Any other frozen map is rebuilt, and keys that the new comparer makes equal merge: the first key stays, with the value of the last binding.
* The single-key idioms of the BCL are functions of the module: `tryFind` is `TryGetValue`, and `tryFind` followed by `ValueOption.defaultValue` is `GetValueOrDefault`. `ToFrozenDictionary` with an element selector has no function. To build the same map, pass the elements mapped to `KeyValuePair`s to `FrozenMap.ofSeq`, which keeps the last binding of a repeated key where the BCL rejects every repeated key; `FrozenMap.ofSeqBy` rejects them like the BCL, with the elements as the values. `GetValueRefOrNullRef` and the indexer return a reference, which a function cannot: `find` and `tryFind` cover the lookup.
* On `net10.0`, `FrozenMap.alternateLookup` and `FrozenMap.tryAlternateLookup` look the bindings up by keys of another type through `FrozenDictionary.GetAlternateLookup` and `FrozenDictionary.TryGetAlternateLookup`; the type of the alternate keys is their first type argument: `FrozenMap.alternateLookup<int, _, _> table`. The BCL members come with .NET 9 and the package has no `net9.0` target, so the two functions are not on `net8.0`.
* The `FSharp.Collections.Immutable.Option` and `FSharp.Collections.Immutable.Tuple` namespaces have `FrozenMap` modules that repeat the functions that use value options or return struct tuples with options and reference tuples.
* `frozenMap { }` builds a frozen map from `yield struct (key, value)` and `yield KeyValuePair (key, value)`; `FrozenMapCE` takes a key comparer, and a `null` one throws `ArgumentNullException`. Its `yield!` and `for` take spans and memories too.
* `FrozenMap` keeps the convention of `FrozenDictionary` where it differs from `Map`: a later binding of a key replaces the value of an earlier one and leaves its key, `ofSeqBy` rejects every repeated key, and `ofSeq` of a frozen map whose comparer equals the requested one returns that map.
* `Seq.toFrozenMap` ends a pipeline of `Seq` functions with a frozen map, and takes the bindings in the three shapes.

### Changed

* The package targets `net8.0` and `net10.0`.
* The package requires FSharp.Core 10.1.301 or later, the first release with `partitionWith`.
* `FlatList`: the `try*` functions return `voption`; `choose`, `pick` and `tryPick` take functions that return `voption`; the functions that return tuples return struct tuples.
* `FlatList`: every function throws what the FSharp.Core `Array` function of the same name throws. `take` and `splitAt` throw `InvalidOperationException` for a count beyond the length, where they threw `ArgumentOutOfRangeException`. A default `ImmutableArray` throws `ArgumentNullException`, where it threw `ArgumentException`, and also when it is given as a sequence, where it threw `InvalidOperationException`.
* `FlatList.sub` has the meaning of `Array.sub`: `sub array startIndex count` returns `count` elements from `startIndex`. It was `sub start stop list`.
* The nested `FlatList.Builder` module is now the `FlatListBuilder` module.
* `HashMap.tryFind` returns a `voption`, where it returned an `option`; `FSharp.Collections.Immutable.Option.HashMap.tryFind` returns the `option`.
* `HashMap.ofSeq` and `Seq.toHashMap` keep the last binding of a repeated key, where they threw `ArgumentException` for a key that is bound to two different values.
* `HashMap.ofSeq` throws `ArgumentNullException` for a default flat list given as a sequence, where it threw `InvalidOperationException`.
* `HashMap.filter` returns the bindings that satisfy the predicate, where it returned all the bindings of the hash map.

### Removed

* The functions of the `Seq` module that gave second names to the conversions of the collection modules, all but the `to*` ones, which end a pipeline of `Seq` functions with a collection: use `FlatList.toSeq` for `Seq.ofFlatList`, and likewise the `toSeq` of the module of each other collection.
* `FlatList.index`, `indexWith`, `lastIndex` and `lastIndexWith`: use `indexOf`, `indexOfWith`, `lastIndexOf` and `lastIndexOfWith`. They compare in `EqualityComparer<'T>.Default`, where the removed functions compared in F# structural equality: elements that are arrays, or types whose `Equals` differs from F# equality, compare differently.
* `FlatList.indexRange`, `indexRangeWith`, `lastIndexRange` and `lastIndexRangeWith`: use `indexOfRange`, `indexOfRangeWith`, `lastIndexOfRange` and `lastIndexOfRangeWith`, which take the same arguments and compare as `indexOf` does.
* `FlatList.indexFrom`, `indexFromWith`, `lastIndexFrom` and `lastIndexFromWith`: use `indexOfRange` and `indexOfRangeWith` with the count `length - startIndex`, and `lastIndexOfRange` and `lastIndexOfRangeWith` with the count `startIndex + 1`.
* `FlatList.removeAll` and `removeAllWith`: use `removeMany` and `removeManyWith`. They remove one element for each of the given values, as the removed functions did, and `removeMany` compares in `EqualityComparer<'T>.Default` where `removeAll` compared in F# structural equality. The removed functions did not remove the elements that satisfy a predicate: use `filter` with the negated predicate for that.
* `FlatList.removeRange`: use `removeManyAt`.
* `HashMap.length`, `append` and `except`: use `count`, `addRange` and `removeRange`. `addRange pairs table` takes the bindings before the hash map, where `append map pairs` took the hash map first.
* `HashMap.check`: no replacement is needed, because every function of the module throws `ArgumentNullException` for a `null` hash map.
* The `HashMapBuilder<'Key, 'Value>` type abbreviation: use `HashMap<'Key, 'Value>.Builder`.

## [2.0.0-alpha.1] - 2026-11-18

Not published: this entry sets the version of the CI builds of `main` to 2.0. The changes of 2.0 are listed under Unreleased.

## [1.5.0] - 2026-11-06

### Added

* `HashSet` (`ImmutableHashSet`) and `SortedSet` (`ImmutableSortedSet`) modules with `add`, `builder`, `builderWith`, `builderWithComparer`, `check`, `clear`, `contains`, `difference`, `empty`, `exists`, `filter`, `forall`, `intersect`, `intersectMany`, `isEmpty`, `isProperSubset`, `isProperSuperset`, `isSubset`, `isSuperset`, `iter`, `keyComparer`, `length`, `map`, `ofArray`, `ofBuilder`, `ofComparer`, `ofSeq`, `ofSeqWithComparer`, `pick`, `remove`, `singleton`, `toArray`, `toBuilder`, `toSeq`, `tryPick`, `union`, `unionMany`, `vTryPick` and `where`.
* `SortedMap` (`ImmutableSortedDictionary`) functions: `add`, `append`, `builder`, `builderWithComparers`, `builderWithKeyComparer`, `check`, `clear`, `containsKey`, `except`, `exists`, `filter`, `find`, `findKey`, `forall`, `isEmpty`, `iter`, `keyComparer`, `length`, `map`, `ofArray`, `ofBuilder`, `ofComparers`, `ofKeyComparer`, `ofSeq`, `ofSeqGroupBy`, `ofSeqWith`, `pick`, `remove`, `singleton`, `toArray`, `toBuilder`, `toSeq`, `tryFind`, `tryFindKey`, `tryPick`, `valueComparer`, `vTryFind`, `vTryFindKey`, `vTryPick` and `where`.
* `HashMap` (`ImmutableDictionary`) functions: `builderWithComparers`, `builderWithKeyComparer`, `exists`, `forall`, `iter`, `map`, `ofArray`, `ofComparers`, `ofKeyComparer`, `ofSeqGroupBy`, `ofSeqWith`, `pick`, `singleton`, `toArray`, `toSeq`, `tryPick`, `valueComparer`, `vTryFind`, `vTryPick` and `where`.
* `FlatList.ofArray`, `FlatList.toArray`, `FlatList.toSeq`, `ImmutableList.ofArray`, `ImmutableList.toSeq`, `Queue.toSeq` and `Stack.toSeq`.
* The `Seq` module converts between sequences and the collections: `ofFlatList`, `ofHashMap`, `ofHashSet`, `ofImmutableList`, `ofQueue`, `ofSortedMap`, `ofSortedSet`, `ofStack`, `toFlatList`, `toHashMap`, `toHashSet`, `toImmutableList`, `toQueue`, `toSortedMap`, `toSortedSet` and `toStack`.
* The `net8.0` target, next to `netstandard2.0`.
* Source Link and a symbol package.

### Changed

* `HashMap.filter` returns a sequence of key-value pairs, where it returned a `HashMap`, and takes any such sequence.
* `ImmutableList.ofList` takes an F# list, where it took a sequence.
* `ImmutableList.toArray` takes an `ImmutableList`, where it took an `IImmutableList`.
* `FlatList.removeAll` and `FlatList.removeAllWith` take the items to remove as a sequence, where they took a `FlatList`.
* `HashMap.append`, `ImmutableList.concat` and `ImmutableList.ofSeq` take any type that implements the sequence type they took, so their compiled methods have one more type parameter.
* The compiled methods that 1.0.0 had for these eight functions are gone, so code compiled against 1.0.0 that calls them has to be compiled again. F# code compiled against 1.0.0 contains the bodies of the inline `HashMap.append`, `HashMap.filter` and `ImmutableList.ofSeq`, so for it only the other five functions matter.
* Some type parameters of the `HashMap` and `SortedMap` functions are annotated `notnull`, which matters only to callers that check nullness.

### Removed

* The `netstandard1.6` target: FSharp.Core 4.6.2, the last release for it, has no `nameof`.

## [1.0.0] - 2020-02-23

First release

### Implemented type abbreviations and modules with functions for:
* `FlatList` (`ImmutableArray`)
* `ImmutableList`
* `Stack` (`ImmutableStack`)
* `Queue` (`ImmutableQueue`)
* `HashMap` (`ImmutableDictionary`)
* `SortedMap` (`ImmutableSortedDictionary`)
* `HashSet` (`ImmutableHashSet`)
* `SortedSet` (`ImmutableSortedSet`)
* `IIndexedSeq` (`IReadOnlyList`)

[Unreleased]: https://github.com/fsprojects/FSharp.Collections.Immutable/compare/releases/1.5.0...HEAD
[1.5.0]: https://github.com/fsprojects/FSharp.Collections.Immutable/compare/releases/1.0.0...releases/1.5.0
[1.0.0]: https://github.com/fsprojects/FSharp.Collections.Immutable/releases/tag/releases/1.0.0
