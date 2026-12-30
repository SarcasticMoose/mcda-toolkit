using MathNet.Numerics.LinearAlgebra;
using McdaToolkit.Core;
using McdaToolkit.Core.Abstractions;
using McdaToolkit.Extensions.Algorithms.Vikor.Result;

namespace McdaToolkit.Extensions.Algorithms.Vikor;

/// <summary>
/// VIKOR (VlseKriterijumska Optimizacija I Kompromisno Resenje) implementation.
/// </summary>
/// <remarks>
/// <para>
/// Expects a normalized decision matrix in which every criterion is of benefit type
/// (the normalization step transforms cost criteria accordingly).
/// </para>
/// <para>
/// Numerical stability:
/// <list type="bullet">
/// <item>A criterion whose range (f* − f⁻) is zero or within rounding noise does not distinguish
/// the alternatives and contributes 0 to S and R, instead of producing 0 / 0 = NaN.</item>
/// <item>If all alternatives share the same S (or R), the corresponding term of Q is 0.</item>
/// <item>Threshold comparisons (acceptable advantage, compromise set) and ties in S / R are evaluated
/// with a relative tolerance, so results do not flip because of rounding errors.</item>
/// <item>Ties in Q are broken by input order, so the result is deterministic.</item>
/// </list>
/// </para>
/// </remarks>
/// <param name="methodParameters">The parameters for the Vikor method.</param>
internal sealed class VikorMethod<T>(VikorMethodParameters<T> methodParameters) : IMcdaMethod<T, VikorMethodResult<T>>
    where T : struct, System.Numerics.IFloatingPointIeee754<T>
{
    /// <summary>
    /// Relative tolerance used for comparisons: 128 units in the last place at 1.0
    /// (≈ 2.8e-14 for <see cref="double"/>, ≈ 1.5e-5 for <see cref="float"/>).
    /// </summary>
    internal static readonly T Tolerance = T.CreateChecked(128) * (T.BitIncrement(T.One) - T.One);

    public VikorMethodResult<T> Execute(McdaProblem<T> problem)
    {
        var alternativesCount = problem.Data.RowCount;
        if (alternativesCount < 2)
        {
            throw new ArgumentException(
                $"VIKOR requires at least 2 alternatives, but {alternativesCount} were provided.",
                nameof(problem));
        }

        var fStar = problem.Data.GetColMax();
        var fMinus = problem.Data.GetColMin();
        var weights = problem.Criteria.Select(x => x.Weight).ToArray();

        var s = Vector<T>.Build.Dense(alternativesCount);
        var r = Vector<T>.Build.Dense(alternativesCount);

        for (int j = 0; j < problem.Data.ColumnCount; j++)
        {
            var range = fStar[j] - fMinus[j];
            if (IsNegligible(range, T.Max(T.Abs(fStar[j]), T.Abs(fMinus[j]))))
            {
                continue;
            }

            for (int i = 0; i < alternativesCount; i++)
            {
                var d = weights[j] * ((fStar[j] - problem.Data[i, j]) / range);
                s[i] += d;
                r[i] = T.Max(r[i], d);
            }
        }

        var sNormalized = NormalizeToUnitRange(s);
        var rNormalized = NormalizeToUnitRange(r);
        var v = methodParameters.V;
        var q = sNormalized.MapIndexed((i, sValue) => v * sValue + (T.One - v) * rNormalized[i]);

        var dq = T.One / (T.CreateChecked(alternativesCount) - T.One);
        var ranking = RankByQ(q);
        var best = ranking[0];
        var second = ranking[1];

        var hasAcceptableAdvantage = !IsLess(q[second] - q[best], dq);
        var hasAcceptableStability = IsMinimum(s[best], s) || IsMinimum(r[best], r);

        return new VikorMethodResult<T>
        {
            DQ = dq,
            Alternatives = [.. Enumerable.Range(0, alternativesCount)
                .Select(i => new VikorMethodAlternativeResult<T>
                {
                    Q = q[i],
                    R = r[i],
                    S = s[i]
                })],
            BestAlternativeIndex = hasAcceptableAdvantage && hasAcceptableStability ? best + 1 : null,
            CompromiseSetIndices = GetCompromiseSet(ranking, q, dq, hasAcceptableAdvantage, hasAcceptableStability)
        };
    }

    /// <summary>
    /// Builds the compromise set (1-based indices, in ranking order):
    /// <list type="bullet">
    /// <item>both conditions hold → { a⁽¹⁾ };</item>
    /// <item>only acceptable stability (C2) fails → { a⁽¹⁾, a⁽²⁾ };</item>
    /// <item>acceptable advantage (C1) fails → { a⁽¹⁾, …, a⁽ᴹ⁾ }, the alternatives with Q(a⁽ᴹ⁾) − Q(a⁽¹⁾) &lt; DQ.</item>
    /// </list>
    /// </summary>
    private static int[] GetCompromiseSet(
        int[] ranking,
        Vector<T> q,
        T dq,
        bool hasAcceptableAdvantage,
        bool hasAcceptableStability)
    {
        if (hasAcceptableAdvantage)
        {
            return hasAcceptableStability
                ? [ranking[0] + 1]
                : [ranking[0] + 1, ranking[1] + 1];
        }

        var qBest = q[ranking[0]];
        return [.. ranking
            .TakeWhile(i => IsLess(q[i] - qBest, dq))
            .Select(i => i + 1)];
    }

    /// <summary>
    /// Maps values linearly onto [0, 1]. When all values are (numerically) equal, returns zeros.
    /// </summary>
    private static Vector<T> NormalizeToUnitRange(Vector<T> values)
    {
        var min = values.Minimum();
        var max = values.Maximum();
        var range = max - min;

        return IsNegligible(range, T.Max(T.Abs(min), T.Abs(max)))
            ? Vector<T>.Build.Dense(values.Count)
            : values.Map(x => (x - min) / range);
    }

    /// <summary>
    /// Indices of alternatives sorted by ascending Q; ties keep input order.
    /// </summary>
    private static int[] RankByQ(Vector<T> q)
    {
        var ranking = Enumerable.Range(0, q.Count).ToArray();
        Array.Sort(ranking, (a, b) =>
        {
            var byQ = q[a].CompareTo(q[b]);
            return byQ != 0 ? byQ : a.CompareTo(b);
        });
        return ranking;
    }

    private static bool IsMinimum(T value, Vector<T> values) => !IsLess(values.Minimum(), value);

    /// <summary>
    /// <paramref name="a"/> &lt; <paramref name="b"/> by more than the tolerance
    /// (relative to the magnitude of the operands, but at least absolute).
    /// </summary>
    private static bool IsLess(T a, T b)
        => b - a > Tolerance * T.Max(T.One, T.Max(T.Abs(a), T.Abs(b)));

    /// <summary>
    /// <paramref name="difference"/> is zero or indistinguishable from rounding noise
    /// relative to <paramref name="magnitude"/>.
    /// </summary>
    private static bool IsNegligible(T difference, T magnitude)
        => T.Abs(difference) <= Tolerance * magnitude;
}
