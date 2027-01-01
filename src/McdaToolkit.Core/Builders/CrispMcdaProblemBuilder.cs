using System.Numerics;
using MathNet.Numerics.LinearAlgebra;

namespace McdaToolkit.Core.Builders;

/// <summary>Fluent builder for creating an <see cref="CrispMcdaProblem{T}"/>.</summary>
public class CrispMcdaProblemBuilder<T>
    where T : struct, IFloatingPointIeee754<T>
{
    private Matrix<T>? _matrix;
    private readonly List<CrispCriterionBuilder<T>> _criteria = [];

    internal CrispMcdaProblemBuilder() {}

    /// <summary>Sets the decision matrix from a 2D array (rows × columns).</summary>
    public CrispMcdaProblemBuilder<T> WithMatrix(T[,] matrix)
    {
        _matrix = Matrix<T>.Build.DenseOfArray(matrix);
        return this;
    }

    /// <summary>Adds a criterion definition.</summary>
    public CrispMcdaProblemBuilder<T> AddCriterion(Action<CrispCriterionBuilder<T>> configure)
    {
        var builder = new CrispCriterionBuilder<T>();
        configure(builder);
        _criteria.Add(builder);
        return this;
    }

    internal CrispMcdaProblem<T> Build() => CrispMcdaProblem<T>.Create(_matrix ?? Matrix<T>.Build.DenseOfArray(new T[0, 0]), [.. _criteria.Select(c => c.Build())]);
}
