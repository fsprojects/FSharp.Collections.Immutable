namespace FSharp.Collections.Immutable.Tests

open System
open Microsoft.VisualStudio.TestTools.UnitTesting
open FSharp.Collections.Immutable

/// The data and the limit of the allocation tests.
module private Compared =

    /// What a function may allocate where it boxes none of the 10 000 elements: a few copies of them.
    let boxingLimit = 200_000L

    /// The integers of the allocation tests. A comparison that boxes them allocates two boxes of 24 bytes for each of the
    /// 10 000, 480 KB; a function that copies them allocates 40 KB.
    let integers = Array.init 10_000 (fun index -> (index * 7919) % 10_007)

    /// The floating-point numbers of the allocation tests, as many as the integers: a copy is 80 KB.
    let floats = Array.init 10_000 (fun index -> float ((index * 7919) % 10_007) / 7.0)

    /// The tuples of the allocation tests, which a comparison of a flat list compares in place.
    let tuples = Array.init 10_000 (fun index -> ((index * 7919) % 10_007, index % 3))

    /// The enumerations of the allocation tests.
    let days = Array.init 10_000 (fun index -> enum<DayOfWeek>((index * 7919) % 7))

    /// The dates of the allocation tests.
    let dates =
        Array.init 10_000 (fun index -> DateTime (int64 ((index * 7919) % 10_007) * TimeSpan.TicksPerMinute))

    /// <summary>
    /// Whether the optimizer of the F# compiler is on, measured:
    /// <see cref="M:Microsoft.FSharp.Collections.ArrayModule.Max``1(``0[])"/> is an inline function of FSharp.Core that
    /// this assembly compiles, and it boxes the numbers that it compares exactly when the optimizer is off, as in a Debug
    /// build. The inline functions of the library are compiled at the call site in the same way.
    /// </summary>
    let optimized =
        let allocated = AllocationAssert.AllocatedBy (fun () -> Array.max floats |> ignore)
        allocated < boxingLimit

/// <summary>
/// The functions of <see cref="T:FSharp.Collections.Immutable.FlatList"/> that compare elements or keys box none of the
/// elements that the F# compiler compares in place.
/// </summary>
[<TestClass; FlatListTestCategory>]
type FlatListAllocationTests () =

    /// Asserts that a function boxes none of the elements; the test is inconclusive when the optimizer is off, where an
    /// inline function compares the elements through the generic operator.
    member private _.AssertNoBoxes (action : unit -> unit, message : string) =
        if Compared.optimized then
            AllocationAssert.LessThan (Compared.boxingLimit, action, message)
        else
            Assert.Inconclusive "The comparison of numbers boxes them while the optimizer of the compiler is off"

    [<TestMethod; DataRow "max"; DataRow "min">]
    member this.``max and min allocate no box for an integer or a float in a comparison`` (name : string) =
        // Each call stays at the concrete type: a generic helper would compile the comparison for no type and box
        let isMax = String.Equals (name, "max", StringComparison.Ordinal)
        let integers = FlatList.ofArray Compared.integers
        let floats = FlatList.ofArray Compared.floats
        let ofIntegers () =
            if isMax then
                FlatList.max integers
            else
                FlatList.min integers
        let ofFloats () = if isMax then FlatList.max floats else FlatList.min floats

        let expectedInteger =
            if isMax then
                Array.max Compared.integers
            else
                Array.min Compared.integers

        let expectedFloat =
            if isMax then
                Array.max Compared.floats
            else
                Array.min Compared.floats

        Assert.AreEqual<int>(expectedInteger, ofIntegers (), $"FlatList.%s{name} must return the same integer as Array.%s{name}")
        Assert.AreEqual<float>(expectedFloat, ofFloats (), $"FlatList.%s{name} must return the same float as Array.%s{name}")

        // An integer takes the path of the BCL, which boxes nothing in any build
        AllocationAssert.LessThan (
            Compared.boxingLimit,
            (fun () -> ofIntegers () |> ignore),
            $"FlatList.%s{name} of 10 000 integers must not box them in the comparisons"
        )

        this.AssertNoBoxes (
            (fun () -> ofFloats () |> ignore),
            $"FlatList.%s{name} of 10 000 floats must not box them in the comparisons"
        )

    [<TestMethod; DataRow "maxBy"; DataRow "minBy">]
    member this.``maxBy and minBy allocate no box for a key in a comparison`` (name : string) =
        let isMax = String.Equals (name, "maxBy", StringComparison.Ordinal)
        let extreme = if isMax then "greatest" else "smallest"
        let integers = FlatList.ofArray Compared.integers

        let ofIntegers () =
            if isMax then
                FlatList.maxBy (fun item -> -item) integers
            else
                FlatList.minBy (fun item -> -item) integers

        let expected =
            if isMax then
                Array.maxBy (fun item -> -item) Compared.integers
            else
                Array.minBy (fun item -> -item) Compared.integers

        Assert.AreEqual<int>(
            expected,
            ofIntegers (),
            $"FlatList.%s{name} must return the first element with the %s{extreme} result"
        )

        this.AssertNoBoxes (
            (fun () -> ofIntegers () |> ignore),
            $"FlatList.%s{name} of 10 000 integers must not box the keys in the comparisons"
        )

    [<TestMethod>]
    member this.``sortDescending allocates no box for an element that F# compares in place`` () =
        let integers = FlatList.ofArray Compared.integers

        // An integer is sorted by the BCL, which boxes nothing in any build, and the allocation is the copy of the array
        AllocationAssert.LessThan (
            Compared.boxingLimit,
            (fun () -> FlatList.sortDescending integers |> ignore),
            "FlatList.sortDescending of 10 000 integers must not box them in the comparisons"
        )

        let floats = FlatList.ofArray Compared.floats
        let tuples = FlatList.ofArray Compared.tuples
        let days = FlatList.ofArray Compared.days
        let dates = FlatList.ofArray Compared.dates

        this.AssertNoBoxes (
            (fun () -> FlatList.sortDescending floats |> ignore),
            "FlatList.sortDescending of 10 000 floats must not box them in the comparisons"
        )

        this.AssertNoBoxes (
            (fun () -> FlatList.sortDescending tuples |> ignore),
            "FlatList.sortDescending of 10 000 tuples must not box them in the comparisons"
        )

        this.AssertNoBoxes (
            (fun () -> FlatList.sortDescending days |> ignore),
            "FlatList.sortDescending of 10 000 enumerations must not box them in the comparisons"
        )

        this.AssertNoBoxes (
            (fun () -> FlatList.sortDescending dates |> ignore),
            "FlatList.sortDescending of 10 000 dates must not box them in the comparisons"
        )

    [<TestMethod>]
    member this.``sortByDescending allocates no box for a key that F# compares in place`` () =
        let integers = FlatList.ofArray Compared.integers
        let floats = FlatList.ofArray Compared.floats

        this.AssertNoBoxes (
            (fun () ->
                FlatList.sortByDescending (fun item -> item % 1000) integers
                |> ignore
            ),
            "FlatList.sortByDescending of 10 000 integers must not box the keys in the comparisons"
        )

        this.AssertNoBoxes (
            (fun () ->
                FlatList.sortByDescending (fun item -> -item) floats
                |> ignore
            ),
            "FlatList.sortByDescending of 10 000 floats must not box the keys in the comparisons"
        )

        this.AssertNoBoxes (
            (fun () ->
                FlatList.sortByDescending (fun item -> (item % 10, item % 1000)) integers
                |> ignore
            ),
            "FlatList.sortByDescending of 10 000 integers by a tuple must not box the keys in the comparisons"
        )

/// <summary>
/// <see cref="M:FSharp.Collections.Immutable.FlatList.Parallel.Max``1(System.Collections.Immutable.ImmutableArray{``0})"/>,
/// <see cref="M:FSharp.Collections.Immutable.FlatList.Parallel.Min``1(System.Collections.Immutable.ImmutableArray{``0})"/>,
/// <see cref="M:FSharp.Collections.Immutable.FlatList.Parallel.MaxBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},System.Collections.Immutable.ImmutableArray{``0})"/>
/// and <see cref="M:FSharp.Collections.Immutable.FlatList.Parallel.MinBy``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},System.Collections.Immutable.ImmutableArray{``0})"/>
/// box none of the elements in their comparisons.
/// </summary>
[<TestClass; FlatListTestCategory; ParallelTestCategory>]
type FlatListParallelAllocationTests () =

    /// <summary>
    /// The workers of <see cref="T:Microsoft.FSharp.Collections.ArrayModule.Parallel"/> compare the elements on threads
    /// of their own, so the bytes of every thread count, and no other test may allocate while the action runs.
    /// </summary>
    [<TestMethod; DoNotParallelize>]
    member _.``max, min, maxBy and minBy allocate no box for a float in a comparison`` () =
        if Compared.optimized then
            let floats = FlatList.ofArray Compared.floats

            AllocationAssert.LessThanOnAllThreads (
                Compared.boxingLimit,
                (fun () -> FlatList.Parallel.max floats |> ignore),
                "FlatList.Parallel.max of 10 000 floats must not box them in the comparisons"
            )

            AllocationAssert.LessThanOnAllThreads (
                Compared.boxingLimit,
                (fun () -> FlatList.Parallel.min floats |> ignore),
                "FlatList.Parallel.min of 10 000 floats must not box them in the comparisons"
            )

            AllocationAssert.LessThanOnAllThreads (
                Compared.boxingLimit,
                (fun () -> FlatList.Parallel.maxBy (fun item -> -item) floats |> ignore),
                "FlatList.Parallel.maxBy of 10 000 floats must not box the keys in the comparisons"
            )

            AllocationAssert.LessThanOnAllThreads (
                Compared.boxingLimit,
                (fun () -> FlatList.Parallel.minBy (fun item -> -item) floats |> ignore),
                "FlatList.Parallel.minBy of 10 000 floats must not box the keys in the comparisons"
            )
        else
            Assert.Inconclusive "The comparison of numbers boxes them while the optimizer of the compiler is off"
