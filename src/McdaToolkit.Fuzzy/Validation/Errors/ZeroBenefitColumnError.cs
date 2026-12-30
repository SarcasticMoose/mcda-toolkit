using LightResults;

namespace McdaToolkit.Fuzzy.Validation.Errors;

/// <summary>Validation error raised when no rating of a benefit criterion has an upper value greater than 0.</summary>
public class ZeroBenefitColumnError(int column) : Error($"At least one rating of the benefit criterion in column {column} must have an upper value greater than 0");
