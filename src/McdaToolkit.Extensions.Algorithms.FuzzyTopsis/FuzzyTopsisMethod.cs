using McdaToolkit.Core.Numerics;
using McdaToolkit.Extensions.Algorithms.FuzzyTopsis.Result;
using McdaToolkit.Fuzzy;
using McdaToolkit.Fuzzy.Abstractions;
using McdaToolkit.Fuzzy.Normalization;

namespace McdaToolkit.Extensions.Algorithms.FuzzyTopsis;

/// <summary>
/// Fuzzy TOPSIS as defined by C.-T. Chen, "Extensions of the TOPSIS for group decision-making under fuzzy
/// environment", Fuzzy Sets and Systems 114 (2000) 1–9.
/// </summary>
/// <remarks>
/// <para>
/// Steps: linear fuzzy normalization (every criterion becomes a benefit criterion with ratings in [0, 1]);
/// weighted normalized ratings ṽᵢⱼ = r̃ᵢⱼ ⊗ w̃ⱼ; fuzzy positive ideal solution (1, 1, 1) and fuzzy negative ideal
/// solution (0, 0, 0) for every criterion; distances Dᵢ⁺ = Σⱼ d(ṽᵢⱼ, (1, 1, 1)) and Dᵢ⁻ = Σⱼ d(ṽᵢⱼ, (0, 0, 0)) with the
/// vertex distance d; closeness coefficient CCᵢ = Dᵢ⁻ / (Dᵢ⁺ + Dᵢ⁻).
/// </para>
/// <para>
/// Numerical stability:
/// <list type="bullet">
/// <item>Weighted ratings lie within [0, 1], and the vertex distance is computed with scaled differences,
/// so nothing can overflow or underflow.</item>
/// <item>By the triangle inequality d(ṽ, 1̃) + d(ṽ, 0̃) ≥ d(1̃, 0̃) = 1, so Dᵢ⁺ + Dᵢ⁻ is at least the number of criteria
/// and the closeness coefficient never divides by zero.</item>
/// <item>The distances are summed with compensated summation.</item>
/// <item>Scores equal up to rounding errors (128 ulp) count as a tie, which is resolved by input order.</item>
/// </list>
/// </para>
/// </remarks>
internal sealed class FuzzyTopsisMethod<T> : IFuzzyMcdaMethod<T, FuzzyTopsisMethodResult<T>>
    where T : struct, System.Numerics.IFloatingPointIeee754<T>
{
    private static readonly TriangularFuzzyNumber<T> PositiveIdeal = TriangularFuzzyNumber<T>.Crisp(T.One);
    private static readonly TriangularFuzzyNumber<T> NegativeIdeal = TriangularFuzzyNumber<T>.Crisp(T.Zero);

    public FuzzyTopsisMethodResult<T> Execute(FuzzyMcdaProblem<T> problem)
    {
        var normalized = FuzzyLinearNormalization<T>.Normalize(problem);
        int rows = normalized.GetLength(0);
        int cols = normalized.GetLength(1);

        var alternatives = new FuzzyTopsisMethodAlternativeResult<T>[rows];
        for (int i = 0; i < rows; i++)
        {
            var dPlus = new CompensatedSum<T>();
            var dMinus = new CompensatedSum<T>();
            for (int j = 0; j < cols; j++)
            {
                var weighted = normalized[i, j] * problem.Criteria[j].Weight;
                dPlus.Add(TriangularFuzzyNumber<T>.VertexDistance(weighted, PositiveIdeal));
                dMinus.Add(TriangularFuzzyNumber<T>.VertexDistance(weighted, NegativeIdeal));
            }

            alternatives[i] = new FuzzyTopsisMethodAlternativeResult<T>
            {
                DistanceToIdeal = dPlus.Value,
                DistanceToAntiIdeal = dMinus.Value,
                Score = dMinus.Value / (dPlus.Value + dMinus.Value)
            };
        }

        return new FuzzyTopsisMethodResult<T>
        {
            Alternatives = alternatives,
            BestAlternativeIndex = GetBestAlternativeIndex(alternatives)
        };
    }

    /// <summary>
    /// 1-based index of the first alternative whose score is equal to the highest score up to the tolerance,
    /// so scores that are tied in exact arithmetic are resolved by input order and not by rounding noise.
    /// </summary>
    private static int GetBestAlternativeIndex(FuzzyTopsisMethodAlternativeResult<T>[] alternatives)
    {
        var max = alternatives.Max(x => x.Score);
        return Array.FindIndex(alternatives, x => !FloatingPoint<T>.IsLess(x.Score, max)) + 1;
    }
}
