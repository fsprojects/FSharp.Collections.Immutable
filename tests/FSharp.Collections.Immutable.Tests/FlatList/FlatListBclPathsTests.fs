namespace FSharp.Collections.Immutable.Tests

open System
open System.Reflection
open System.Runtime.ExceptionServices
open Microsoft.VisualStudio.TestTools.UnitTesting
open FSharp.Collections.Immutable

/// The checks of the tests of the ways in which a function is called.
module private CallChecks =

    /// <summary>
    /// The module <see cref="T:FSharp.Collections.Immutable.FlatList"/> as C# and reflection see it, to run the compiled
    /// bodies of its inline functions.
    /// </summary>
    let flatListModule =
        typeof<FlatListCE>.Assembly.GetType "FSharp.Collections.Immutable.FlatList"
        |> nonNull

    /// The compiled generic method of the module, for element types.
    let compiled (name : string) (typeArguments : Type array) =
        let definition = nonNull (flatListModule.GetMethod name)
        definition.MakeGenericMethod typeArguments

    /// <summary>
    /// A call that throws the exception of the method that reflection invoked, and not the
    /// <see cref="T:System.Reflection.TargetInvocationException"/> that reflection wraps it into.
    /// </summary>
    let unwrapped (call : unit -> unit) =
        fun () ->
            try
                call ()
            with :? TargetInvocationException as wrapper ->
                ExceptionDispatchInfo.Capture(nonNull wrapper.InnerException).Throw()

    /// <summary>
    /// Asserts that <see cref="M:FSharp.Collections.Immutable.FlatList.Contains``1(``0,System.Collections.Immutable.ImmutableArray{``0})"/>,
    /// <see cref="M:FSharp.Collections.Immutable.FlatList.Max``1(System.Collections.Immutable.ImmutableArray{``0})"/> and
    /// <see cref="M:FSharp.Collections.Immutable.FlatList.Min``1(System.Collections.Immutable.ImmutableArray{``0})"/> give
    /// what the FSharp.Core functions give, at a type that is known here: the calls are compiled for it, and the compiler
    /// selects the code of the element type.
    /// </summary>
    let inline agree (source : 'T array) (absent : 'T) =
        let list = FlatList.ofArray source
        let name = typeof<'T>.Name

        Assert.AreEqual<bool>(
            Array.contains absent source,
            FlatList.contains absent list,
            $"FlatList.contains must not find a value that is absent in %s{name}, length %d{source.Length}"
        )

        for item in source do
            Assert.IsTrue (
                FlatList.contains item list,
                $"FlatList.contains must find an element of %s{name}, length %d{source.Length}"
            )

        if source.Length > 0 then
            ElementAssert.AreSame (
                Array.max source,
                FlatList.max list,
                $"FlatList.max must return what Array.max returns in %s{name}, length %d{source.Length}"
            )

            ElementAssert.AreSame (
                Array.min source,
                FlatList.min list,
                $"FlatList.min must return what Array.min returns in %s{name}, length %d{source.Length}"
            )

    /// Asserts that the compiled bodies of the inline functions give what the FSharp.Core functions give.
    let compiledBodies = {

        new IElementCheck with

            member _.Run<'T when 'T : comparison> (next : Random -> 'T, length : int) =
                let random = Random (length * 7919 + 5)
                let source = Array.init length (fun _ -> next random)
                let list = FlatList.ofArray source
                let max = compiled "Max" [| typeof<'T> |]
                let min = compiled "Min" [| typeof<'T> |]
                let maxBy = compiled "MaxBy" [| typeof<'T>; typeof<'T> |]
                let minBy = compiled "MinBy" [| typeof<'T>; typeof<'T> |]
                let sortDescending = compiled "SortDescending" [| typeof<'T> |]
                let sortByDescending = compiled "SortByDescending" [| typeof<'T>; typeof<'T> |]
                let contains = compiled "Contains" [| typeof<'T> |]
                let name = typeof<'T>.Name
                let identity = box (id : 'T -> 'T)

                for probe in ElementGenerators.probes random next source do
                    Assert.AreEqual<bool>(
                        Array.contains probe source,
                        unbox<bool>(contains.Invoke (null, [| box probe; box list |])),
                        $"The compiled FlatList.Contains must find what Array.contains finds in %s{name}, length %d{length}"
                    )

                Assert.AreSequenceEqual<'T>(
                    Array.sortDescending source,
                    unbox<FlatList<'T>>(sortDescending.Invoke (null, [| box list |])),
                    ElementAssert.Comparer<'T>(),
                    $"The compiled FlatList.SortDescending must return what Array.sortDescending returns in %s{name}, length %d{length}"
                )

                Assert.AreSequenceEqual<'T>(
                    Array.sortByDescending id source,
                    unbox<FlatList<'T>>(sortByDescending.Invoke (null, [| identity; box list |])),
                    ElementAssert.Comparer<'T>(),
                    $"The compiled FlatList.SortByDescending must return what Array.sortByDescending returns in %s{name}, length %d{length}"
                )

                if length = 0 then
                    ExceptionAssert.Same (
                        id,
                        (fun () -> Array.max source |> ignore),
                        unwrapped (fun () -> max.Invoke (null, [| box list |]) |> ignore),
                        $"The compiled FlatList.Max of an empty %s{name} flat list must throw as Array.max does"
                    )

                    ExceptionAssert.Same (
                        id,
                        (fun () -> Array.min source |> ignore),
                        unwrapped (fun () -> min.Invoke (null, [| box list |]) |> ignore),
                        $"The compiled FlatList.Min of an empty %s{name} flat list must throw as Array.min does"
                    )
                else
                    ElementAssert.AreSame (
                        Array.max source,
                        unbox<'T>(max.Invoke (null, [| box list |])),
                        $"The compiled FlatList.Max must return what Array.max returns in %s{name}, length %d{length}"
                    )

                    ElementAssert.AreSame (
                        Array.min source,
                        unbox<'T>(min.Invoke (null, [| box list |])),
                        $"The compiled FlatList.Min must return what Array.min returns in %s{name}, length %d{length}"
                    )

                    ElementAssert.AreSame (
                        Array.maxBy id source,
                        unbox<'T>(maxBy.Invoke (null, [| identity; box list |])),
                        $"The compiled FlatList.MaxBy must return what Array.maxBy returns in %s{name}, length %d{length}"
                    )

                    ElementAssert.AreSame (
                        Array.minBy id source,
                        unbox<'T>(minBy.Invoke (null, [| identity; box list |])),
                        $"The compiled FlatList.MinBy must return what Array.minBy returns in %s{name}, length %d{length}"
                    )
    }

    /// <summary>
    /// Asserts that a default flat list is rejected, as a null array is, by the functions of
    /// <see cref="T:FSharp.Collections.Immutable.FlatList"/> that hand work to the BCL.
    /// </summary>
    let rejectsDefault = {

        new IElementCheck with

            member _.Run<'T when 'T : comparison> (next : Random -> 'T, _ : int) =
                let rejected = Unchecked.defaultof<FlatList<'T>>
                let value = next (Random 7)

                FlatListAssert.RejectsNull ("FlatList.contains", "array", fun () -> FlatList.contains value rejected |> ignore)
                FlatListAssert.RejectsNull ("FlatList.max", "array", fun () -> FlatList.max rejected |> ignore)
                FlatListAssert.RejectsNull ("FlatList.min", "array", fun () -> FlatList.min rejected |> ignore)
                FlatListAssert.RejectsNull ("FlatList.maxBy", "array", fun () -> FlatList.maxBy id rejected |> ignore)
                FlatListAssert.RejectsNull ("FlatList.minBy", "array", fun () -> FlatList.minBy id rejected |> ignore)

                FlatListAssert.RejectsNull (
                    "FlatList.sortDescending",
                    "array",
                    fun () -> FlatList.sortDescending rejected |> ignore
                )

                FlatListAssert.RejectsNull (
                    "FlatList.sortByDescending",
                    "array",
                    fun () -> FlatList.sortByDescending id rejected |> ignore
                )
    }

/// <summary>
/// The functions of <see cref="T:FSharp.Collections.Immutable.FlatList"/> that hand work to the BCL, in the ways in which
/// they can be called: at a type that the caller knows, through their compiled bodies, and with a default flat list.
/// </summary>
/// <remarks>
/// The results of the functions are in the test classes of the search, of the greatest and the smallest element and of the
/// descending sorts.
/// </remarks>
[<TestClass; FlatListTestCategory>]
type FlatListBclPathsTests () =

    /// A few lengths around the vector widths, for the tests that run the compiled bodies.
    static member CompiledRows = seq {
        for name in ElementGenerators.elementTypes do
            for length in [| 0; 1; 7; 8; 9; 31; 32; 33; 63; 64; 65; 512; 1000 |] do
                struct (name, length)
    }

    [<TestMethod; DynamicData(nameof BclPathsData.Lengths, typeof<BclPathsData>)>]
    member _.``contains, max and min agree with Array at a type that the caller knows`` (length : int) =
        let random = Random (length + 11)
        // The type is known where the call is compiled: an integer takes the code of the BCL from a number of bytes of
        // elements, the other types the code of FSharp.Core
        CallChecks.agree (Array.init length (fun _ -> random.Next (-1000, 1000))) 1001
        CallChecks.agree (Array.init length (fun _ -> random.NextInt64 (-1000L, 1000L))) 1001L
        CallChecks.agree (Array.init length (fun _ -> byte (random.Next 255))) 255uy
        CallChecks.agree (Array.init length (fun _ -> uint16 (random.Next 60000))) 65535us
        CallChecks.agree (Array.init length (fun _ -> enum<DayOfWeek>(random.Next 7))) (enum<DayOfWeek> 8)
        CallChecks.agree (Array.init length (fun _ -> float (random.Next (-1000, 1000)) / 8.0)) 1001.0
        CallChecks.agree (Array.init length (fun _ -> string (random.Next 1000))) "absent"

    // C# and reflection call the compiled body of an inline function; the other tests run copies that the F# compiler
    // inlined
    [<TestMethod; DynamicData(nameof FlatListBclPathsTests.CompiledRows)>]
    member _.``the compiled bodies of the inline functions give what Array gives`` (name : string, length : int) =
        ElementGenerators.withElements name length CallChecks.compiledBodies

    [<TestMethod; DynamicData(nameof BclPathsData.TypeNames, typeof<BclPathsData>)>]
    member _.``a default flat list is rejected as a null array is`` (name : string) =
        ElementGenerators.withElements name 1 CallChecks.rejectsDefault
