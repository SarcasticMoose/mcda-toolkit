using System.Numerics;
using MathNet.Numerics.LinearAlgebra;
using McdaToolkit.Core;

namespace McdaToolkit.Fuzzy.Defuzzification;

/// <summary>Turns a <see cref="FuzzyMcdaProblem{T}"/> into a <see cref="CrispMcdaProblem{T}"/>.</summary>
internal static class FuzzyProblemDefuzzifier<T>
    where T : struct, IFloatingPointIeee754<T>
{
    /// <summary>
    /// Defuzzifies every rating and weight with <paramref name="method"/>. The weights are then divided by their sum,
    /// so they keep their ratios and add up to 1 as crisp weights must. Names and criterion types are kept.
    /// </summary>
    /// <remarks>
    /// When every weight defuzzifies to 0 the weights are left unchanged, and the crisp validation reports that
    /// they do not sum to 1.
    /// </remarks>
    public static CrispMcdaProblem<T> ToCrisp(FuzzyMcdaProblem<T> problem, DefuzzificationMethod method)
    {
        Func<TriangularFuzzyNumber<T>, T> defuzzify = method switch
        {
            DefuzzificationMethod.Centroid => x => x.Centroid(),
            DefuzzificationMethod.GradedMean => x => x.GradedMean(),
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Unknown defuzzification method."),
        };

        int rows = problem.Data.GetLength(0);
        int cols = problem.Data.GetLength(1);
        var data = Matrix<T>.Build.Dense(rows, cols, (i, j) => defuzzify(problem.Data[i, j]));

        var weights = new T[problem.Criteria.Length];
        var sum = T.Zero;
        for (int j = 0; j < weights.Length; j++)
        {
            weights[j] = defuzzify(problem.Criteria[j].Weight);
            sum += weights[j];
        }

        var criteria = new CrispCriterionDefinition<T>[weights.Length];
        for (int j = 0; j < criteria.Length; j++)
        {
            var weight = T.IsZero(sum) ? weights[j] : weights[j] / sum;
            criteria[j] = CrispCriterionDefinition<T>.Create(problem.Criteria[j].Name, problem.Criteria[j].Type, weight);
        }

        return CrispMcdaProblem<T>.Create(data, criteria);
    }
}
