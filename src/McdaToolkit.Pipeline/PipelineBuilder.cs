using System.Numerics;

namespace McdaToolkit.Pipeline;

/// <summary>
/// Entry point for building an MCDA processing pipeline. It holds no data of its own: the extension method of each
/// kind of problem, such as <see cref="CrispPipelineBuilderExtensions.ApplyCrispData{T}"/>, sets the decision problem
/// and moves on to the processing configuration phase.
/// </summary>
/// <typeparam name="T">Floating-point numeric type used by the decision problem.</typeparam>
public class PipelineBuilder<T> where T : struct, IFloatingPointIeee754<T>;
