using LightResults;

namespace McdaToolkit.Fuzzy.Validation.Errors;

/// <summary>Validation error raised when a rating of a cost criterion has a lower value that is not greater than 0.</summary>
public class NonPositiveCostRatingError(int column) : Error($"Every rating of the cost criterion in column {column} must have a lower value greater than 0");
