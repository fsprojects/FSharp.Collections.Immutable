namespace FSharp.Collections.Immutable.Tests

open System
open System.Collections.Generic
open System.Runtime.CompilerServices
open System.Runtime.InteropServices
open Microsoft.VisualStudio.TestTools.UnitTesting

/// The assertions that a result holds the very values that FSharp.Core returns, and not values that their equality finds
/// equal to them.
[<AbstractClass; Sealed>]
type internal ElementAssert =

    /// <summary>
    /// Tells whether two elements are the same value, without boxing them. Floating-point numbers are compared by their
    /// bits and decimals by their scale as well, where their equality finds the zeros of both signs equal, may find a
    /// <c>nan</c> equal to a <c>nan</c>, and does not tell <c>1.0m</c> from <c>1.00m</c>. The elements of a key that tie
    /// are told apart by their tags.
    /// </summary>
    static member IsSame<'T> (expected : 'T, actual : 'T) : bool =
        let mutable left = expected
        let mutable right = actual

        if Type.(=) (typeof<'T>, typeof<float>) then
            BitConverter.DoubleToInt64Bits (Unsafe.As<'T, float> &left) =
                BitConverter.DoubleToInt64Bits (Unsafe.As<'T, float> &right)
        elif Type.(=) (typeof<'T>, typeof<float32>) then
            BitConverter.SingleToInt32Bits (Unsafe.As<'T, float32> &left) =
                BitConverter.SingleToInt32Bits (Unsafe.As<'T, float32> &right)
        elif Type.(=) (typeof<'T>, typeof<Half>) then
            BitConverter.HalfToInt16Bits (Unsafe.As<'T, Half> &left) = BitConverter.HalfToInt16Bits (Unsafe.As<'T, Half> &right)
        elif Type.(=) (typeof<'T>, typeof<NFloat>) then
            BitConverter.DoubleToInt64Bits (Unsafe.As<'T, NFloat> &left).Value =
                BitConverter.DoubleToInt64Bits (Unsafe.As<'T, NFloat> &right).Value
        elif Type.(=) (typeof<'T>, typeof<decimal>) then
            let first = Unsafe.As<'T, decimal> &left
            let second = Unsafe.As<'T, decimal> &right
            first = second && first.Scale = second.Scale
        elif Type.(=) (typeof<'T>, typeof<Keyed>) then
            let first = Unsafe.As<'T, Keyed> &left
            let second = Unsafe.As<'T, Keyed> &right
            first.Key = second.Key && first.Tag = second.Tag
        else
            EqualityComparer<'T>.Default.Equals(expected, actual)

    /// <summary>
    /// The comparison of <see cref="M:FSharp.Collections.Immutable.Tests.ElementAssert.IsSame``1(``0,``0)"/> for the
    /// assertions of sequences, which compare the elements in their order and ask for no hash code.
    /// </summary>
    static member Comparer<'T when 'T : equality> () : IEqualityComparer<'T> =
        HashIdentity.FromFunctions (fun _ -> 0) (fun expected actual -> ElementAssert.IsSame<'T>(expected, actual))

    /// Asserts that two elements are the same value, with a message that shows both: a floating-point number with its
    /// bits, because two nans of different bits print alike.
    static member AreSame (expected : 'T, actual : 'T, message : string) =
        let describe (value : 'T) =
            match box value with
            | :? float as number -> $"%s{string number} (bits %X{BitConverter.DoubleToInt64Bits number})"
            | :? float32 as number -> $"%s{string number} (bits %X{BitConverter.SingleToInt32Bits number})"
            | :? Half as number -> $"%s{string number} (bits %X{BitConverter.HalfToInt16Bits number})"
            | :? NFloat as number -> $"%s{string number} (bits %X{BitConverter.DoubleToInt64Bits number.Value})"
            | _ -> $"%A{value}"

        if not (ElementAssert.IsSame (expected, actual)) then
            Assert.Fail $"%s{message}: expected <%s{describe expected}>, but was <%s{describe actual}>"
