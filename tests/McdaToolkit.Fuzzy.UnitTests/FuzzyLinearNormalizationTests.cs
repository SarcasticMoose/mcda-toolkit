using McdaToolkit.Core;
using McdaToolkit.Fuzzy.Builders;
using McdaToolkit.Fuzzy.Normalization;

namespace McdaToolkit.Fuzzy.UnitTests;

public class FuzzyLinearNormalizationTests
{
    [Fact]
    public void Normalize_DividesBenefitByLargestUpperValue_AndCostIntoSmallestLowerValue()
    {
        var builder = new FuzzyMcdaProblemBuilder<double>()
            .WithMatrix(new TriangularFuzzyNumber<double>[,]
            {
                { new(2, 3, 4), new(2, 4, 5) },
                { new(4, 6, 8), new(4, 5, 8) },
            })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5))
            .AddCriterion(c => c.WithType(CriterionType.Cost).WithWeight(0.5));
        Assert.True(builder.Build().IsSuccess(out var problem));

        var normalized = FuzzyLinearNormalization<double>.Normalize(problem);

        Assert.Equal(new TriangularFuzzyNumber<double>(0.25, 0.375, 0.5), normalized[0, 0]);
        Assert.Equal(new TriangularFuzzyNumber<double>(0.5, 0.75, 1), normalized[1, 0]);
        Assert.Equal(new TriangularFuzzyNumber<double>(0.4, 0.5, 1), normalized[0, 1]);
        Assert.Equal(new TriangularFuzzyNumber<double>(0.25, 0.4, 0.5), normalized[1, 1]);
    }
}
