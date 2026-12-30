using System.Numerics;
using McdaToolkit.Core.Abstractions;

namespace McdaToolkit.Fuzzy.Abstractions;

/// <summary>
/// Defines a contract for MCDA methods that evaluate alternatives of a <see cref="FuzzyMcdaProblem{T}"/>.
/// </summary>
/// <typeparam name="TInput">Numeric type of the fuzzy numbers and calculations.</typeparam>
/// <typeparam name="TOutput">Type of result returned by the method.</typeparam>
public interface IFuzzyMcdaMethod<TInput, TOutput>
    where TInput : struct, IFloatingPointIeee754<TInput>
    where TOutput : IMcdaResult<TInput>
{
    internal TOutput Execute(FuzzyMcdaProblem<TInput> problem);
}
