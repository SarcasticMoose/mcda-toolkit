using System.Numerics;
using LightResults;
using McdaToolkit.Fuzzy.Linguistic;
using McdaToolkit.Fuzzy.Validation;
using McdaToolkit.Fuzzy.Validation.Errors;
using McdaToolkit.Validation.Errors;

namespace McdaToolkit.Fuzzy.Builders;

/// <summary>Fluent builder for creating a <see cref="FuzzyMcdaProblem{T}"/>.</summary>
public class FuzzyMcdaProblemBuilder<T>
    where T : struct, IFloatingPointIeee754<T>
{
    private TriangularFuzzyNumber<T>[,]? _matrix;
    private string?[,]? _terms;
    private LinguisticScale<T>? _scale;
    private readonly List<FuzzyCriterionBuilder<T>> _criteria = [];

    internal FuzzyMcdaProblemBuilder() { }

    /// <summary>Sets the fuzzy decision matrix (rows are alternatives, columns are criteria).</summary>
    public FuzzyMcdaProblemBuilder<T> WithMatrix(TriangularFuzzyNumber<T>[,] matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        _matrix = (TriangularFuzzyNumber<T>[,])matrix.Clone();
        _terms = null;
        _scale = null;
        return this;
    }

    /// <summary>
    /// Sets the decision matrix as linguistic terms of <paramref name="scale"/> (rows are alternatives, columns are criteria).
    /// Terms the scale does not define are reported as validation errors when the pipeline is built.
    /// </summary>
    public FuzzyMcdaProblemBuilder<T> WithMatrix(string?[,] terms, LinguisticScale<T> scale)
    {
        ArgumentNullException.ThrowIfNull(terms);
        ArgumentNullException.ThrowIfNull(scale);
        _terms = (string?[,])terms.Clone();
        _scale = scale;
        _matrix = null;
        return this;
    }

    /// <summary>Adds a criterion definition.</summary>
    public FuzzyMcdaProblemBuilder<T> AddCriterion(Action<FuzzyCriterionBuilder<T>> configure)
    {
        var builder = new FuzzyCriterionBuilder<T>();
        configure(builder);
        _criteria.Add(builder);
        return this;
    }

    /// <summary>Resolves linguistic terms, validates the problem and creates it.</summary>
    internal Result<FuzzyMcdaProblem<T>> Build()
    {
        var errors = new List<IError>();

        var matrix = ResolveMatrix(errors);
        var criteria = new List<FuzzyCriterionDefinition<T>>(_criteria.Count);
        foreach (var criterion in _criteria)
        {
            var built = criterion.Build();
            if (built.IsSuccess(out var definition))
                criteria.Add(definition);
            else
                errors.AddRange(built.Errors);
        }

        if (errors.Count > 0)
            return Result.Failure<FuzzyMcdaProblem<T>>(errors);

        var validation = FuzzyInputValidation<T>.Validate(matrix!, criteria);
        if (validation.IsFailure())
            return Result.Failure<FuzzyMcdaProblem<T>>(validation.Errors);

        return Result.Success(new FuzzyMcdaProblem<T>(matrix!, [.. criteria]));
    }

    private TriangularFuzzyNumber<T>[,]? ResolveMatrix(List<IError> errors)
    {
        if (_matrix is not null)
            return _matrix;

        if (_terms is null || _scale is null)
        {
            errors.Add(new NullMatrixDataError());
            return null;
        }

        var matrix = new TriangularFuzzyNumber<T>[_terms.GetLength(0), _terms.GetLength(1)];
        for (int i = 0; i < _terms.GetLength(0); i++)
        for (int j = 0; j < _terms.GetLength(1); j++)
        {
            if (_scale.TryGetValue(_terms[i, j], out var value))
                matrix[i, j] = value;
            else
                errors.Add(new UnknownLinguisticTermError(_terms[i, j]));
        }
        return matrix;
    }
}
