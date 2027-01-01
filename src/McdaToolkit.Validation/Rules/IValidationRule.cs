using LightResults;

namespace McdaToolkit.Validation.Rules;

internal interface IValidationRule<in T>
{
    Result IsValid(T context);
}
