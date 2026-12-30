using System.Numerics;
using McdaToolkit.Core.Abstractions;

namespace McdaToolkit.Extensions.Algorithms.Promethee.Result;

/// <summary>
/// Represents the result of the PROMETHEE II method calculation.
/// </summary>
/// <typeparam name="T">
/// The numeric type used in the calculations. Must implement
/// <see cref="IFloatingPointIeee754{TSelf}"/>.
/// </typeparam>
public sealed record Promethee2MethodResult<T> : IMcdaResult<T>
    where T : struct, IFloatingPointIeee754<T>
{
    /// <summary>
    /// Gets the evaluation results for all analyzed alternatives, in input order.
    /// </summary>
    public required IReadOnlyCollection<Promethee2MethodAlternativeResult<T>> Alternatives { get; init; }

    /// <summary>
    /// Gets the 0-based index of the alternative with the highest net flow.
    /// When several alternatives share the highest net flow (up to rounding errors), the first one is returned.
    /// </summary>
    public required int BestAlternativeIndex { get; init; }
}
