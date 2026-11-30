# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

* `FlatList` has every function of the FSharp.Core `Array` module that applies to an immutable array, with its semantics
  and exceptions, plus `add`, `asMemory`, `asSpan`, `binarySearch`, `binarySearchRange`, `binarySearchRangeWithComparer`,
  `binarySearchWithComparer`, `indexOf`, `indexOfRange`, `indexOfRangeWith`, `indexOfWith`, `lastIndexOf`,
  `lastIndexOfRange`, `lastIndexOfRangeWith`, `lastIndexOfWith`, `ofReadOnlySpan`, `ofSpan`, `remove`, `removeMany`,
  `removeManyWith`, `removeWith`, `replace`, `replaceWith`, `skipLast` and `takeLast`. `remove` and `removeMany` remove by
  value in `EqualityComparer<'T>.Default`, and the `With` variants take an equality comparer. The functions that wrap a
  member of `ImmutableArray<'T>` throw what the member throws.
* The `FSharp.Collections.Immutable.Option.FlatList` and `FSharp.Collections.Immutable.Tuple.FlatList` modules repeat the
  functions that use value options or struct tuples with options and reference tuples.
* The `FlatListBuilder` module works on the builder of a flat list: `add`, `addRange`, `blit`, `capacity`, `clear`,
  `contains`, `drainToFlatList`, `indexOf`, `indexOfRange`, `indexOfRangeWith`, `insertAt`, `insertManyAt`, `item`,
  `lastIndexOf`, `lastIndexOfRange`, `lastIndexOfRangeWith`, `length`, `remove`, `removeAll`, `removeAt`, `removeMany`,
  `removeManyAt`, `removeManyWith`, `removeWith`, `replace`, `replaceWith`, `rev`, `setCapacity`, `sort`, `sortRange`,
  `sortRangeWith`, `sortRangeWithComparer`, `sortWith`, `sortWithComparer`, `toArray` and `updateAt`. The functions that
  change the builder return it. `replace` and `replaceWith` leave the builder as it is when no element equals the old
  value, as `ImmutableArray<'T>.Builder.Replace` does, where `FlatList.replace` throws `ArgumentException`.
* `flatList { }` builds a flat list.
* `FlatList.Parallel` has every function of the FSharp.Core `Array.Parallel` module except the in-place sorts, with its
  semantics and exceptions. Its `tryFind`, `tryFindIndex` and `tryPick` return `voption`, `choose` and `tryPick` take
  functions that return `voption`, and `groupBy`, `partition`, `partitionWith` and `zip` return struct tuples; the
  `Parallel` modules of the `Option` and `Tuple` namespaces repeat them with options and reference tuples.
* `HashSet` has every function of the FSharp.Core `Set` module that applies to a hash set, with its semantics, argument
  order and exceptions, plus `addRange`, `build`, `builder`, `choose`, `clear`, `comparer`, `forComparer`, `ofBuilder`,
  `ofReadOnlySpan`, `ofSpan`, `overlaps`, `removeRange`, `setEquals`, `symmetricDifference`, `toBuilder`, `tryGetValue`
  and `update`.
* `HashSet.addRange elements set` and `removeRange elements set` wrap the `Union` and `Except` members that take a
  sequence. The result keeps the comparer of the hash set, an element of the sequence that the comparer finds equal to
  an element of the hash set does not replace it, and the input itself comes back when nothing changes.
* `HashSet.ofReadOnlySpan` and `ofSpan` create a hash set from a span, `build` fills a builder with an action, and
  `update` applies an action to a builder of a hash set and returns its contents, so that the in-place operations of the
  builder, such as `IntersectWith`, are one expression.
* `HashSet.forComparer comparer` creates the `CustomComparerHashSet` struct, whose members `build`, `builder`, `empty`,
  `ofArray`, `ofList`, `ofReadOnlySpan`, `ofSeq`, `ofSpan` and `singleton` create hash sets and builders that compare
  with the comparer, as in `(HashSet.forComparer StringComparer.OrdinalIgnoreCase).ofSeq names`. They replace the BCL
  members `Create(comparer, ...)`, `CreateRange(comparer, items)`, `ToImmutableHashSet(items, comparer)` and
  `CreateBuilder(comparer)`. `ofSeq` also gives an existing hash set the comparer, as `WithComparer` does: the hash set
  itself comes back for the same comparer instance, and an equal but distinct instance rebuilds it.
  `WithComparer(null)` is `HashSet.ofSeq set`. A `null` comparer throws `ArgumentNullException`.
* `HashSet.add` and `remove` return the input itself when nothing changes, so a reference comparison of the input and
  the result tells whether `Add` changed anything, as the `bool` result of `Builder.Add` does. Hash sets have no builder
  module: `builder`, `toBuilder` and `ofBuilder` are `CreateBuilder`, `ToBuilder` and `ToImmutable`, and the builder is
  used directly. The mutating members of the BCL interfaces, such as `ISet<T>.UnionWith` and `ICollection<T>.Add`,
  throw `NotSupportedException` on a hash set and have no function.
* `add`, `addRange`, `remove`, `removeRange`, `clear`, `update`, `filter` and `partition` of `HashSet` keep the comparer
  of their input, and the set algebra keeps the comparer of the first hash set; `map`, `choose` and `partitionWith`
  compare with the default comparer of the result type. Every function throws `ArgumentNullException` for a `null` hash
  set, sequence or array, and for a default flat list that is given as a sequence; `yield!` and `for` of
  `hashSet { }` do the same. `unionMany` of an empty sequence returns an empty hash set, as `Set.unionMany` does.
  `tryGetValue` returns a `voption`, `choose` takes a function that returns a `voption`, and `partition` and
  `partitionWith` return struct tuples.
* The set algebra and the relations of `HashSet` take hash sets, as the `Set` functions do. The BCL members that take a
  sequence map as follows. `Union` and `Except` are `addRange` and `removeRange`, and `Overlaps` and `IsSupersetOf` are
  `Seq.exists` and `Seq.forall` with `HashSet.contains`, which compare in the comparer of the hash set for every
  comparer. To pass a sequence to `Intersect`, `SymmetricExcept`, `IsSubsetOf`, `IsProperSubsetOf`,
  `IsProperSupersetOf` or `SetEquals`, convert it with `(HashSet.forComparer (HashSet.comparer set)).ofSeq elements`:
  the elements get the comparer of the first hash set, as they do in the members. `HashSet.ofSeq elements` converts
  them with the default comparer instead, which merges the elements that it finds equal before the function sees them.
  The answer is that of the member when the comparer of `set` finds equal every pair of elements that the default
  comparer finds equal, as the default comparer and `StringComparer.OrdinalIgnoreCase` do. It can differ when the
  comparer of `set` tells such elements apart, as `HashIdentity.Reference` does for two strings with the same text.
* The element that stays when the comparer finds two elements equal follows the BCL: `union` and `addRange` keep the
  element of the first hash set, `intersect` keeps the elements of the second one, and the creation functions keep the
  first element of their input. `isProperSuperset` is the exception: it counts the elements of the second hash set that
  the comparer of the first one finds equal once, as the documentation of `IsProperSupersetOf` says, where the member
  counts each of them.
* The `ISet` module works on any `IImmutableSet<'T>` with the functions of `HashSet` that need neither a creation nor a
  comparer, `addRange` and `removeRange` included; the transformations that keep the element type return the
  implementation of their input. The interface cannot tell its comparer, so a sequence for a relation, `intersect` or
  `symmetricDifference` is converted with `ISet.addRange elements (ISet.clear set)`, which has the implementation and
  the comparer of `set`, where `HashSet` uses `(HashSet.forComparer (HashSet.comparer set)).ofSeq elements`.
* The `FSharp.Collections.Immutable.Option.HashSet`, `FSharp.Collections.Immutable.Tuple.HashSet`,
  `FSharp.Collections.Immutable.Option.ISet` and `FSharp.Collections.Immutable.Tuple.ISet` modules repeat `choose` and
  `tryGetValue` with options, and `partition` and `partitionWith` with reference tuples.
* `hashSet { }` builds a hash set, and `HashSetCE` created with an equality comparer builds hash sets that compare with
  it; a `null` comparer throws `ArgumentNullException`. Its `yield!` and `for` take spans and memories too.
* `SortedSet` has every function of the FSharp.Core `Set` module, with its semantics, argument order and exceptions, plus
  `addRange`, `build`, `builder`, `choose`, `clear`, `comparer`, `forComparer`, `indexOf`, `item`, `ofBuilder`,
  `ofReadOnlySpan`, `ofSpan`, `overlaps`, `removeRange`, `rev`, `setEquals`, `symmetricDifference`, `toBuilder`,
  `tryGetValue`, `tryItem` and `update`.
* `SortedSet.addRange elements set` and `removeRange elements set` take the place of the `Union` and `Except` members that
  take a sequence. The result keeps the comparer of the sorted set, and the input itself comes back when nothing changes.
  `removeRange` wraps `Except`. `addRange` adds the elements one by one, so an element of the sequence that the comparer
  finds equal to an element of the sorted set never replaces it, and of several equal elements of the sequence the first
  is added. `Union` does not promise that: when the sequence is large against the sorted set, it refills the tree from an
  unstable sort and can keep an element of the sequence instead.
* `SortedSet.ofReadOnlySpan` and `ofSpan` create a sorted set from a span and keep the first of the elements that the
  comparer finds equal, where `ImmutableSortedSet.Create` with a span keeps an arbitrary one of them. `build` fills a
  builder with an action, and `update` applies an action to a builder of a sorted set and returns its contents, so that
  the in-place operations of the builder, such as `IntersectWith`, are one expression.
* `SortedSet.forComparer comparer` creates the `CustomComparerSortedSet` struct, whose members `build`, `builder`, `empty`,
  `ofArray`, `ofList`, `ofReadOnlySpan`, `ofSeq`, `ofSpan` and `singleton` create sorted sets and builders that order
  their elements with the comparer, as in `(SortedSet.forComparer StringComparer.OrdinalIgnoreCase).ofSeq names`. They
  replace the BCL members `Create(comparer, ...)`, `CreateRange(comparer, items)`, `ToImmutableSortedSet(items, comparer)`
  and `CreateBuilder(comparer)`. `ofSeq` also gives an existing sorted set the comparer, as `WithComparer` does: the
  sorted set itself comes back for the same comparer instance, and an equal but distinct instance rebuilds it, keeping the
  first of the elements that the comparer finds equal. A `null` comparer throws `ArgumentNullException`.
  The element type needs no F# comparison. The default value of the struct orders with `Comparer<'T>.Default`, as the BCL
  does for a `null` comparer, so `WithComparer(null)` is `ofSeq` of the default value, where `SortedSet.ofSeq set` orders
  with F# generic comparison.
* `SortedSet.add` and `remove` return the input itself when nothing changes, so a reference comparison of the input and
  the result tells whether `Add` changed anything, as the `bool` result of `Builder.Add` does. Sorted sets have no builder
  module: `builder`, `toBuilder` and `ofBuilder` are `CreateBuilder`, `ToBuilder` and `ToImmutable`, and the builder is
  used directly. The mutating members of the BCL interfaces, such as `ISet<T>.UnionWith` and `ICollection<T>.Add`, throw
  `NotSupportedException` on a sorted set and have no function.
* `add`, `addRange`, `remove`, `removeRange`, `clear`, `update`, `filter` and `partition` of `SortedSet` keep the comparer
  of their input, and the set algebra keeps the comparer of the first sorted set. Every function throws
  `ArgumentNullException` for a `null` sorted set, sequence or array, and for a default flat list that is given as a
  sequence; `yield!` and `for` of `sortedSet { }` do the same. `unionMany` of an empty sequence returns an empty sorted
  set, as `Set.unionMany` does. `tryGetValue` returns a `voption`, `choose` takes a function that returns a `voption`,
  and `partition` and `partitionWith` return struct tuples.
* The functions of `SortedSet` that create a sorted set without a comparer, `builder`, `build`, `unionMany` of no sets,
  `map`, `choose`, `partitionWith` and `sortedSet { }` order with F# generic comparison, as `Set` does, where the BCL
  orders with `Comparer<'T>.Default`. A sorted set thus enumerates its elements in the order of the F# set of the same
  elements: strings, and tuples and other values that contain strings, compare ordinally instead of in the order of the
  current culture. `SortedSet.forComparer Comparer<'T>.Default` orders as the BCL does.
* The set algebra and the relations of `SortedSet` take sorted sets, as the `Set` functions do. The BCL members that take
  a sequence map as follows: `Union` and `Except` are `addRange` and `removeRange`, `Overlaps` and `IsSupersetOf` are
  `Seq.exists` and `Seq.forall` with `contains`, and the others take `SortedSet.ofSeq elements`, or
  `(SortedSet.forComparer (SortedSet.comparer set)).ofSeq elements` to give the elements the comparer of the first sorted
  set.
* The element that stays when the comparer finds two elements equal follows the BCL: `union` keeps the element of the
  first sorted set, or of the larger one when both have the same comparer, `intersect` keeps the elements of the second
  one, and the creation functions keep the first element of their input, where `CreateRange` and `Create` with a span keep
  any of them. When the second sorted set of `union` has another comparer and is much larger, the BCL refills the tree
  from an unstable sort and either element can stay; only `addRange` keeps the element of the sorted set in every case.
  `isProperSuperset` is the exception: it counts the elements of the second sorted set that the comparer of the first one
  finds equal once, as the documentation of `IsProperSupersetOf` says, where the member counts each of them.
* `SortedSet.minElement` and `maxElement` take the place of the properties `Min` and `Max`: they read the first and the
  last element in O(log n) and throw `ArgumentException` for an empty sorted set, as `Set.minElement` and
  `Set.maxElement` do, where the properties return `default`. `tryItem 0` and `tryItem (count - 1)` return a `voption`
  instead. `rev` is `Reverse`, `item` is the indexer and throws `ArgumentOutOfRangeException` like it, and `indexOf` is
  `IndexOf`, with the bitwise complement for a missing element. `ItemRef` has no function, because a curried function
  cannot return a `byref`.
* The `FSharp.Collections.Immutable.Option.SortedSet` and `FSharp.Collections.Immutable.Tuple.SortedSet` modules repeat
  `choose`, `tryGetValue` and `tryItem` with options, and `partition` and `partitionWith` with reference tuples.
* `sortedSet { }` builds a sorted set, and `SortedSetCE` created with a comparer builds sorted sets that order their
  elements with it; a `null` comparer throws `ArgumentNullException`. Its `yield!` and `for` take spans and memories
  too.

### Changed

* The package targets `net8.0` and `net10.0`.
* The package requires FSharp.Core 10.1.301 or later, the first release with `partitionWith`.
* `FlatList`: the `try*` functions return `voption`; `choose`, `pick` and `tryPick` take functions that return `voption`;
  the functions that return tuples return struct tuples.
* `FlatList`: every function throws what the FSharp.Core `Array` function of the same name throws. `take` and `splitAt`
  throw `InvalidOperationException` for a count beyond the length, where they threw `ArgumentOutOfRangeException`. A
  default `ImmutableArray` throws `ArgumentNullException`, where it threw `ArgumentException`, and also when it is given
  as a sequence, where it threw `InvalidOperationException`.
* `FlatList.sub` has the meaning of `Array.sub`: `sub array startIndex count` returns `count` elements from `startIndex`.
  It was `sub start stop list`.
* The nested `FlatList.Builder` module is now the `FlatListBuilder` module.

### Removed

* The `Seq` module, which gave second names to the conversions of the collection modules: use `FlatList.toSeq` for
  `Seq.ofFlatList` and `FlatList.ofSeq` for `Seq.toFlatList`, and likewise the `toSeq` and `ofSeq` of the module of each
  other collection.
* `FlatList.index`, `indexWith`, `lastIndex` and `lastIndexWith`: use `indexOf`, `indexOfWith`, `lastIndexOf` and
  `lastIndexOfWith`. They compare in `EqualityComparer<'T>.Default`, where the removed functions compared in F# structural
  equality: elements that are arrays, or types whose `Equals` differs from F# equality, compare differently.
* `FlatList.indexRange`, `indexRangeWith`, `lastIndexRange` and `lastIndexRangeWith`: use `indexOfRange`,
  `indexOfRangeWith`, `lastIndexOfRange` and `lastIndexOfRangeWith`, which take the same arguments and compare as
  `indexOf` does.
* `FlatList.indexFrom`, `indexFromWith`, `lastIndexFrom` and `lastIndexFromWith`: use `indexOfRange` and
  `indexOfRangeWith` with the count `length - startIndex`, and `lastIndexOfRange` and `lastIndexOfRangeWith` with the
  count `startIndex + 1`.
* `FlatList.removeAll` and `removeAllWith`: use `removeMany` and `removeManyWith`. They remove one element for each of the
  given values, as the removed functions did, and `removeMany` compares in `EqualityComparer<'T>.Default` where `removeAll`
  compared in F# structural equality. The removed functions did not remove the elements that satisfy a predicate: use
  `filter` with the negated predicate for that.
* `FlatList.removeRange`: use `removeManyAt`.
* The `ISet<'T>` abbreviation of `IImmutableSet<'T>`, because it shadowed `System.Collections.Generic.ISet<'T>`: use
  `IImmutableSet<'T>` and the `ISet` module.

## [2.0.0-alpha.1] - 2026-11-18

Not published: this entry sets the version of the CI builds of `main` to 2.0.
The changes of 2.0 are listed under Unreleased.

## [1.5.0] - 2026-11-06

### Added

* `HashSet` (`ImmutableHashSet`) and `SortedSet` (`ImmutableSortedSet`) modules with `add`, `builder`, `builderWith`,
  `builderWithComparer`, `check`, `clear`, `contains`, `difference`, `empty`, `exists`, `filter`, `forall`, `intersect`,
  `intersectMany`, `isEmpty`, `isProperSubset`, `isProperSuperset`, `isSubset`, `isSuperset`, `iter`, `keyComparer`,
  `length`, `map`, `ofArray`, `ofBuilder`, `ofComparer`, `ofSeq`, `ofSeqWithComparer`, `pick`, `remove`, `singleton`,
  `toArray`, `toBuilder`, `toSeq`, `tryPick`, `union`, `unionMany`, `vTryPick` and `where`.
* `SortedMap` (`ImmutableSortedDictionary`) functions: `add`, `append`, `builder`, `builderWithComparers`,
  `builderWithKeyComparer`, `check`, `clear`, `containsKey`, `except`, `exists`, `filter`, `find`, `findKey`, `forall`,
  `isEmpty`, `iter`, `keyComparer`, `length`, `map`, `ofArray`, `ofBuilder`, `ofComparers`, `ofKeyComparer`, `ofSeq`,
  `ofSeqGroupBy`, `ofSeqWith`, `pick`, `remove`, `singleton`, `toArray`, `toBuilder`, `toSeq`, `tryFind`, `tryFindKey`,
  `tryPick`, `valueComparer`, `vTryFind`, `vTryFindKey`, `vTryPick` and `where`.
* `HashMap` (`ImmutableDictionary`) functions: `builderWithComparers`, `builderWithKeyComparer`, `exists`, `forall`,
  `iter`, `map`, `ofArray`, `ofComparers`, `ofKeyComparer`, `ofSeqGroupBy`, `ofSeqWith`, `pick`, `singleton`, `toArray`,
  `toSeq`, `tryPick`, `valueComparer`, `vTryFind`, `vTryPick` and `where`.
* `FlatList.ofArray`, `FlatList.toArray`, `FlatList.toSeq`, `ImmutableList.ofArray`, `ImmutableList.toSeq`,
  `Queue.toSeq` and `Stack.toSeq`.
* The `Seq` module converts between sequences and the collections: `ofFlatList`, `ofHashMap`, `ofHashSet`,
  `ofImmutableList`, `ofQueue`, `ofSortedMap`, `ofSortedSet`, `ofStack`, `toFlatList`, `toHashMap`, `toHashSet`,
  `toImmutableList`, `toQueue`, `toSortedMap`, `toSortedSet` and `toStack`.
* The `net8.0` target, next to `netstandard2.0`.
* Source Link and a symbol package.

### Changed

* `HashMap.filter` returns a sequence of key-value pairs, where it returned a `HashMap`, and takes any such sequence.
* `ImmutableList.ofList` takes an F# list, where it took a sequence.
* `ImmutableList.toArray` takes an `ImmutableList`, where it took an `IImmutableList`.
* `FlatList.removeAll` and `FlatList.removeAllWith` take the items to remove as a sequence, where they took a `FlatList`.
* `HashMap.append`, `ImmutableList.concat` and `ImmutableList.ofSeq` take any type that implements the sequence type
  they took, so their compiled methods have one more type parameter.
* The compiled methods that 1.0.0 had for these eight functions are gone, so code compiled against 1.0.0 that calls them
  has to be compiled again. F# code compiled against 1.0.0 contains the bodies of the inline `HashMap.append`,
  `HashMap.filter` and `ImmutableList.ofSeq`, so for it only the other five functions matter.
* Some type parameters of the `HashMap` and `SortedMap` functions are annotated `notnull`, which matters only to callers
  that check nullness.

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
