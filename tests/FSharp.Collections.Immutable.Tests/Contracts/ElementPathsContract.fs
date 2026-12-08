namespace FSharp.Collections.Immutable.Tests

open System
open Microsoft.VisualStudio.TestTools.UnitTesting

/// <summary>
/// The functions of a module whose code depends on the element type, for the tests of
/// <see cref="T:FSharp.Collections.Immutable.Tests.ElementPathsContract"/>, which runs them for every element type.
/// </summary>
type IElementOps =

    /// The name of the module, for the messages of the assertions.
    abstract Name : string

    /// Whether the collection that enumerates the items in their order contains the value.
    abstract Contains<'T when 'T : equality> : value : 'T * items : 'T array -> bool

    /// The descending sort of the collection that enumerates the items in their order, as the sorted collection
    /// enumerates its elements.
    abstract SortDescending<'T when 'T : comparison> : items : 'T array -> 'T array

/// <summary>
/// The rows of <see cref="T:FSharp.Collections.Immutable.Tests.ElementPathsContract"/>: the element types of the tests of
/// the flat list, with a few lengths, because no collection but the flat list has a path that depends on the length.
/// </summary>
/// <remarks>
/// <see langword="typeof"/> cannot name an F# module, so the sources are the members of a static class. Each read builds
/// its rows again, so that no test sees a row that another one changed.
/// </remarks>
[<AbstractClass; Sealed>]
type ElementPathsData =

    static let lengths = [| 0; 1; 2; 7; 64 |]

    /// Every element type that has an order, with every length.
    static member Rows = seq {
        for name in ElementGenerators.elementTypes do
            for length in lengths do
                struct (name, length)
    }

    /// Every element type that has equality alone, with every length.
    static member EqualityRows = seq {
        for name in ElementGenerators.equalityElementTypes do
            for length in lengths do
                struct (name, length)
    }

/// The checks of the contract against FSharp.Core.
module private ElementPathChecks =

    /// <summary>
    /// Asserts that the search of the module finds what
    /// <see cref="M:Microsoft.FSharp.Collections.ListModule.Contains``1(``0,Microsoft.FSharp.Collections.FSharpList{``0})"/>
    /// finds.
    /// </summary>
    let private assertFinds<'T when 'T : equality> (ops : IElementOps) (next : Random -> 'T) (length : int) =
        let random = Random (length * 7919 + 11)

        for _ in 1..3 do
            let source = Array.init length (fun _ -> next random)
            let list = List.ofArray source

            for probe in ElementGenerators.probes random next source do
                Assert.AreEqual<bool>(
                    List.contains probe list,
                    ops.Contains (probe, source),
                    $"%s{ops.Name}.contains must find what List.contains finds in %s{typeof<'T>.Name}, length %d{length}"
                )

    let finds (ops : IElementOps) = {

        new IElementCheck with

            member _.Run<'T when 'T : comparison> (next : Random -> 'T, length : int) = assertFinds ops next length
    }

    let findsByEquality (ops : IElementOps) = {

        new IEqualityCheck with

            member _.Run<'T when 'T : equality> (next : Random -> 'T, length : int) = assertFinds ops next length
    }

    /// <summary>
    /// Asserts that the descending sort of the module returns what
    /// <see cref="M:Microsoft.FSharp.Collections.ListModule.SortDescending``1(Microsoft.FSharp.Collections.FSharpList{``0})"/>
    /// returns, the elements that tie in the same order.
    /// </summary>
    let sortedDescending (ops : IElementOps) = {

        new IElementCheck with

            member _.Run<'T when 'T : comparison> (next : Random -> 'T, length : int) =
                let random = Random (length * 7919 + 12)

                for _ in 1..3 do
                    let source = Array.init length (fun _ -> next random)

                    let expected =
                        source
                        |> List.ofArray
                        |> List.sortDescending
                        |> List.toArray

                    Assert.AreSequenceEqual<'T>(
                        expected,
                        ops.SortDescending source,
                        ElementAssert.Comparer<'T>(),
                        $"%s{ops.Name}.sortDescending must return what List.sortDescending returns in %s{typeof<'T>.Name}, length %d{length}"
                    )
    }

/// <summary>
/// The search and the descending sort of a module against the functions of
/// <see cref="T:Microsoft.FSharp.Collections.ListModule"/>, for the element types that the module hands to the BCL and for
/// the types that keep the code of FSharp.Core.
/// </summary>
[<AbstractClass>]
type ElementPathsContract (ops : IElementOps) =

    [<TestMethod; DynamicData(nameof ElementPathsData.Rows, typeof<ElementPathsData>)>]
    member _.``contains finds what List.contains finds`` (name : string, length : int) =
        ElementGenerators.withElements name length (ElementPathChecks.finds ops)

    [<TestMethod; DynamicData(nameof ElementPathsData.EqualityRows, typeof<ElementPathsData>)>]
    member _.``contains finds what List.contains finds, for the types that keep the equality of F#``
        (name : string, length : int)
        =
        ElementGenerators.withEqualityElements name length (ElementPathChecks.findsByEquality ops)

    [<TestMethod>]
    member _.``contains does not find a nan, as List.contains does not`` () =
        // The default equality of the BCL finds a nan equal to a nan, F# does not for a float and a float32
        Assert.IsFalse (ops.Contains (nan, [| nan; 1.0; nan |]), $"%s{ops.Name}.contains must not find a nan among nans")

        Assert.IsFalse (
            ops.Contains (Single.NaN, [| Single.NaN; 1.0f |]),
            $"%s{ops.Name}.contains must not find a float32 nan among nans"
        )

        Assert.IsTrue (ops.Contains (1.0, [| nan; 1.0 |]), $"%s{ops.Name}.contains must find a number among nans")

        // F# compares a Half with its Equals, which finds a nan equal to a nan
        Assert.IsTrue (
            ops.Contains (Half.NaN, [| Half.Zero; Half.NaN |]),
            $"%s{ops.Name}.contains must find a Half nan, as List.contains does"
        )

    [<TestMethod; DynamicData(nameof ElementPathsData.Rows, typeof<ElementPathsData>)>]
    member _.``sortDescending returns what List.sortDescending returns`` (name : string, length : int) =
        ElementGenerators.withElements name length (ElementPathChecks.sortedDescending ops)
