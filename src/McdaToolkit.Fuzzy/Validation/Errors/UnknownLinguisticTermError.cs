using LightResults;

namespace McdaToolkit.Fuzzy.Validation.Errors;

/// <summary>Validation error raised when a linguistic term is not defined in the scale it is looked up in.</summary>
public class UnknownLinguisticTermError(string? term) : Error($"Linguistic term '{term}' is not defined in the scale");
