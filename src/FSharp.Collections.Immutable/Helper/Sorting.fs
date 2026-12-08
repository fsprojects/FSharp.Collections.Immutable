/// <summary>
/// The descending sorts of the collection modules: the results of the FSharp.Core functions, from the sort of the BCL
/// where the BCL gives them.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="M:Microsoft.FSharp.Collections.ArrayModule.SortDescending``1(``0[])"/> and
/// <see cref="M:Microsoft.FSharp.Collections.ArrayModule.SortByDescending``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},``0[])"/>
/// are inline, so that the F# compiler compiles their comparison for the element type of the caller. A function of a module
/// that wraps them without being inline is compiled with the generic operator, which boxes each element of a value type in
/// each comparison: tens of megabytes for 100 000 integers.
/// </para>
/// <para>
/// Integers, characters and Booleans are the exception: two equal values of these types cannot be told apart, so the
/// ascending sort of the BCL, which takes no comparer and orders them with its own code, followed by a reversal, gives the
/// array of the FSharp.Core function. Every other element type goes to the FSharp.Core function itself, so that the result,
/// the order of the elements that tie, the calls of the projection and the exceptions are its own.
/// </para>
/// <para>
/// The functions are inline, because the public inline functions of the modules call them, and an inline function
/// cannot call an internal function that is not inline.
/// </para>
/// </remarks>
module internal FSharp.Collections.Immutable.Sorting

open System

/// <summary>
/// Sorts an array of Booleans, characters or integers in descending order, in place, with the sort of the BCL.
/// </summary>
/// <remarks>
/// The element type must be one of <see cref="M:FSharp.Collections.Immutable.ElementTypes.isBitwise``1"/>: the sort of the
/// BCL is not stable, and only for these types two equal values cannot be told apart.
/// </remarks>
let inline sortBitwiseDescending (items : 'T array) =
    Array.Sort items
    Array.Reverse items

/// <summary>
/// Returns a new array with the elements of an array in descending order.
/// </summary>
/// <remarks>
/// The result is that of <see cref="M:Microsoft.FSharp.Collections.ArrayModule.SortDescending``1(``0[])"/>.
/// </remarks>
let inline sortDescending (source : 'T array) : 'T array when 'T : comparison =
    if ElementTypes.isBitwise<'T>() then
        let result = Array.copy source
        sortBitwiseDescending result
        result
    else
        Array.sortDescending source

/// <summary>
/// Returns a new array with the elements of an array in descending order of a projection.
/// </summary>
/// <remarks>
/// The result is that of <see cref="M:Microsoft.FSharp.Collections.ArrayModule.SortByDescending``2(Microsoft.FSharp.Core.FSharpFunc{``0,``1},``0[])"/>.
/// The sort of the BCL is not used here: the elements with equal keys are not equal values, and the order of them in the
/// result, and the calls of the projection, are those of the FSharp.Core function.
/// </remarks>
let inline sortByDescending ([<InlineIfLambda>] projection : 'T -> 'Key) (source : 'T array) : 'T array when 'Key : comparison =
    Array.sortByDescending projection source
