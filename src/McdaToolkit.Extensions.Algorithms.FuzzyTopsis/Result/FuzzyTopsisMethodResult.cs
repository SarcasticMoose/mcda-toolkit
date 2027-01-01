using System.Numerics;
using McdaToolkit.Core.Abstractions;

namespace McdaToolkit.Extensions.Algorithms.FuzzyTopsis.Result;

/// <summary>
/// Represents the result of the Fuzzy TOPSIS method calculation.
/// </summary>
/// <typeparam name="T">
/// The numeric type used in the calculations. Must implement
/// <see cref="IFloatingPointIeee754{TSelf}"/>.
/// </typeparam>
public sealed record FuzzyTopsisMethodResult<T> : IMcdaResult<T>
    where T : struct, IFloatingPointIeee754<T>
{
    /// <summary>
    /// Gets the evaluation results for all analyzed alternatives, in input order.
    /// </summary>
    public required IReadOnlyCollection<FuzzyTopsisMethodAlternativeResult<T>> Alternatives { get; init; }

    /// <summary>
    /// Gets the 1-based index of the alternative with the highest closeness coefficient.
    /// When several alternatives share the highest score (up to rounding errors), the first one is returned.
    /// </summary>
    public required int BestAlternativeIndex { get; init; }
}
