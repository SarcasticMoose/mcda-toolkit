using LightResults;
using McdaToolkit.Core;
using McdaToolkit.Fuzzy.Builders;
using McdaToolkit.Fuzzy.Linguistic;
using McdaToolkit.Fuzzy.Validation.Errors;
using McdaToolkit.Validation.Errors;

namespace McdaToolkit.Fuzzy.UnitTests;

public class FuzzyMcdaProblemBuilderTests
{
    private static TriangularFuzzyNumber<double> Tfn(double l, double m, double u) => new(l, m, u);

    private static readonly TriangularFuzzyNumber<double>[,] ValidMatrix =
    {
        { Tfn(1, 2, 3), Tfn(4, 5, 6) },
        { Tfn(2, 3, 4), Tfn(3, 4, 5) },
    };

    private static FuzzyMcdaProblemBuilder<double> Valid() => new FuzzyMcdaProblemBuilder<double>()
        .WithMatrix(ValidMatrix)
        .AddCriterion(c => c.WithName("Quality").WithType(CriterionType.Benefit).WithWeight(Tfn(0.2, 0.4, 0.6)))
        .AddCriterion(c => c.WithName("Price").WithType(CriterionType.Cost).WithWeight(0.5));

    private static IReadOnlyCollection<IError> Errors(FuzzyMcdaProblemBuilder<double> builder)
    {
        var result = builder.Build();
        Assert.True(result.IsFailure());
        return result.Errors.ToArray();
    }

    [Fact]
    public void Build_CreatesProblem_FromFuzzyNumbers()
    {
        Assert.True(Valid().Build().IsSuccess(out var problem));

        Assert.Equal(ValidMatrix, problem.Data);
        Assert.Collection(
            problem.Criteria,
            c =>
            {
                Assert.Equal("Quality", c.Name);
                Assert.Equal(CriterionType.Benefit, c.Type);
                Assert.Equal(Tfn(0.2, 0.4, 0.6), c.Weight);
            },
            c =>
            {
                Assert.Equal("Price", c.Name);
                Assert.Equal(CriterionType.Cost, c.Type);
                Assert.Equal(Tfn(0.5, 0.5, 0.5), c.Weight);
            });
    }

    [Fact]
    public void Build_ResolvesLinguisticTerms()
    {
        var builder = new FuzzyMcdaProblemBuilder<double>()
            .WithMatrix(new[,] { { "Good", "fair" } }, LinguisticScales<double>.SevenLevelRating)
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight("High", LinguisticScales<double>.SevenLevelWeight))
            .AddCriterion(c => c.WithType(CriterionType.Cost).WithWeight("very low", LinguisticScales<double>.SevenLevelWeight));

        Assert.True(builder.Build().IsSuccess(out var problem));
        Assert.Equal(Tfn(7, 9, 10), problem.Data[0, 0]);
        Assert.Equal(Tfn(3, 5, 7), problem.Data[0, 1]);
        Assert.Equal(Tfn(0.7, 0.9, 1), problem.Criteria[0].Weight);
        Assert.Equal(Tfn(0, 0, 0.1), problem.Criteria[1].Weight);
    }

    [Fact]
    public void Build_CopiesMatrix()
    {
        var matrix = (TriangularFuzzyNumber<double>[,])ValidMatrix.Clone();
        var builder = Valid().WithMatrix(matrix);
        matrix[0, 0] = Tfn(-1, -1, -1);

        Assert.True(builder.Build().IsSuccess(out var problem));
        Assert.Equal(Tfn(1, 2, 3), problem.Data[0, 0]);
    }

    [Fact]
    public void Build_UsesLastMatrix()
    {
        var builder = Valid()
            .WithMatrix(new[,] { { "Unknown", "Unknown" } }, LinguisticScales<double>.SevenLevelRating)
            .WithMatrix(ValidMatrix);
        Assert.True(builder.Build().IsSuccess());

        var terms = Valid().WithMatrix(new[,] { { "Good", "Fair" } }, LinguisticScales<double>.SevenLevelRating);
        Assert.True(terms.Build().IsSuccess(out var problem));
        Assert.Equal(1, problem.Data.GetLength(0));
    }

    [Fact]
    public void Build_UsesLastWeight()
    {
        var builder = new FuzzyMcdaProblemBuilder<double>()
            .WithMatrix(new[,] { { Tfn(1, 2, 3) } })
            .AddCriterion(c => c.WithType(CriterionType.Benefit)
                .WithWeight("Unknown", LinguisticScales<double>.SevenLevelWeight)
                .WithWeight(Tfn(0.1, 0.2, 0.3)));

        Assert.True(builder.Build().IsSuccess(out var problem));
        Assert.Equal(Tfn(0.1, 0.2, 0.3), problem.Criteria[0].Weight);
    }

    [Fact]
    public void Build_ReportsEveryUnknownTerm()
    {
        var builder = new FuzzyMcdaProblemBuilder<double>()
            .WithMatrix(new[,] { { "Good", "Excellent" }, { null, "Fair" } }, LinguisticScales<double>.SevenLevelRating)
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight("Huge", LinguisticScales<double>.SevenLevelWeight))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5));

        var errors = Errors(builder);
        Assert.Equal(3, errors.Count);
        Assert.All(errors, e => Assert.IsType<UnknownLinguisticTermError>(e));
        Assert.Contains(errors, e => e.Message.Contains("'Excellent'"));
        Assert.Contains(errors, e => e.Message.Contains("'Huge'"));
    }

    [Fact]
    public void Build_Fails_WhenMatrixIsNotSet()
    {
        var builder = new FuzzyMcdaProblemBuilder<double>()
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5));

        Assert.IsType<NullMatrixDataError>(Assert.Single(Errors(builder)));
    }

    [Fact]
    public void WithMatrix_Throws_ForNullArguments()
    {
        var builder = new FuzzyMcdaProblemBuilder<double>();
        Assert.Throws<ArgumentNullException>(() => builder.WithMatrix(null!));
        Assert.Throws<ArgumentNullException>(() => builder.WithMatrix(null!, LinguisticScales<double>.SevenLevelRating));
        Assert.Throws<ArgumentNullException>(() => builder.WithMatrix(new string[0, 0], null!));
        Assert.Throws<ArgumentNullException>(() => builder.AddCriterion(c => c.WithWeight("High", null!)));
    }

    [Theory]
    [InlineData(0, 2)]
    [InlineData(2, 0)]
    public void Build_Fails_WhenMatrixIsEmpty(int rows, int cols)
    {
        var builder = new FuzzyMcdaProblemBuilder<double>().WithMatrix(new TriangularFuzzyNumber<double>[rows, cols]);
        Assert.IsType<EmptyFuzzyMatrixError>(Assert.Single(Errors(builder)));
    }

    [Fact]
    public void Build_Fails_WhenCriteriaCountDiffersFromColumns()
    {
        var builder = new FuzzyMcdaProblemBuilder<double>()
            .WithMatrix(ValidMatrix)
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5));

        Assert.IsType<MatrixColumnLengthNotEqualWeightsVectorLengthError>(Assert.Single(Errors(builder)));
    }

    [Fact]
    public void Build_Fails_ForUnsupportedNumericType()
    {
        var builder = new FuzzyMcdaProblemBuilder<Half>()
            .WithMatrix(new[,] { { TriangularFuzzyNumber<Half>.Crisp(Half.One) } })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(Half.One));

        var result = builder.Build();
        Assert.True(result.IsFailure());
        Assert.Contains("Half", Assert.Single(result.Errors).Message);
    }

    [Fact]
    public void Build_Succeeds_ForFloat()
    {
        var builder = new FuzzyMcdaProblemBuilder<float>()
            .WithMatrix(new[,] { { new TriangularFuzzyNumber<float>(1, 2, 3) } })
            .AddCriterion(c => c.WithType(CriterionType.Cost).WithWeight(new TriangularFuzzyNumber<float>(0.1f, 0.2f, 0.3f)));

        Assert.True(builder.Build().IsSuccess());
    }

    [Theory]
    [InlineData(-1.0, 2.0, 3.0)]
    [InlineData(3.0, 2.0, 4.0)]
    [InlineData(1.0, double.NaN, 3.0)]
    [InlineData(1.0, 2.0, double.PositiveInfinity)]
    public void Build_Fails_ForInvalidRating(double l, double m, double u)
    {
        var matrix = (TriangularFuzzyNumber<double>[,])ValidMatrix.Clone();
        matrix[1, 1] = Tfn(l, m, u);

        var error = Assert.Single(Errors(Valid().WithMatrix(matrix)));
        Assert.IsType<InvalidFuzzyRatingError>(error);
        Assert.Contains("row 2, column 2", error.Message);
    }

    [Theory]
    [InlineData(-0.1, 0.2, 0.3)]
    [InlineData(0.5, 0.8, 1.2)]
    [InlineData(0.5, 0.4, 0.6)]
    [InlineData(double.NaN, 0.4, 0.6)]
    public void Build_Fails_ForInvalidWeight(double l, double m, double u)
    {
        var builder = new FuzzyMcdaProblemBuilder<double>()
            .WithMatrix(ValidMatrix)
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(Tfn(l, m, u)));

        var error = Assert.Single(Errors(builder));
        Assert.IsType<InvalidFuzzyWeightError>(error);
        Assert.Contains("criterion 2", error.Message);
    }

    [Fact]
    public void Build_Fails_WhenCriterionTypeIsNotSet()
    {
        var builder = new FuzzyMcdaProblemBuilder<double>()
            .WithMatrix(ValidMatrix)
            .AddCriterion(c => c.WithWeight(0.5))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5));

        var error = Assert.Single(Errors(builder));
        Assert.IsType<UndefinedCriterionTypeError>(error);
        Assert.Contains("Criterion 1", error.Message);
    }

    [Fact]
    public void Build_Fails_WhenCostRatingHasZeroLowerValue()
    {
        var matrix = (TriangularFuzzyNumber<double>[,])ValidMatrix.Clone();
        matrix[0, 1] = Tfn(0, 1, 2);

        var error = Assert.Single(Errors(Valid().WithMatrix(matrix)));
        Assert.IsType<NonPositiveCostRatingError>(error);
        Assert.Contains("column 2", error.Message);
    }

    [Fact]
    public void Build_Fails_WhenBenefitColumnIsAllZero()
    {
        var matrix = (TriangularFuzzyNumber<double>[,])ValidMatrix.Clone();
        matrix[0, 0] = default;
        matrix[1, 0] = default;

        var error = Assert.Single(Errors(Valid().WithMatrix(matrix)));
        Assert.IsType<ZeroBenefitColumnError>(error);
        Assert.Contains("column 1", error.Message);
    }

    [Fact]
    public void Build_SkipsColumnChecks_ForColumnWithInvalidRating()
    {
        var matrix = (TriangularFuzzyNumber<double>[,])ValidMatrix.Clone();
        matrix[0, 1] = Tfn(-1, 1, 2);

        Assert.IsType<InvalidFuzzyRatingError>(Assert.Single(Errors(Valid().WithMatrix(matrix))));
    }

    [Fact]
    public void Build_ReportsAllValueErrorsTogether()
    {
        var builder = new FuzzyMcdaProblemBuilder<double>()
            .WithMatrix(new[,] { { Tfn(3, 2, 1), Tfn(0, 1, 2) } })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(2.0))
            .AddCriterion(c => c.WithType(CriterionType.Cost).WithWeight(0.5));

        var errors = Errors(builder);
        Assert.Contains(errors, e => e is InvalidFuzzyRatingError);
        Assert.Contains(errors, e => e is InvalidFuzzyWeightError);
        Assert.Contains(errors, e => e is NonPositiveCostRatingError);
    }
}
