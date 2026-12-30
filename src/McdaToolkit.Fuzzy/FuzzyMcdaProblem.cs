using System.Numerics;

namespace McdaToolkit.Fuzzy;

/// <summary>Represents a fuzzy MCDA problem: a decision matrix of triangular fuzzy numbers paired with criterion definitions.</summary>
public sealed record FuzzyMcdaProblem<T>
    where T : struct, IFloatingPointIeee754<T>
{
    internal FuzzyMcdaProblem(TriangularFuzzyNumber<T>[,] data, FuzzyCriterionDefinition<T>[] criteria)
    {
        Data = data;
        Criteria = criteria;
    }

    /// <summary>Fuzzy decision matrix where rows are alternatives and columns are criteria.</summary>
    public TriangularFuzzyNumber<T>[,] Data { get; }

    /// <summary>Criteria definitions including type and fuzzy weight for each column.</summary>
    public FuzzyCriterionDefinition<T>[] Criteria { get; }
}
