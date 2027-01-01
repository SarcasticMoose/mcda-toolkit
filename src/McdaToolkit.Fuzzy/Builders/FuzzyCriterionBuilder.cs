using System.Numerics;
using LightResults;
using McdaToolkit.Core;
using McdaToolkit.Fuzzy.Linguistic;
using McdaToolkit.Fuzzy.Validation.Errors;

namespace McdaToolkit.Fuzzy.Builders;

/// <summary>Fluent builder for creating a <see cref="FuzzyCriterionDefinition{T}"/>.</summary>
public class FuzzyCriterionBuilder<T>
    where T : struct, IFloatingPointIeee754<T>
{
    private TriangularFuzzyNumber<T> _weight;
    private string? _weightTerm;
    private LinguisticScale<T>? _weightScale;
    private CriterionType _type;
    private string? _name;

    internal FuzzyCriterionBuilder() { }

    /// <summary>Sets the criterion weight as a triangular fuzzy number. Each value must lie within [0, 1].</summary>
    public FuzzyCriterionBuilder<T> WithWeight(TriangularFuzzyNumber<T> weight)
    {
        _weight = weight;
        _weightScale = null;
        _weightTerm = null;
        return this;
    }

    /// <summary>Sets a crisp criterion weight within [0, 1], stored as the fuzzy number (w, w, w).</summary>
    public FuzzyCriterionBuilder<T> WithWeight(T weight) => WithWeight(TriangularFuzzyNumber<T>.Crisp(weight));

    /// <summary>
    /// Sets the criterion weight as a linguistic term of <paramref name="scale"/>.
    /// A term the scale does not define is reported as a validation error when the pipeline is built.
    /// </summary>
    public FuzzyCriterionBuilder<T> WithWeight(string term, LinguisticScale<T> scale)
    {
        ArgumentNullException.ThrowIfNull(scale);
        _weightTerm = term;
        _weightScale = scale;
        return this;
    }

    /// <summary>Sets the criterion type (benefit or cost).</summary>
    public FuzzyCriterionBuilder<T> WithType(CriterionType type)
    {
        _type = type;
        return this;
    }

    /// <summary>Sets the criterion name. Name is optional.</summary>
    public FuzzyCriterionBuilder<T> WithName(string name)
    {
        _name = name;
        return this;
    }

    internal Result<FuzzyCriterionDefinition<T>> Build()
    {
        var weight = _weight;
        if (_weightScale is not null && !_weightScale.TryGetValue(_weightTerm, out weight))
            return Result.Failure<FuzzyCriterionDefinition<T>>(new UnknownLinguisticTermError(_weightTerm));

        return Result.Success(FuzzyCriterionDefinition<T>.Create(_name, _type, weight));
    }
}
