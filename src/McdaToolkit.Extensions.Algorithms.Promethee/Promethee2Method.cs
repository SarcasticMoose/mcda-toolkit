using McdaToolkit.Core;
using McdaToolkit.Core.Abstractions;
using McdaToolkit.Core.Numerics;
using McdaToolkit.Extensions.Algorithms.Promethee.Preference;
using McdaToolkit.Extensions.Algorithms.Promethee.Result;

namespace McdaToolkit.Extensions.Algorithms.Promethee;

/// <summary>
/// PROMETHEE II (Preference Ranking Organization METHod for Enrichment of Evaluations) implementation.
/// </summary>
/// <remarks>
/// <para>
/// Expects a decision matrix in which every criterion is of benefit type
/// (the normalization step transforms cost criteria accordingly).
/// For every ordered pair of alternatives (a, b) the aggregated preference index is
/// π(a, b) = Σⱼ wⱼ · Pⱼ(gⱼ(a) − gⱼ(b)), and the flows are
/// φ⁺(a) = Σ_b π(a, b) / (n − 1), φ⁻(a) = Σ_b π(b, a) / (n − 1), φ(a) = φ⁺(a) − φ⁻(a).
/// </para>
/// <para>
/// Numerical stability:
/// <list type="bullet">
/// <item>A difference that is zero or within rounding noise relative to the compared values is treated as exact
/// indifference, so values equal in exact arithmetic (e.g. 0.1 + 0.2 and 0.3) do not produce a full preference
/// with the usual, U-shape or level functions.</item>
/// <item>Threshold comparisons of the discontinuous functions (U-shape, level) use a relative tolerance,
/// so a difference equal to a threshold in exact arithmetic is not flipped by rounding errors.</item>
/// <item>Preference functions never divide by zero (thresholds are validated) and return 1, never NaN,
/// when subtracting two evaluations overflows to +∞. The Gaussian function avoids underflow of s² and
/// the cancellation in 1 − exp(x).</item>
/// <item>The net preference π(a, b) − π(b, a) is computed once per pair and added to one alternative and subtracted
/// from the other, so the net flow is not obtained by subtracting two nearly equal flows, identical alternatives
/// get identical flows, and the net flows sum to zero up to one rounding per alternative.</item>
/// <item>Flows are accumulated with compensated (Neumaier) summation, so their error does not grow with the number
/// of alternatives.</item>
/// <item>Ties in the net flow (up to the tolerance) are broken by input order, so the result is deterministic.</item>
/// </list>
/// </para>
/// </remarks>
/// <param name="methodParameters">The preference functions of the criteria.</param>
internal sealed class Promethee2Method<T>(Promethee2MethodParameters<T> methodParameters) : ICrispMcdaMethod<T, Promethee2MethodResult<T>>
    where T : struct, System.Numerics.IFloatingPointIeee754<T>
{
    public Promethee2MethodResult<T> Execute(CrispMcdaProblem<T> problem)
    {
        var data = problem.Data;
        var alternativesCount = data.RowCount;
        if (alternativesCount < 2)
        {
            throw new ArgumentException(
                $"PROMETHEE II requires at least 2 alternatives, but {alternativesCount} were provided.",
                nameof(problem));
        }

        var criteriaCount = data.ColumnCount;
        var weights = problem.Criteria.Select(x => x.Weight).ToArray();
        var preferenceFunctions = methodParameters.Resolve(criteriaCount);

        var positive = new CompensatedSum<T>[alternativesCount];
        var negative = new CompensatedSum<T>[alternativesCount];
        var net = new CompensatedSum<T>[alternativesCount];

        for (int a = 0; a < alternativesCount; a++)
        {
            for (int b = a + 1; b < alternativesCount; b++)
            {
                var (piAB, piBA, netAB) = PairwisePreference(a, b);

                positive[a].Add(piAB);
                negative[b].Add(piAB);
                positive[b].Add(piBA);
                negative[a].Add(piBA);
                net[a].Add(netAB);
                net[b].Add(-netAB);
            }
        }

        var denominator = T.CreateChecked(alternativesCount - 1);
        var alternatives = new Promethee2MethodAlternativeResult<T>[alternativesCount];
        for (int i = 0; i < alternativesCount; i++)
        {
            alternatives[i] = new Promethee2MethodAlternativeResult<T>
            {
                PositiveFlow = positive[i].Value / denominator,
                NegativeFlow = negative[i].Value / denominator,
                NetFlow = net[i].Value / denominator
            };
        }

        return new Promethee2MethodResult<T>
        {
            Alternatives = alternatives,
            BestAlternativeIndex = GetBestAlternativeIndex(alternatives)
        };

        // π(a, b), π(b, a) and π(a, b) − π(b, a) for one unordered pair.
        // For every criterion at most one direction has a positive difference, so the other preference is 0.
        (T PiAB, T PiBA, T Net) PairwisePreference(int a, int b)
        {
            var piAB = new CompensatedSum<T>();
            var piBA = new CompensatedSum<T>();
            var netAB = new CompensatedSum<T>();

            for (int j = 0; j < criteriaCount; j++)
            {
                var ga = data[a, j];
                var gb = data[b, j];
                var d = ga - gb;
                if (FloatingPoint<T>.IsNegligible(d, T.Max(T.Abs(ga), T.Abs(gb))))
                {
                    continue;
                }

                if (d > T.Zero)
                {
                    var p = weights[j] * preferenceFunctions[j].Evaluate(d);
                    piAB.Add(p);
                    netAB.Add(p);
                }
                else
                {
                    var p = weights[j] * preferenceFunctions[j].Evaluate(-d);
                    piBA.Add(p);
                    netAB.Add(-p);
                }
            }

            return (piAB.Value, piBA.Value, netAB.Value);
        }
    }

    /// <summary>
    /// 1-based index of the first alternative whose net flow is equal to the maximum up to the tolerance.
    /// </summary>
    private static int GetBestAlternativeIndex(Promethee2MethodAlternativeResult<T>[] alternatives)
    {
        var max = alternatives.Max(x => x.NetFlow);
        return Array.FindIndex(alternatives, x => !FloatingPoint<T>.IsLess(x.NetFlow, max)) + 1;
    }
}
