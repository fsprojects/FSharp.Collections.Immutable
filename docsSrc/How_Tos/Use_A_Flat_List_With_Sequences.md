---
title: How To use a flat list with sequences
category: How To Guides
categoryindex: 2
index: 3
---

# How To use a flat list with sequences

A `FlatList<'T>` is an `ImmutableArray<'T>`, which is a struct. A function that takes a `seq<'T>` boxes it: the call
allocates one object of 24 bytes on a 64-bit runtime, whatever the length of the flat list, and copies no element. The
boxed flat list implements `IReadOnlyList<'T>`, so `Seq.length`, `Seq.last` and `Seq.toArray` do not enumerate it.

The box is rarely the problem. What matters is how a pipeline reads the elements.

## When every element is read

The functions of `FlatList` work on the array under the flat list. They do not box the flat list and create no
enumerator for it:

``` F#
open FSharp.Collections.Immutable

let numbers = FlatList.init 10_000 id

let total = numbers |> FlatList.sumBy (fun number -> number + 1)
```

Use them when every element is read. A function that returns a flat list, such as `FlatList.map` or `FlatList.filter`,
builds all of it, even when the step after it needs only a few elements.

## When a pipeline stops early

The functions of `Seq` are lazy: a pipeline that needs a few elements reads only those. The flat list is boxed once:

``` F#
let firstFive =
    numbers
    |> Seq.filter (fun number -> number % 2 = 0)
    |> Seq.map (fun number -> number + 1)
    |> Seq.truncate 5
    |> Seq.toFlatList
```

With `FlatList.filter` and `FlatList.map`, the same pipeline builds two flat lists of 5 000 elements first.

## With the methods of LINQ

`System.Linq` has extension methods for `ImmutableArray<'T>`. F# binds a call on a flat list to them, and they read the
array directly:

``` F#
open System.Linq

let firstFiveWithLinq =
    numbers.Where(fun number -> number % 2 = 0).Select(fun number -> number + 1)
    |> Seq.truncate 5
    |> Seq.toFlatList

let hasNegative = numbers.Any (fun number -> number < 0)
```

Only the first call of a chain reads the flat list. The rest work on the iterator that it returns, which is a class.

`Where`, `Select`, `Any`, `All`, `Aggregate` and `ToArray` have a version for `ImmutableArray<'T>`. The other methods,
such as `Sum`, `Count`, `Take` and `OrderBy`, are the methods of `System.Linq.Enumerable`: they take the flat list as
a sequence, so each call boxes it. `Count` then reads the count from the interface that the box implements and
enumerates nothing. `Sum` reads every element through an enumerator object, as `Seq.sum` does, so `FlatList.sum` reads
a flat list faster than both.

## Where a sequence is taken

`FlatList.ofSeq` returns a flat list as it is, without a copy, when the element types are the same. A flat list of
strings that is given as a `seq<obj>` is copied. In `flatList { }`, `yield!` and `for` take a sequence, an array, a flat
list, a memory or a span. They read an array, a flat list or a memory directly, without a box, and they copy the elements
of a span first:

``` F#
let combined = flatList {
    yield! numbers

    for number in FlatList.ofArray [| 1; 2; 3 |] do
        yield number * 10

    yield! seq { 100..102 }
}
```

The compiler chooses the overload of `for` by the type of the source, which must be known where the loop is written. A
function parameter without a type annotation does not compile as the source of a loop, as it does not for `yield!`.
Annotate it:

``` F#
let doubled (items : FlatList<int>) = flatList { for item in items do yield item * 2 }
```
