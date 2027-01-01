using McdaToolkit.Core;
using McdaToolkit.Core.Builders;

namespace McdaToolkit.Validation.UnitTests;

public sealed class CrispInputValidationTests
{
    private static List<CrispCriterionDefinition<double>> BuildCriteria(params double[] weights)
        => weights.Select(w => new CrispCriterionBuilder<double>()
            .WithType(CriterionType.Benefit)
            .WithWeight(w)
            .Build()).ToList();

    [Fact]
    public void Validate_ReturnsSuccess_WhenInputIsValid()
    {
        double[,] matrix = { { 1, 2 }, { 3, 4 } };
        var criteria = BuildCriteria(0.5, 0.5);

        var result = new CrispInputValidation().Validate(matrix, criteria);

        Assert.True(result.IsSuccess());
    }

    [Fact]
    public void Validate_ReturnsFailure_WhenMatrixIsNull()
    {
        var criteria = BuildCriteria(0.5, 0.5);

        var result = new CrispInputValidation().Validate<double>(null, criteria);

        Assert.True(result.IsFailure());
    }

    [Fact]
    public void Validate_ReturnsFailure_WhenCriteriaIsNull()
    {
        double[,] matrix = { { 1, 2 }, { 3, 4 } };

        var result = new CrispInputValidation().Validate<double>(matrix, null);

        Assert.True(result.IsFailure());
    }

    [Fact]
    public void Validate_ReturnsBothErrors_WhenMatrixAndCriteriaAreNull()
    {
        var result = new CrispInputValidation().Validate<double>(null, null);

        Assert.True(result.IsFailure());
        Assert.Equal(2, result.Errors.Count);
    }

    [Fact]
    public void Validate_ReturnsFailure_WhenWeightsDoNotSumToOne()
    {
        double[,] matrix = { { 1, 2 }, { 3, 4 } };
        var criteria = BuildCriteria(0.3, 0.3);

        var result = new CrispInputValidation().Validate(matrix, criteria);

        Assert.True(result.IsFailure());
    }

    [Fact]
    public void Validate_ReturnsFailure_WhenColumnCountDoesNotMatchCriteriaCount()
    {
        double[,] matrix = { { 1, 2, 3 }, { 4, 5, 6 } };
        var criteria = BuildCriteria(0.5, 0.5);

        var result = new CrispInputValidation().Validate(matrix, criteria);

        Assert.True(result.IsFailure());
    }

    [Fact]
    public void Validate_ReturnsFailure_WhenTypeIsUnsupported()
    {
        Half[,] matrix = { { (Half)1, (Half)2 }, { (Half)3, (Half)4 } };
        var criteria = new List<CrispCriterionDefinition<Half>>
        {
            new CrispCriterionBuilder<Half>().WithType(CriterionType.Benefit).WithWeight((Half)0.5).Build(),
            new CrispCriterionBuilder<Half>().WithType(CriterionType.Benefit).WithWeight((Half)0.5).Build(),
        };

        var result = new CrispInputValidation().Validate(matrix, criteria);

        Assert.True(result.IsFailure());
    }

    [Fact]
    public void Validate_ReturnsSuccess_WhenTypeIsFloat()
    {
        float[,] matrix = { { 1f, 2f }, { 3f, 4f } };
        var criteria = new List<CrispCriterionDefinition<float>>
        {
            new CrispCriterionBuilder<float>().WithType(CriterionType.Benefit).WithWeight(0.5f).Build(),
            new CrispCriterionBuilder<float>().WithType(CriterionType.Benefit).WithWeight(0.5f).Build(),
        };

        var result = new CrispInputValidation().Validate(matrix, criteria);

        Assert.True(result.IsSuccess());
    }
}
