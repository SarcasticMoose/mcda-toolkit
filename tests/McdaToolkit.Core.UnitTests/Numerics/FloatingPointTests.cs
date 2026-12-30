using McdaToolkit.Core.Numerics;

namespace McdaToolkit.Core.UnitTests.Numerics;

public class FloatingPointTests
{
    [Theory]
    [InlineData(-5e-21, -5e-21)]
    [InlineData(1e-10, 1.00000000005e-10)]
    [InlineData(-0.5, -0.39346934028736658)]
    [InlineData(1.0, 1.7182818284590453)]
    [InlineData(-1000.0, -1.0)]
    [InlineData(double.NegativeInfinity, -1.0)]
    public void ExpM1_IsAccurate(double x, double expected)
        => Assert.Equal(expected, FloatingPoint<double>.ExpM1(x), Math.Abs(expected) * 1e-15);

    [Fact]
    public void ExpM1_IsAccurateForFloat()
        => Assert.Equal(-1e-10f, FloatingPoint<float>.ExpM1(-1e-10f), 1e-17f);
}

public class CompensatedSumTests
{
    [Fact]
    public void Add_KeepsSmallTermsLostByNaiveSummation()
    {
        // 1 + 1e-16 + … (1e6 times) − 1: naive summation returns 0, the exact result is 1e-10.
        var sum = new CompensatedSum<double>();
        var naive = 1.0;
        sum.Add(1.0);
        for (int i = 0; i < 1_000_000; i++)
        {
            sum.Add(1e-16);
            naive += 1e-16;
        }
        sum.Add(-1.0);
        naive -= 1.0;

        Assert.Equal(0.0, naive);
        Assert.Equal(1e-10, sum.Value, 1e-19);
    }
}
