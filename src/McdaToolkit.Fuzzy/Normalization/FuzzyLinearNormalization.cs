using System.Numerics;
using McdaToolkit.Core;

namespace McdaToolkit.Fuzzy.Normalization;

/// <summary>
/// Linear scale transformation of a fuzzy decision matrix (Chen, 2000). Every normalized rating lies within [0, 1]
/// and every criterion becomes a benefit criterion:
/// <list type="bullet">
/// <item>benefit: r̃ = (l / u⁺, m / u⁺, u / u⁺), where u⁺ is the largest upper value of the column;</item>
/// <item>cost: r̃ = (l⁻ / u, l⁻ / m, l⁻ / l), where l⁻ is the smallest lower value of the column.</item>
/// </list>
/// Relies on the validation: ratings are non-negative, u⁺ &gt; 0 and, for cost criteria, every l &gt; 0.
/// </summary>
internal static class FuzzyLinearNormalization<T>
    where T : struct, IFloatingPointIeee754<T>
{
    public static TriangularFuzzyNumber<T>[,] Normalize(FuzzyMcdaProblem<T> problem)
    {
        var data = problem.Data;
        int rows = data.GetLength(0);
        int cols = data.GetLength(1);
        var result = new TriangularFuzzyNumber<T>[rows, cols];

        for (int j = 0; j < cols; j++)
        {
            if (problem.Criteria[j].Type == CriterionType.Cost)
            {
                var minLower = Column(data, j).Min(x => x.Lower);
                for (int i = 0; i < rows; i++)
                {
                    var x = data[i, j];
                    result[i, j] = new(minLower / x.Upper, minLower / x.Middle, minLower / x.Lower);
                }
            }
            else
            {
                var maxUpper = Column(data, j).Max(x => x.Upper);
                for (int i = 0; i < rows; i++)
                {
                    var x = data[i, j];
                    result[i, j] = new(x.Lower / maxUpper, x.Middle / maxUpper, x.Upper / maxUpper);
                }
            }
        }
        return result;
    }

    private static IEnumerable<TriangularFuzzyNumber<T>> Column(TriangularFuzzyNumber<T>[,] data, int j)
        => Enumerable.Range(0, data.GetLength(0)).Select(i => data[i, j]);
}
