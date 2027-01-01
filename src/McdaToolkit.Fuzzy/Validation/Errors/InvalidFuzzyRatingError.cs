using LightResults;

namespace McdaToolkit.Fuzzy.Validation.Errors;

/// <summary>Validation error raised when a rating in the fuzzy decision matrix is not a finite, non-negative, well-formed triangular fuzzy number.</summary>
public class InvalidFuzzyRatingError(int row, int column) : Error($"The rating at row {row}, column {column} must be finite, non-negative and satisfy lower ≤ middle ≤ upper");
