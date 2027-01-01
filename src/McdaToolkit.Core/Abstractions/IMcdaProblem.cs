using System.Numerics;

namespace McdaToolkit.Core.Abstractions;

/// <summary>
/// Marker for a decision problem the pipeline can run: a decision matrix paired with criterion definitions.
/// Implemented by <see cref="CrispMcdaProblem{T}"/> and by the problems of other numeric models, such as fuzzy ones.
/// </summary>
/// <typeparam name="T">Floating-point numeric type of the problem.</typeparam>
public interface IMcdaProblem<T>
    where T : struct, IFloatingPointIeee754<T>;
