using System.Numerics;

namespace McdaToolkit.Core.Abstractions;

/// <summary>
/// Defines a contract for MCDA methods that evaluate the alternatives of a
/// <see cref="CrispMcdaProblem{T}"/> with crisp criterion values.
/// </summary>
/// <typeparam name="TInput">
/// Numeric type used for criterion values and calculations.
/// </typeparam>
/// <typeparam name="TOutput">
/// Type of result returned by the MCDA method.
/// </typeparam>
public interface ICrispMcdaMethod<TInput, TOutput> : IMcdaMethod<CrispMcdaProblem<TInput>, TInput, TOutput>
    where TInput : struct, IFloatingPointIeee754<TInput>
    where TOutput : IMcdaResult<TInput>;
