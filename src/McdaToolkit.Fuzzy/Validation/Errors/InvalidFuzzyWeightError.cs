using LightResults;

namespace McdaToolkit.Fuzzy.Validation.Errors;

/// <summary>Validation error raised when a criterion weight is not a finite, well-formed triangular fuzzy number within [0, 1].</summary>
public class InvalidFuzzyWeightError(int criterion) : Error($"The weight of criterion {criterion} must be finite, satisfy lower ≤ middle ≤ upper and lie within [0, 1]");
