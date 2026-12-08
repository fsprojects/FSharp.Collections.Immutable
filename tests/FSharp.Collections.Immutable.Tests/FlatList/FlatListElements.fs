namespace FSharp.Collections.Immutable.Tests

open System
open System.Runtime.InteropServices

/// A check of the flat list against FSharp.Core for one element type, given the generator of the elements and the length
/// of the arrays. The method is generic, so that one body runs for every type, with the element type unknown at compile
/// time.
type internal IElementCheck =

    abstract Run<'T when 'T : comparison> : next : (Random -> 'T) * length : int -> unit

/// A check that needs the equality of the element type alone: some types have no order in F#.
type internal IEqualityCheck =

    abstract Run<'T when 'T : equality> : next : (Random -> 'T) * length : int -> unit

/// An enumeration of bytes, which the runtime searches as the bytes that it holds.
type internal ByteEnum =
    | Low = 0uy
    | Middle = 127uy
    | High = 255uy

/// An enumeration of 16-bit integers: the one size of an enumeration that no other row has.
type internal Int16Enum =
    | Min = -32768s
    | Zero = 0s
    | Max = 32767s

/// An enumeration of characters, which F# can declare. The other values come from the generator of the rows.
type internal CharEnum =
    | Letter = 'a'
    | Nul = '\u0000'

/// An enumeration of 64-bit integers, whose values are not the names that it declares.
type internal LongEnum =
    | Negative = -1L
    | Zero = 0L
    | Huge = 4611686018427387904L

/// An element with a floating-point field: F# finds nan unequal to every value, where the default equality of the BCL
/// finds it equal to itself.
type internal Measured = { Value : float; Label : string }

/// A union with a floating-point case: F# finds a nan inside it unequal to every value.
type internal Reading =
    | Measure of float
    | Count of int
    | Missing

/// <summary>
/// A class that is not sealed, whose <see cref="T:System.IEquatable`1"/> implementation differs from its
/// <see cref="M:System.Object.Equals(System.Object)"/>: F# calls the method for such a type, and the default comparer of
/// the BCL calls the implementation.
/// </summary>
type internal ParityClass (value : int) =

    member _.Value = value

    override _.Equals (other : obj | null) =
        match other with
        | :? ParityClass as other -> other.Value % 2 = value % 2
        | _ -> false

    override _.GetHashCode () = value % 2

    interface IEquatable<ParityClass> with

        member _.Equals (other : ParityClass | null) =
            match other with
            | null -> false
            | other -> other.Value = value

/// An element that is ordered by its key alone: two elements with the same key are told apart by their tags, so the
/// order of the tied elements in a result tells which sorting algorithm ran.
[<CustomComparison; CustomEquality>]
type internal Keyed = {
    Key : int
    Tag : int
} with

    override this.Equals (other : obj | null) =
        match other with
        | :? Keyed as other -> this.Key = other.Key
        | _ -> false

    override this.GetHashCode () = this.Key

    override this.ToString () = $"%d{this.Key}/%d{this.Tag}"

    interface IComparable with

        member this.CompareTo (other : obj | null) =
            match other with
            | :? Keyed as other -> compare this.Key other.Key
            | _ -> invalidArg (nameof other) "A Keyed is expected"

/// The element types and the arrays of them that the tests of the flat list against FSharp.Core run on.
module internal ElementGenerators =

    // The characters that a comparison of a culture composes or ignores, written as numbers: the formatter of the sources
    // turns an escape into the character itself, and several of them cannot be seen in a source file.
    let eAcute = string (char 0x00E9)
    let combiningAcute = string (char 0x0301)
    let softHyphen = string (char 0x00AD)
    let zeroWidthSpace = string (char 0x200B)
    let nul = string (char 0)

    /// The lengths of the arrays: around the width of a vector register of 16, 32 and 64 bytes for the element sizes, and
    /// around the number of bytes from which the BCL finds the greatest and the smallest element.
    let lengths = [|
        0
        1
        2
        3
        4
        5
        7
        8
        9
        15
        16
        17
        31
        32
        33
        63
        64
        65
        127
        128
        129
        255
        256
        257
        511
        512
        513
        1000
        1023
        1024
        1025
    |]

    /// The element types, by the names that the rows show: the integer types, char, bool and the enumerations, which the
    /// BCL searches as the bits that they hold, the types of the BCL whose equality is the equality of F#, Half and
    /// NFloat among them, float and float32, which the BCL searches except for a nan, then the types that keep the code
    /// of FSharp.Core.
    let elementTypes = [|
        "sbyte"
        "byte"
        "int16"
        "uint16"
        "int32"
        "uint32"
        "int64"
        "uint64"
        "nativeint"
        "unativeint"
        "char"
        "bool"
        "DayOfWeek"
        "ByteEnum"
        "LongEnum"
        "decimal"
        "string"
        "DateTime"
        "DateTimeOffset"
        "TimeSpan"
        "Guid"
        "DateOnly"
        "TimeOnly"
        "Half"
        "NFloat"
        "float"
        "float32"
        "int array"
        "int voption"
        "struct (int * float)"
        "record with a float"
        "keyed record"
    |]

    /// Runs a check for the element type with the given name.
    let withElements (name : string) (length : int) (check : IElementCheck) =
        let run (next : Random -> 'T) = check.Run (next, length)

        let edgesOr (edges : 'T array) (other : Random -> 'T) =
            fun (random : Random) ->
                if random.Next 6 = 0 then
                    edges[random.Next edges.Length]
                else
                    other random

        match name with
        | "sbyte" ->
            run (edgesOr [| SByte.MinValue; SByte.MaxValue; 0y; -1y; 1y |] (fun random -> sbyte (random.Next (-128, 128))))
        | "byte" -> run (edgesOr [| Byte.MinValue; Byte.MaxValue; 1uy |] (fun random -> byte (random.Next 256)))
        | "int16" ->
            run (edgesOr [| Int16.MinValue; Int16.MaxValue; 0s; -1s; 1s |] (fun random -> int16 (random.Next (-32768, 32768))))
        | "uint16" -> run (edgesOr [| UInt16.MaxValue; 0us; 1us; 32768us |] (fun random -> uint16 (random.Next 65536)))
        | "int32" ->
            run (
                edgesOr
                    [| Int32.MinValue; Int32.MaxValue; 0; -1; 1 |]
                    (fun random -> random.Next (Int32.MinValue, Int32.MaxValue))
            )
        | "uint32" ->
            run (edgesOr [| UInt32.MaxValue; 0u; 1u; 2147483648u |] (fun random -> uint32 (random.NextInt64 (0L, 4294967296L))))
        | "int64" ->
            run (
                edgesOr
                    [| Int64.MinValue; Int64.MaxValue; 0L; -1L; 1L |]
                    (fun random -> random.NextInt64 (Int64.MinValue, Int64.MaxValue))
            )
        | "uint64" ->
            run (
                edgesOr
                    [| UInt64.MaxValue; 0UL; 1UL; 9223372036854775808UL |]
                    (fun random -> uint64 (random.NextInt64 ()) * 2UL + uint64 (random.Next 2))
            )
        | "nativeint" ->
            run (edgesOr [| 0n; -1n; 1n |] (fun random -> nativeint (random.NextInt64 (Int64.MinValue, Int64.MaxValue))))
        | "unativeint" ->
            run (edgesOr [| 0un; 1un |] (fun random -> unativeint (uint64 (random.NextInt64 ()) * 2UL + uint64 (random.Next 2))))
        | "char" ->
            run (
                edgesOr [| Char.MinValue; Char.MaxValue; '\uD800'; '\uDFFF'; 'a'; 'B' |] (fun random -> char (random.Next 65536))
            )
        | "bool" -> run (fun random -> random.Next 2 = 0)
        | "DayOfWeek" -> run (fun random -> enum<DayOfWeek>(random.Next 7))
        | "ByteEnum" ->
            run (
                edgesOr
                    [| ByteEnum.Low; ByteEnum.Middle; ByteEnum.High |]
                    (fun random -> LanguagePrimitives.EnumOfValue<byte, ByteEnum>(byte (random.Next 256)))
            )
        | "LongEnum" ->
            run (
                edgesOr
                    [| LongEnum.Negative; LongEnum.Zero; LongEnum.Huge |]
                    (fun random ->
                        LanguagePrimitives.EnumOfValue<int64, LongEnum>(random.NextInt64 (Int64.MinValue, Int64.MaxValue))
                    )
            )
        | "Half" ->
            // The nans of different bits and the zeros of both signs are one value for the equality of F#
            run (
                edgesOr
                    [|
                        Half.NaN
                        BitConverter.Int16BitsToHalf 0x7E01s
                        Half.Zero
                        Half.NegativeZero
                        Half.PositiveInfinity
                        Half.NegativeInfinity
                    |]
                    (fun random -> BitConverter.Int16BitsToHalf (int16 (random.Next 65536)))
            )
        | "NFloat" ->
            run (
                edgesOr
                    [|
                        NFloat.NaN
                        NFloat 0.0
                        NFloat -0.0
                        NFloat.PositiveInfinity
                        NFloat.NegativeInfinity
                        NFloat.Epsilon
                    |]
                    (fun random -> NFloat (random.NextDouble () * 200.0 - 100.0))
            )
        | "float" ->
            run (
                edgesOr
                    [| nan; infinity; -infinity; 0.0; -0.0; Double.MaxValue; Double.Epsilon; 1.0 |]
                    (fun random -> random.NextDouble () * 200.0 - 100.0)
            )
        | "float32" ->
            run (
                edgesOr
                    [| Single.NaN; Single.PositiveInfinity; 0.0f; -0.0f; Single.MaxValue; 1.0f |]
                    (fun random -> float32 (random.NextDouble () * 200.0 - 100.0))
            )
        | "decimal" ->
            run (edgesOr [| 0m; 1.0m; 1.00m; -1m; Decimal.MaxValue |] (fun random -> decimal (random.Next (-1000, 1000)) / 7m))
        | "string" ->
            // "B" is before "a" in the ordinal order and after it in the order of a culture. The pool also holds strings that
            // a comparison of a culture finds equal to another one of the pool, where the ordinal comparison does not: an e
            // with an acute accent and an e followed by a combining acute accent are one letter for it, and a soft hyphen is
            // nothing.
            run (
                edgesOr
                    [| Unchecked.defaultof<string>; ""; "a"; "B"; "Z"; "e"; eAcute; "e" + combiningAcute; softHyphen |]
                    (fun random -> String (Array.init (random.Next 4) (fun _ -> char (random.Next (97, 123)))))
            )
        | "DateTime" ->
            // Equal ticks of different kinds are one value
            run (
                edgesOr
                    [| DateTime.MinValue; DateTime.MaxValue |]
                    (fun random -> DateTime (int64 (random.Next 40) * TimeSpan.TicksPerHour, enum<DateTimeKind>(random.Next 3)))
            )
        | "DateTimeOffset" ->
            // The same instant at different offsets is one value
            run (fun random ->
                let instant =
                    DateTime (
                        TimeSpan.TicksPerDay * 366L
                        + int64 (random.Next 40) * TimeSpan.TicksPerHour,
                        DateTimeKind.Utc
                    )
                (DateTimeOffset instant).ToOffset(TimeSpan.FromHours (float (random.Next (-5, 6))))
            )
        | "TimeSpan" ->
            run (
                edgesOr
                    [| TimeSpan.MinValue; TimeSpan.MaxValue; TimeSpan.Zero |]
                    (fun random -> TimeSpan.FromTicks (int64 (random.Next (-5, 6))))
            )
        | "Guid" ->
            run (
                edgesOr
                    [| Guid.Empty |]
                    (fun random -> Guid (random.Next 3, 0s, 0s, 0uy, 0uy, 0uy, 0uy, 0uy, 0uy, 0uy, byte (random.Next 3)))
            )
        | "DateOnly" ->
            run (edgesOr [| DateOnly.MinValue; DateOnly.MaxValue |] (fun random -> DateOnly.FromDayNumber (random.Next 40)))
        | "TimeOnly" ->
            run (
                edgesOr
                    [| TimeOnly.MinValue; TimeOnly.MaxValue |]
                    (fun random -> TimeOnly (int64 (random.Next 40) * TimeSpan.TicksPerMinute))
            )
        | "int array" ->
            // F# equality of arrays is structural, and the default equality of the BCL is the identity of the array
            run (fun random -> Array.init (random.Next 3) (fun _ -> random.Next 3))
        | "int voption" ->
            run (fun random ->
                if random.Next 4 = 0 then
                    ValueNone
                else
                    ValueSome (random.Next 5)
            )
        | "struct (int * float)" ->
            run (fun random -> struct (random.Next 4, (if random.Next 5 = 0 then nan else float (random.Next 4))))
        | "record with a float" ->
            run (fun random -> {
                Value = (if random.Next 4 = 0 then nan else float (random.Next 4))
                Label = string (random.Next 3)
            })
        | "keyed record" ->
            // Few keys, so that the arrays have many elements that tie and are told apart by their tags
            run (fun random -> { Key = random.Next 4; Tag = random.Next 1000 })
        | _ -> invalidArg (nameof name) $"Unknown element type %s{name}"

    /// The element types of the rows of the search that have no order or whose order the other functions need not meet: the
    /// types that must keep the equality of F# although the BCL has a ready search, and the enumerations that F# can declare.
    let equalityElementTypes = [|
        "int16 enum"
        "char enum"
        "obj"
        "Nullable<float>"
        "float option"
        "float voption"
        "float array"
        "union with a float"
        "float list"
        "class with IEquatable different from Equals"
    |]

    /// Runs an equality check for the element type with the given name.
    let withEqualityElements (name : string) (length : int) (check : IEqualityCheck) =
        let run (next : Random -> 'T) = check.Run (next, length)
        let nanOrCount (random : Random) = if random.Next 4 = 0 then nan else float (random.Next 3)

        match name with
        | "int16 enum" ->
            run (fun random -> LanguagePrimitives.EnumOfValue<int16, Int16Enum>(int16 (random.Next (-32768, 32768))))
        | "char enum" -> run (fun random -> LanguagePrimitives.EnumOfValue<char, CharEnum>(char (random.Next 65536)))
        | "obj" ->
            // A boxed nan is unequal to every value for F#, and equal to itself for Object.Equals
            run (fun random ->
                match random.Next 7 with
                | 0 -> box nan
                | 1 -> box (float (random.Next 3))
                | 2 -> box (random.Next 3)
                | 3 -> box (string (random.Next 3))
                | 4 -> null
                | 5 -> box [| random.Next 3 |]
                | _ -> box (Nullable<float>(nanOrCount random))
            )
        | "Nullable<float>" ->
            run (fun random ->
                if random.Next 5 = 0 then
                    Nullable<float>()
                else
                    Nullable<float>(nanOrCount random)
            )
        | "float option" -> run (fun random -> if random.Next 5 = 0 then None else Some (nanOrCount random))
        | "float voption" ->
            run (fun random ->
                if random.Next 5 = 0 then
                    ValueNone
                else
                    ValueSome (nanOrCount random)
            )
        | "float array" -> run (fun random -> Array.init (random.Next 3) (fun _ -> nanOrCount random))
        | "union with a float" ->
            run (fun random ->
                match random.Next 4 with
                | 0 -> Measure nan
                | 1 -> Measure (float (random.Next 3))
                | 2 -> Count (random.Next 3)
                | _ -> Missing
            )
        | "float list" -> run (fun random -> List.init (random.Next 3) (fun _ -> nanOrCount random))
        | "class with IEquatable different from Equals" -> run (fun random -> ParityClass (random.Next 6))
        | _ -> invalidArg (nameof name) $"Unknown element type %s{name}"

    /// The values that the search is asked for: every element, so that it is asked for every position of every array, and
    /// fresh values, which are mostly absent.
    let probes (random : Random) (next : Random -> 'T) (source : 'T array) =
        seq {
            yield! source
            yield! Seq.init 12 (fun _ -> next random)
        }
        |> Seq.toArray

/// <summary>
/// The rows that the test classes of the flat list against FSharp.Core share: the element types and the lengths of the
/// arrays.
/// </summary>
/// <remarks>
/// <see langword="typeof"/> cannot name an F# module, so the sources are the members of a static class. Each read builds
/// its rows again, so that no test sees a row that another one changed.
/// </remarks>
[<AbstractClass; Sealed>]
type BclPathsData =

    /// The lengths of the arrays, as the rows of the tests that run on each.
    static member Lengths = Array.copy ElementGenerators.lengths

    /// Every element type, as the rows of the tests that run on each.
    static member TypeNames = Array.copy ElementGenerators.elementTypes

    /// Every element type, with every length.
    static member Rows = seq {
        for name in ElementGenerators.elementTypes do
            for length in ElementGenerators.lengths do
                struct (name, length)
    }
