using System.Numerics;
using MathNet.Numerics.LinearAlgebra;
using McdaToolkit.Core.Abstractions;

namespace McdaToolkit.Core;

/// <summary>Represents an MCDA problem: a decision matrix paired with criterion definitions.</summary>
public record CrispMcdaProblem<T> : IMcdaProblem<T>
    where T : struct, IFloatingPointIeee754<T>
{
    internal CrispMcdaProblem(Matrix<T> data, CrispCriterionDefinition<T>[] criterias)
    {
        Data = data;
        Criteria = criterias;
    }

    /// <summary>Decision matrix where rows are alternatives and columns are criteria.</summary>
    public Matrix<T> Data { get; internal set; }

    /// <summary>Criteria definitions including type and weight for each column.</summary>
    public CrispCriterionDefinition<T>[] Criteria { get; internal set; }

    internal static CrispMcdaProblem<T> Create(Matrix<T> data, CrispCriterionDefinition<T>[] criterias) => new(data, criterias);
}
