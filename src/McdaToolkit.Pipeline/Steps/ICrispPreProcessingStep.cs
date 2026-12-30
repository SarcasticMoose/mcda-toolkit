using System.Numerics;
using LightResults;
using McdaToolkit.Core;
using McdaToolkit.Core.Abstractions;

namespace McdaToolkit.Pipeline.Steps;

/// <summary>Represents a single pre-processing step in an MCDA pipeline that works on a <see cref="CrispMcdaProblem{T}"/>.</summary>
public interface ICrispPreProcessingStep<T> : IPreProcessingStep<CrispMcdaProblem<T>, T>
    where T : struct, IFloatingPointIeee754<T>;
