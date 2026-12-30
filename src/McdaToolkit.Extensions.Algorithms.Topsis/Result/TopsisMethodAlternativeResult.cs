using System.Numerics;

namespace McdaToolkit.Extensions.Algorithms.Topsis.Result;

/// <summary>
/// Represents each alternative in <see cref="TopsisMethodResult{T}"/>.
/// </summary>
public readonly record struct TopsisMethodAlternativeResult<T>
    where T : struct, IFloatingPointIeee754<T>
{
    /// <summary>
    /// Euclidean distance between the weighted alternative and the positive ideal solution (D+).
    /// Lower values indicate the alternative is closer to the best possible performance.
    /// </summary>
    public T DistanceToIdeal { get; init; }

    /// <summary>
    /// Euclidean distance between the weighted alternative and the negative ideal solution (D−).
    /// Higher values indicate the alternative is further from the worst possible performance.
    /// </summary>
    public T DistanceToAntiIdeal { get; init; }

    /// <summary>
    /// Relative closeness coefficient C = D− / (D+ + D−), in the range [0, 1].
    /// Higher values indicate a better alternative.
    /// </summary>
    public T Score { get; init; }
}
