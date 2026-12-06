/// <summary>
/// The greatest and the smallest element of an array, found by the BCL where the BCL finds the element of FSharp.Core.
/// </summary>
/// <remarks>
/// <para>
/// The integers have a total order, so that the greatest element is the same value for every algorithm, and the BCL finds
/// it with vector instructions. A floating-point type is not here: F# finds <c>nan</c> neither greater nor smaller than
/// any value, and <see cref="T:System.Linq.Enumerable"/> orders it before every value. <see cref="T:System.Char"/>,
/// <see cref="T:System.Boolean"/>, <see cref="T:System.Decimal"/> and the strings have no vector search in the BCL.
/// </para>
/// <para>
/// The call of the BCL has a cost that the loop of FSharp.Core has not: the first call in a process compiles the vector
/// routine of the BCL, which takes about 10 ms, and each call takes a time that does not depend on the length. On .NET 10
/// with 512-bit vectors that time changes 2 to 4 times with the alignment of the stack of the caller, so that an array has
/// to be long enough to repay the cost in the worst alignment too. Measured against the loop on an AMD Zen 5 core, on
/// .NET 8.0.34 and .NET 10.0.15, with each of the four alignments that a caller can have and the worst of them taken:
/// for 256 bytes of elements the BCL needed up to 2.1 times the time of the loop, for 512 bytes up to 1.1 times, and from
/// 1 KiB at most 0.5 times.
/// </para>
/// <para>
/// The BCL has a vector instruction for the greatest 64-bit integer only with AVX-512VL. Without it, it compares and
/// blends the lanes, which on hardware that has 128-bit vectors only took up to 1.4 times the time of the loop for 1 and
/// 2 KiB. The integers of 8 bytes take the BCL only where the hardware has the instruction.
/// </para>
/// <para>
/// The functions are inline, because the public inline functions of the modules call them, and an inline function
/// cannot call an internal function that is not inline. The runtime folds each comparison of types into a constant for a
/// value type, so that a call that does not take the path of the BCL costs a comparison of lengths.
/// </para>
/// </remarks>
module internal FSharp.Collections.Immutable.Extremes

open System.Linq
open System.Runtime.CompilerServices
open System.Runtime.Intrinsics.X86

// The BCL declares the result of Max and Min as `TSource?`, which F# reads as `'Element | null`, and no integer is null.
// The warning is suppressed here, around the two calls, and nowhere else: the inline functions below are not checked again
// where they are inlined. The result is returned as it is: a cast to the type parameter is a box and a call that unboxes it,
// which the runtime does not remove where the caller is generic.
#nowarn "3261"

/// <summary>
/// Returns the greatest element of a non-empty array of integers, with the vector search of the BCL.
/// </summary>
let inline maxOf<'Element> (items : 'Element array) : 'Element = Enumerable.Max<'Element> items

/// <summary>
/// Returns the smallest element of a non-empty array of integers, with the vector search of the BCL.
/// </summary>
let inline minOf<'Element> (items : 'Element array) : 'Element = Enumerable.Min<'Element> items

#warnon "3261"

/// <summary>
/// Tells whether an array holds at least 1 KiB of elements, from which the BCL took less time than the loop of FSharp.Core
/// in every case that was measured.
/// </summary>
let inline isLongEnough (items : 'T array) : bool = items.Length >= 1024 / Unsafe.SizeOf<'T>()

/// <summary>
/// Tells whether the hardware has a vector instruction for the greatest and the smallest element of an integer of the
/// element type: every integer narrower than 8 bytes has it, and an integer of 8 bytes has it with AVX-512VL.
/// </summary>
let inline hasVectorExtreme<'T> () : bool = Unsafe.SizeOf<'T>() < 8 || Avx512F.VL.IsSupported

/// <summary>
/// Returns the greatest element of an array of integers that the BCL finds faster than the loop, and
/// <see cref="P:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/> for every other array.
/// </summary>
let inline tryMax (items : 'T array) : 'T voption =
    if
        isLongEnough items
        && ElementTypes.isInteger<'T>()
        && hasVectorExtreme<'T>()
    then
        ValueSome (maxOf items)
    else
        ValueNone

/// <summary>
/// Returns the smallest element of an array of integers that the BCL finds faster than the loop, and
/// <see cref="P:Microsoft.FSharp.Core.FSharpValueOption`1.ValueNone"/> for every other array.
/// </summary>
let inline tryMin (items : 'T array) : 'T voption =
    if
        isLongEnough items
        && ElementTypes.isInteger<'T>()
        && hasVectorExtreme<'T>()
    then
        ValueSome (minOf items)
    else
        ValueNone
