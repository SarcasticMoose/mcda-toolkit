namespace McdaToolkit.Fuzzy.UnitTests;

public class TriangularFuzzyNumberTests
{
    [Fact]
    public void Crisp_ReturnsNumberWithEqualValues()
    {
        Assert.Equal(new TriangularFuzzyNumber<double>(2.5, 2.5, 2.5), TriangularFuzzyNumber<double>.Crisp(2.5));
    }

    [Theory]
    [InlineData(1.0, 2.0, 3.0, true)]
    [InlineData(1.0, 1.0, 1.0, true)]
    [InlineData(-3.0, -2.0, -1.0, true)]
    [InlineData(2.0, 1.0, 3.0, false)]
    [InlineData(1.0, 3.0, 2.0, false)]
    [InlineData(double.NaN, 2.0, 3.0, false)]
    [InlineData(1.0, double.NaN, 3.0, false)]
    [InlineData(1.0, 2.0, double.PositiveInfinity, false)]
    public void IsValid_RequiresFiniteOrderedValues(double l, double m, double u, bool expected)
    {
        Assert.Equal(expected, new TriangularFuzzyNumber<double>(l, m, u).IsValid);
    }

    [Fact]
    public void Addition_AddsCorrespondingValues()
    {
        var sum = new TriangularFuzzyNumber<double>(1, 2, 3) + new TriangularFuzzyNumber<double>(4, 5, 6);
        Assert.Equal(new TriangularFuzzyNumber<double>(5, 7, 9), sum);
    }

    [Fact]
    public void Subtraction_SubtractsOppositeBounds()
    {
        var difference = new TriangularFuzzyNumber<double>(4, 5, 6) - new TriangularFuzzyNumber<double>(1, 2, 3);
        Assert.Equal(new TriangularFuzzyNumber<double>(1, 3, 5), difference);
    }

    [Fact]
    public void Multiplication_MultipliesCorrespondingValues()
    {
        var product = new TriangularFuzzyNumber<double>(1, 2, 3) * new TriangularFuzzyNumber<double>(4, 5, 6);
        Assert.Equal(new TriangularFuzzyNumber<double>(4, 10, 18), product);
    }

    [Fact]
    public void ScalarMultiplication_KeepsOrder_ForNonNegativeFactor()
    {
        var a = new TriangularFuzzyNumber<double>(1, 2, 3);
        Assert.Equal(new TriangularFuzzyNumber<double>(2, 4, 6), a * 2.0);
        Assert.Equal(new TriangularFuzzyNumber<double>(2, 4, 6), 2.0 * a);
    }

    [Fact]
    public void ScalarMultiplication_SwapsBounds_ForNegativeFactor()
    {
        var scaled = new TriangularFuzzyNumber<double>(1, 2, 3) * -2.0;
        Assert.Equal(new TriangularFuzzyNumber<double>(-6, -4, -2), scaled);
        Assert.True(scaled.IsValid);
    }

    [Fact]
    public void Centroid_ReturnsMeanOfValues()
    {
        Assert.Equal(3.0, new TriangularFuzzyNumber<double>(1, 2, 6).Centroid(), 12);
    }

    [Fact]
    public void GradedMean_WeightsMiddleFourTimes()
    {
        Assert.Equal(13.0 / 6.0, new TriangularFuzzyNumber<double>(1, 2, 4).GradedMean(), 12);
    }

    [Fact]
    public void VertexDistance_ReturnsRootMeanSquareOfDifferences()
    {
        var distance = TriangularFuzzyNumber<double>.VertexDistance(new(1, 2, 3), new(2, 4, 6));
        Assert.Equal(Math.Sqrt(14.0 / 3.0), distance, 12);
    }

    [Fact]
    public void VertexDistance_IsZero_ForEqualNumbers()
    {
        Assert.Equal(0.0, TriangularFuzzyNumber<double>.VertexDistance(new(1, 2, 3), new(1, 2, 3)));
    }

    [Fact]
    public void VertexDistance_IsSymmetric()
    {
        TriangularFuzzyNumber<double> a = new(0.1, 0.4, 0.9), b = new(0.3, 0.3, 0.5);
        Assert.Equal(TriangularFuzzyNumber<double>.VertexDistance(a, b), TriangularFuzzyNumber<double>.VertexDistance(b, a));
    }

    [Fact]
    public void VertexDistance_DoesNotOverflow_ForHugeValues()
    {
        var distance = TriangularFuzzyNumber<double>.VertexDistance(new(0, 0, 0), new(1e300, 1e300, 1e300));
        Assert.Equal(1e300, distance, 1e288);
    }

    [Fact]
    public void VertexDistance_DoesNotUnderflow_ForTinyValues()
    {
        var distance = TriangularFuzzyNumber<double>.VertexDistance(new(0, 0, 0), new(1e-300, 1e-300, 1e-300));
        Assert.Equal(1e-300, distance, 1e-312);
    }
}
