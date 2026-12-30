using System.Numerics;
using McdaToolkit.Core.Abstractions;

namespace McdaToolkit.Extensions.Algorithms.Vikor.Result;

/// <summary>
/// Represents the result of the VIKOR method calculation.
/// </summary>
/// <typeparam name="T">
/// The numeric type used in the calculations. Must implement
/// <see cref="IFloatingPointIeee754{TSelf}"/>.
/// </typeparam>
public sealed record VikorMethodResult<T> : IMcdaResult<T>
    where T : struct, IFloatingPointIeee754<T>
{
    /// <summary>
    /// Gets the evaluation results for all analyzed alternatives.
    /// </summary>
    public required IReadOnlyCollection<VikorMethodAlternativeResult<T>> Alternatives { get; init; }

    /// <summary>
    /// Gets the threshold value (DQ) used to determine whether the advantage
    /// of the best-ranked alternative is sufficiently significant.
    /// </summary>
    public required T DQ { get; init; }

    /// <summary>
    /// Gets the 1-based indices of the alternatives that belong to the compromise set, in ranking order (ascending Q).
    /// Contains only the best alternative when both acceptable advantage (C1) and acceptable stability (C2) hold;
    /// the two best alternatives when only C2 fails; otherwise all alternatives whose Q differs from the best by less than <see cref="DQ"/>.
    /// </summary>
    public required IReadOnlyCollection<int> CompromiseSetIndices { get; init; }

    /// <summary>
    /// Gets the 1-based index of the selected best alternative if a unique compromise
    /// solution exists (both acceptable advantage and acceptable stability hold);
    /// otherwise, <see langword="null"/>.
    /// </summary>
    public required int? BestAlternativeIndex { get; init; }
}
