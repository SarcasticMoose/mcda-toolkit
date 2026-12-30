using LightResults;

namespace McdaToolkit.Fuzzy.Validation.Errors;

/// <summary>Validation error raised when a criterion has no benefit or cost type.</summary>
public class UndefinedCriterionTypeError(int criterion) : Error($"Criterion {criterion} must be of type Benefit or Cost");
