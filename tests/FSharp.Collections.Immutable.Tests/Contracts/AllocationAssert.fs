namespace FSharp.Collections.Immutable.Tests

open System
open Microsoft.VisualStudio.TestTools.UnitTesting

/// <summary>
/// Measures what an action allocates, for the tests that bound the cost of a function.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="M:FSharp.Collections.Immutable.Tests.AllocationAssert.AllocatedBy(Microsoft.FSharp.Core.FSharpFunc{Microsoft.FSharp.Core.Unit,Microsoft.FSharp.Core.Unit})"/>
/// counts the bytes that the current thread allocates, as
/// <see cref="M:System.GC.GetAllocatedBytesForCurrentThread"/> does, so the tests that run in parallel do not disturb each
/// other. It does not see what other threads allocate: a function that hands the work to the thread pool, as the functions of
/// <see cref="T:Microsoft.FSharp.Collections.ArrayModule.Parallel"/> do, allocates on the workers, and only the share of the
/// calling thread is counted.
/// </para>
/// <para>
/// <see cref="M:FSharp.Collections.Immutable.Tests.AllocationAssert.AllocatedByAllThreads(Microsoft.FSharp.Core.FSharpFunc{Microsoft.FSharp.Core.Unit,Microsoft.FSharp.Core.Unit})"/>
/// counts the bytes of every thread of the process, as <see cref="M:System.GC.GetTotalAllocatedBytes(System.Boolean)"/> does,
/// so that a test that uses it must not run beside another one.
/// </para>
/// <para>
/// A limit should leave room for the closures and the enumerators of the action and stay far below what the slow
/// implementation allocates, so that it tells the two apart in a Debug build as well.
/// </para>
/// </remarks>
[<AbstractClass; Sealed>]
type AllocationAssert =

    /// <summary>
    /// The bytes that an action allocates on the current thread when it runs a second time, after the first run has
    /// compiled the code.
    /// </summary>
    /// <param name="action">The action to measure.</param>
    /// <returns>The number of allocated bytes.</returns>
    static member AllocatedBy (action : unit -> unit) : int64 =
        action ()
        let before = GC.GetAllocatedBytesForCurrentThread ()
        action ()
        GC.GetAllocatedBytesForCurrentThread () - before

    /// <summary>
    /// Asserts that an action allocates fewer bytes than a limit on the current thread.
    /// </summary>
    /// <param name="limit">The number of bytes that the action must stay below.</param>
    /// <param name="action">The action to measure.</param>
    /// <param name="message">What the action had to do, as the message of the failure.</param>
    static member LessThan (limit : int64, action : unit -> unit, message : string) =
        Assert.IsLessThan (limit, AllocationAssert.AllocatedBy action, message)

    /// <summary>
    /// The bytes that all the threads of the process allocate while an action runs a second time, after the first run has
    /// compiled the code.
    /// </summary>
    /// <remarks>
    /// The collection before the measurement lets the finalizers of the earlier tests run, so that they do not allocate
    /// inside the measured window. The count is exact, and it includes every other test that runs at the same time: the
    /// test must not be parallelized.
    /// </remarks>
    /// <param name="action">The action to measure.</param>
    /// <returns>The number of allocated bytes.</returns>
    static member AllocatedByAllThreads (action : unit -> unit) : int64 =
        action ()
        GC.Collect ()
        GC.WaitForPendingFinalizers ()
        let before = GC.GetTotalAllocatedBytes true
        action ()
        GC.GetTotalAllocatedBytes true - before

    /// <summary>
    /// Asserts that an action allocates fewer bytes than a limit on all the threads of the process.
    /// </summary>
    /// <param name="limit">The number of bytes that the action must stay below.</param>
    /// <param name="action">The action to measure.</param>
    /// <param name="message">What the action had to do, as the message of the failure.</param>
    static member LessThanOnAllThreads (limit : int64, action : unit -> unit, message : string) =
        Assert.IsLessThan (limit, AllocationAssert.AllocatedByAllThreads action, message)
