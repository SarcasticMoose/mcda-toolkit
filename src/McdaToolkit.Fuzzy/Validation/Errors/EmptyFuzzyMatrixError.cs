using LightResults;

namespace McdaToolkit.Fuzzy.Validation.Errors;

/// <summary>Validation error raised when the fuzzy decision matrix has no alternatives or no criteria.</summary>
public class EmptyFuzzyMatrixError() : Error("The decision matrix must contain at least one alternative and one criterion");
