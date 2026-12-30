using System.Numerics;

namespace McdaToolkit.Extensions.Algorithms.Promethee.Result;

/// <summary>
/// Represents each alternative in <see cref="Promethee2MethodResult{T}"/>.
/// </summary>
public readonly record struct Promethee2MethodAlternativeResult<T>
    where T : struct, IFloatingPointIeee754<T>
{
    /// <summary>
    /// Positive (leaving) outranking flow φ⁺: the average preference of this alternative over all the others.
    /// Higher values indicate a stronger alternative.
    /// </summary>
    public T PositiveFlow { get; init; }

    /// <summary>
    /// Negative (entering) outranking flow φ⁻: the average preference of all the other alternatives over this one.
    /// Lower values indicate a weaker opposition, i.e. a better alternative.
    /// </summary>
    public T NegativeFlow { get; init; }

    /// <summary>
    /// Net outranking flow φ = φ⁺ − φ⁻, in the range [−1, 1] when the weights sum to 1.
    /// Higher values indicate a better alternative; PROMETHEE II ranks alternatives by descending net flow.
    /// </summary>
    public T NetFlow { get; init; }
}
