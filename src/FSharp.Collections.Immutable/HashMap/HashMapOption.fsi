/// <summary>
/// The functions of <see cref="T:FSharp.Collections.Immutable.HashMap"/> that take or return an optional
/// value, with <see cref="T:Microsoft.FSharp.Core.FSharpOption`1"/> instead of
/// <see cref="T:Microsoft.FSharp.Core.FSharpValueOption`1"/>.
/// </summary>
/// <remarks>
/// After <c>open FSharp.Collections.Immutable.Option</c>, these functions shadow the default ones, and the other functions
/// of the default module stay available. Each function has the signature of the function with the same
/// name in <see cref="T:Microsoft.FSharp.Collections.MapModule"/> where that module has one.
/// </remarks>
[<RequireQualifiedAccess>]
module FSharp.Collections.Immutable.Option.HashMap

open FSharp.Collections.Immutable

// ---- Access ----

/// <summary>
/// Returns the value of a key, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> when the hash map has no
/// binding of the key.
/// </summary>
/// <param name="key">The key to find.</param>
/// <param name="table">The input hash map.</param>
/// <returns>The value of the key, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="table"/> is <see langword="null"/>.</exception>
/// <remarks>O(log n).</remarks>
[<CompiledName "TryFind">]
val tryFind : key : 'Key -> table : HashMap<'Key, 'Value> -> 'Value option

/// <summary>
/// Returns the key of the hash map that equals a key in the key comparer, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="key">The key to find.</param>
/// <param name="table">The input hash map.</param>
/// <returns>
/// The key that the hash map holds, which can differ from the given one, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="table"/> is <see langword="null"/>.</exception>
/// <remarks>
/// O(log n). The function wraps <see cref="M:System.Collections.Immutable.ImmutableDictionary`2.TryGetKey(`0,`0@)"/>.
/// </remarks>
[<CompiledName "TryGetKey">]
val tryGetKey : key : 'Key -> table : HashMap<'Key, 'Value> -> 'Key option

// ---- Search ----

/// <summary>
/// Returns the first value, in the order of enumeration, that the chooser returns for the bindings.
/// </summary>
/// <param name="chooser">
/// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> to go on.
/// </param>
/// <param name="table">The input hash map.</param>
/// <returns>The first chosen value.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="table"/> is <see langword="null"/>.</exception>
/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">
/// Thrown when the chooser returns <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> for every binding.
/// </exception>
/// <remarks>O(n).</remarks>
[<CompiledName "Pick">]
val pick : chooser : ('Key -> 'Value -> 'U option) -> table : HashMap<'Key, 'Value> -> 'U

/// <summary>
/// Returns the key of the first binding, in the order of enumeration, that satisfies the predicate, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="predicate">The function to test the bindings.</param>
/// <param name="table">The input hash map.</param>
/// <returns>
/// The key of the first binding that satisfies the predicate, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="table"/> is <see langword="null"/>.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "TryFindKey">]
val tryFindKey : predicate : ('Key -> 'Value -> bool) -> table : HashMap<'Key, 'Value> -> 'Key option

/// <summary>
/// Returns the first value, in the order of enumeration, that the chooser returns for the bindings, or
/// <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.
/// </summary>
/// <param name="chooser">
/// The function that returns a value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> to go on.
/// </param>
/// <param name="table">The input hash map.</param>
/// <returns>The first chosen value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="table"/> is <see langword="null"/>.</exception>
/// <remarks>O(n).</remarks>
[<CompiledName "TryPick">]
val tryPick : chooser : ('Key -> 'Value -> 'U option) -> table : HashMap<'Key, 'Value> -> 'U option

// ---- Transformation ----

/// <summary>
/// Returns a hash map with the binding of a key changed by a function of its current value.
/// </summary>
/// <param name="key">The key.</param>
/// <param name="f">
/// The function that takes the current value or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/>, and returns the
/// new value or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> to remove the binding.
/// </param>
/// <param name="table">The input hash map.</param>
/// <returns>The hash map with the changed binding; the input itself when nothing changes.</returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="table"/> is <see langword="null"/>.</exception>
/// <remarks>
/// O(log n). When <paramref name="f"/> returns a value that the value comparer of the hash map finds equal to the current
/// value, the binding stays as it is, its key included, as in
/// <see cref="M:System.Collections.Immutable.ImmutableDictionary`2.SetItem(`0,`1)"/>.
/// </remarks>
[<CompiledName "Change">]
val change : key : 'Key -> f : ('Value option -> 'Value option) -> table : HashMap<'Key, 'Value> -> HashMap<'Key, 'Value>

/// <summary>
/// Returns a hash map of the values that the chooser returns for the bindings, under their keys.
/// </summary>
/// <param name="chooser">
/// The function that returns the new value, or <see cref="T:Microsoft.FSharp.Core.FSharpOption`1.None"/> to drop the
/// binding.
/// </param>
/// <param name="table">The input hash map.</param>
/// <returns>
/// The hash map of the chosen values, with the key comparer of the input and the default comparer of the new values.
/// </returns>
/// <exception cref="T:System.ArgumentNullException">Thrown when <paramref name="table"/> is <see langword="null"/>.</exception>
/// <remarks>O(n log n).</remarks>
[<CompiledName "Choose">]
val choose : chooser : ('Key -> 'Value -> 'U option) -> table : HashMap<'Key, 'Value> -> HashMap<'Key, 'U>
