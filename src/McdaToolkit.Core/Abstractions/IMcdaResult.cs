using System.Numerics;

namespace McdaToolkit.Core.Abstractions;

/// <summary>
/// Represents the result of an MCDA (Multi-Criteria Decision Analysis) problem.
/// </summary>
/// <typeparam name="TInput">The type of the result values.</typeparam>
public interface IMcdaResult<TInput>
    where TInput : struct, IFloatingPointIeee754<TInput>
{
}
