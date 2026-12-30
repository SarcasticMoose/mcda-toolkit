using System.Diagnostics.CodeAnalysis;
using LightResults;

namespace McdaToolkit.Validation;

/// <summary>Helper methods for converting validation results to exceptions.</summary>
[ExcludeFromCodeCoverage]
public static class ValidationExtensions
{
    /// <summary>Creates a <see cref="ValidationException"/> from a failed result.</summary>
    /// <typeparam name="TResult">Type of the result; generic so a struct result such as <see cref="Result"/> is not boxed.</typeparam>
    public static ValidationException ToException<TResult>(TResult result)
        where TResult : IResult
        => new($"Failed because of: {string.Join(", ", result.Errors)}");
}
