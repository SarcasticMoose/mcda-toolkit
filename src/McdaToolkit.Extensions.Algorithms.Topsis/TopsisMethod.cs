using MathNet.Numerics.LinearAlgebra;
using McdaToolkit.Core;
using McdaToolkit.Core.Abstractions;
using McdaToolkit.Core.Numerics;
using McdaToolkit.Extensions.Algorithms.Topsis.Result;

namespace McdaToolkit.Extensions.Algorithms.Topsis;

/// <summary>
/// TOPSIS (Technique for Order of Preference by Similarity to Ideal Solution) implementation.
/// </summary>
/// <remarks>
/// <para>
/// Expects a normalized decision matrix in which every criterion is of benefit type
/// (the normalization step transforms cost criteria accordingly).
/// </para>
/// <para>
/// Numerical stability:
/// <list type="bullet">
/// <item>Euclidean distances are computed with a scaled sum of squares (as in BLAS <c>nrm2</c>),
/// so squaring the differences can neither overflow nor underflow, regardless of the magnitude of the data.</item>
/// <item>When an alternative coincides with both ideal solutions (D+ = D− = 0, i.e. all alternatives are identical),
/// the closeness coefficient is defined as 1/2 instead of producing NaN.</item>
/// <item>Scores equal up to rounding errors (128 ulp) count as a tie, which is resolved by input order.</item>
/// </list>
/// </para>
/// </remarks>
internal sealed class TopsisMethod<T> : ICrispMcdaMethod<T, TopsisMethodResult<T>>
    where T : struct, System.Numerics.IFloatingPointIeee754<T>
{
    public TopsisMethodResult<T> Execute(CrispMcdaProblem<T> problem)
    {
        var weights = problem.Criteria.Select(x => x.Weight).ToArray();
        var weightedMatrix = problem.Data.MapIndexed((_, j, value) => weights[j] * value);

        var idealBest = weightedMatrix.GetColMax();
        var idealWorst = weightedMatrix.GetColMin();

        var alternatives = new TopsisMethodAlternativeResult<T>[weightedMatrix.RowCount];

        for (int i = 0; i < weightedMatrix.RowCount; i++)
        {
            var row = weightedMatrix.Row(i);
            var dPlus = EuclideanDistance(row, idealBest);
            var dMinus = EuclideanDistance(row, idealWorst);

            alternatives[i] = new TopsisMethodAlternativeResult<T>
            {
                DistanceToIdeal = dPlus,
                DistanceToAntiIdeal = dMinus,
                Score = ClosenessCoefficient(dPlus, dMinus)
            };
        }

        return new TopsisMethodResult<T>
        {
            Alternatives = alternatives,
            BestAlternativeIndex = GetBestAlternativeIndex(alternatives)
        };
    }

    /// <summary>
    /// 1-based index of the first alternative whose score is equal to the highest score up to the tolerance,
    /// so scores that are tied in exact arithmetic are resolved by input order and not by rounding noise.
    /// </summary>
    private static int GetBestAlternativeIndex(TopsisMethodAlternativeResult<T>[] alternatives)
    {
        var max = alternatives.Max(x => x.Score);
        return Array.FindIndex(alternatives, x => !FloatingPoint<T>.IsLess(x.Score, max)) + 1;
    }

    /// <summary>
    /// Computes C = D− / (D+ + D−). Both distances are non-negative, so the sum involves no cancellation;
    /// the only degenerate case is 0 / 0, which is resolved to the neutral value 1/2.
    /// </summary>
    private static T ClosenessCoefficient(T dPlus, T dMinus)
    {
        var sum = dPlus + dMinus;
        return T.IsZero(sum)
            ? T.One / (T.One + T.One)
            : dMinus / sum;
    }

    /// <summary>
    /// Computes ‖a − b‖₂ without intermediate overflow or underflow.
    /// Every difference is divided by the largest absolute difference before squaring,
    /// so the squared terms lie in [0, 1] and the result is rescaled at the end:
    /// ‖d‖₂ = max|dᵢ| · √(Σ (dᵢ / max|dᵢ|)²).
    /// </summary>
    private static T EuclideanDistance(Vector<T> a, Vector<T> b)
    {
        var scale = T.Zero;
        for (int i = 0; i < a.Count; i++)
        {
            scale = T.Max(scale, T.Abs(a[i] - b[i]));
        }

        if (T.IsZero(scale))
        {
            return T.Zero;
        }

        var sumOfSquares = T.Zero;
        for (int i = 0; i < a.Count; i++)
        {
            var ratio = (a[i] - b[i]) / scale;
            sumOfSquares += ratio * ratio;
        }
        return scale * T.Sqrt(sumOfSquares);
    }
}
