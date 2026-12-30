using LightResults;

namespace McdaToolkit.Validation.Errors;

/// <summary>Validation error raised when the number of matrix columns does not match the number of criteria.</summary>
public class MatrixColumnLengthNotEqualWeightsVectorLengthError() : Error("The number of matrix columns must equal the number of criteria");