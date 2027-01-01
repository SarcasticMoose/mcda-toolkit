using System.Numerics;

namespace McdaToolkit.Extensions.Algorithms.FuzzyTopsis.Result;

/// <summary>
/// Represents each alternative in <see cref="FuzzyTopsisMethodResult{T}"/>.
/// </summary>
public readonly record struct FuzzyTopsisMethodAlternativeResult<T>
    where T : struct, IFloatingPointIeee754<T>
{
    /// <summary>
    /// Sum of vertex distances between the weighted normalized ratings and the fuzzy positive ideal solution (D+).
    /// Lower values indicate the alternative is closer to the best possible performance.
    /// </summary>
    public T DistanceToIdeal { get; init; }

    /// <summary>
    /// Sum of vertex distances between the weighted normalized ratings and the fuzzy negative ideal solution (D−).
    /// Higher values indicate the alternative is further from the worst possible performance.
    /// </summary>
    public T DistanceToAntiIdeal { get; init; }

    /// <summary>
    /// Closeness coefficient CC = D− / (D+ + D−), in the range [0, 1].
    /// Higher values indicate a better alternative.
    /// </summary>
    public T Score { get; init; }
}
