using System.Numerics;

namespace McdaToolkit.Core.Abstractions;

/// <summary>
/// Defines a contract for Multi-Criteria Decision Analysis (MCDA) methods
/// that evaluate the alternatives of a decision problem and produce a result
/// containing their scores or preference values.
/// </summary>
/// <typeparam name="TProblem">
/// Type of decision problem the method works on, such as <see cref="CrispMcdaProblem{T}"/>.
/// </typeparam>
/// <typeparam name="TInput">
/// Numeric type used for criterion values and calculations.
/// </typeparam>
/// <typeparam name="TOutput">
/// Type of result returned by the MCDA method.
/// </typeparam>
public interface IMcdaMethod<in TProblem, TInput, TOutput>
    where TProblem : IMcdaProblem<TInput>
    where TInput : struct, IFloatingPointIeee754<TInput>
    where TOutput : IMcdaResult<TInput>
{
    internal TOutput Execute(TProblem problem);
}
