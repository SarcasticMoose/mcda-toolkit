using System.Numerics;
using McdaToolkit.Core;

namespace McdaToolkit.Fuzzy;

/// <summary>Defines a single decision criterion whose weight is a triangular fuzzy number.</summary>
public sealed record FuzzyCriterionDefinition<T>
    where T : struct, IFloatingPointIeee754<T>
{
    /// <summary>Display name of the criterion.</summary>
    public string? Name { get; private init; }

    /// <summary>Whether the criterion is a benefit (maximize) or cost (minimize).</summary>
    public CriterionType Type { get; private init; }

    /// <summary>Relative importance of the criterion as a fuzzy number.</summary>
    public TriangularFuzzyNumber<T> Weight { get; private init; }

    private FuzzyCriterionDefinition() { }

    internal static FuzzyCriterionDefinition<T> Create(string? name, CriterionType type, TriangularFuzzyNumber<T> weight)
        => new() { Name = name, Type = type, Weight = weight };
}
