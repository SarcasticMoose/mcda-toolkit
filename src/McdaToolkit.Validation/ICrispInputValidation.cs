using System.Numerics;
using LightResults;
using McdaToolkit.Core;

namespace McdaToolkit.Validation;

/// <summary>Validates the input of a crisp MCDA problem: the decision matrix and its criterion definitions.</summary>
public interface ICrispInputValidation
{
    /// <summary>Validates the crisp MCDA input data.</summary>
    /// <typeparam name="T">The numeric type of the matrix values.</typeparam>
    /// <param name="matrix">The matrix of criteria values.</param>
    /// <param name="criteria">The list of criterion definitions.</param>
    /// <returns>A result indicating the validation outcome.</returns>
    IResult Validate<T>(T[,]? matrix, List<CrispCriterionDefinition<T>>? criteria)
        where T : struct, IFloatingPointIeee754<T>;
}
