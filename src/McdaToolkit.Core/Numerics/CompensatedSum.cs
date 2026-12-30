using System.Numerics;

namespace McdaToolkit.Core.Numerics;

/// <summary>
/// Neumaier (improved Kahan) compensated sum: the rounding error of every addition is accumulated separately,
/// so the error of the total does not grow with the number of terms.
/// </summary>
internal struct CompensatedSum<T>
    where T : struct, IFloatingPointIeee754<T>
{
    private T _sum;
    private T _compensation;

    public void Add(T value)
    {
        var total = _sum + value;
        _compensation += T.Abs(_sum) >= T.Abs(value)
            ? (_sum - total) + value
            : (value - total) + _sum;
        _sum = total;
    }

    public readonly T Value => _sum + _compensation;
}
