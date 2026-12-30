using System.Numerics;
using LightResults;
using McdaToolkit.Core;
using McdaToolkit.Fuzzy.Validation.Errors;
using McdaToolkit.Validation.Errors;

namespace McdaToolkit.Fuzzy.Validation;

/// <summary>
/// Validates a fuzzy decision problem. Structural checks (numeric type, dimensions) run first;
/// the value checks run only when the structure is valid. Row, column and criterion numbers in errors are 1-based.
/// </summary>
internal static class FuzzyInputValidation<T>
    where T : struct, IFloatingPointIeee754<T>
{
    public static IResult Validate(TriangularFuzzyNumber<T>[,] matrix, IReadOnlyList<FuzzyCriterionDefinition<T>> criteria)
    {
        var structuralErrors = StructuralErrors(matrix, criteria).ToArray();
        if (structuralErrors.Length > 0)
            return Result.Failure(structuralErrors);

        var valueErrors = RatingErrors(matrix)
            .Concat(CriterionErrors(criteria))
            .Concat(ColumnErrors(matrix, criteria))
            .ToArray();
        return valueErrors.Length > 0 ? Result.Failure(valueErrors) : Result.Success();
    }

    private static IEnumerable<IError> StructuralErrors(
        TriangularFuzzyNumber<T>[,] matrix,
        IReadOnlyList<FuzzyCriterionDefinition<T>> criteria)
    {
        if (typeof(T) != typeof(double) && typeof(T) != typeof(float))
            yield return new UnsupportedNumericTypeError(typeof(T).Name);

        if (matrix.GetLength(0) == 0 || matrix.GetLength(1) == 0)
            yield return new EmptyFuzzyMatrixError();
        else if (matrix.GetLength(1) != criteria.Count)
            yield return new MatrixColumnLengthNotEqualWeightsVectorLengthError();
    }

    private static IEnumerable<IError> RatingErrors(TriangularFuzzyNumber<T>[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            if (!IsValidRating(matrix[i, j]))
                yield return new InvalidFuzzyRatingError(i + 1, j + 1);
        }
    }

    private static IEnumerable<IError> CriterionErrors(IReadOnlyList<FuzzyCriterionDefinition<T>> criteria)
    {
        for (int k = 0; k < criteria.Count; k++)
        {
            var weight = criteria[k].Weight;
            if (!weight.IsValid || T.IsNegative(weight.Lower) || weight.Upper > T.One)
                yield return new InvalidFuzzyWeightError(k + 1);

            if (!Enum.IsDefined(criteria[k].Type))
                yield return new UndefinedCriterionTypeError(k + 1);
        }
    }

    /// <summary>
    /// Requirements of the linear fuzzy normalization: a cost column is divided by every lower value,
    /// a benefit column by its largest upper value. Checked only for columns whose ratings are all valid.
    /// </summary>
    private static IEnumerable<IError> ColumnErrors(
        TriangularFuzzyNumber<T>[,] matrix,
        IReadOnlyList<FuzzyCriterionDefinition<T>> criteria)
    {
        int rows = matrix.GetLength(0);
        for (int j = 0; j < criteria.Count; j++)
        {
            var column = Enumerable.Range(0, rows).Select(i => matrix[i, j]).ToArray();
            if (!column.All(IsValidRating))
                continue;

            if (criteria[j].Type == CriterionType.Cost && column.Any(x => x.Lower <= T.Zero))
                yield return new NonPositiveCostRatingError(j + 1);
            else if (criteria[j].Type == CriterionType.Benefit && column.All(x => T.IsZero(x.Upper)))
                yield return new ZeroBenefitColumnError(j + 1);
        }
    }

    private static bool IsValidRating(TriangularFuzzyNumber<T> rating)
        => rating.IsValid && !T.IsNegative(rating.Lower);
}
