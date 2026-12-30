using System.Numerics;
using LightResults;
using MathNet.Numerics;
using McdaToolkit.Validation.Context;
using McdaToolkit.Validation.Errors;

namespace McdaToolkit.Validation.Rules;

internal sealed class WeightsSumToOneRule<T> : IValidationRule<ValidCrispInput<T>>
    where T : struct, IFloatingPointIeee754<T>
{
    public IResult IsValid(ValidCrispInput<T> context)
    {
        var sum = context.Criteria.Aggregate(T.Zero, (acc, c) => acc + c.Weight);
        return double.CreateChecked(sum).AlmostEqual(1)
            ? Result.Success()
            : Result.Failure(new WeightNotSumToOneError());
    }
}
