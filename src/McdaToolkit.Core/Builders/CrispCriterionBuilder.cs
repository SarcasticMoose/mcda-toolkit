using System.Numerics;

namespace McdaToolkit.Core.Builders;

/// <summary>Fluent builder for creating a <see cref="CrispCriterionDefinition{T}"/>.</summary>
public class CrispCriterionBuilder<T>
    where T : struct, IFloatingPointIeee754<T>
{
    private T _weight;
    private CriterionType _type;
    private string? _name;

    /// <summary>Sets the criterion weight.</summary>
    public CrispCriterionBuilder<T> WithWeight(T weight)
    {
        _weight = weight;
        return this;
    }

    /// <summary>Sets the criterion type (benefit or cost).</summary>
    public CrispCriterionBuilder<T> WithType(CriterionType type)
    {
        _type = type;
        return this;
    }

    /// <summary>Sets the criterion name. Name is optional</summary>
    public CrispCriterionBuilder<T> WithName(string name)
    {
        _name = name;
        return this;
    }

    /// <summary>Creates the <see cref="CrispCriterionDefinition{T}"/> from the configured values.</summary>
    internal CrispCriterionDefinition<T> Build()
    {
        return CrispCriterionDefinition<T>.Create(_name, _type, _weight);
    }
}