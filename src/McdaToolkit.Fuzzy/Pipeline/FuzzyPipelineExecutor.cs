using System.Numerics;
using McdaToolkit.Fuzzy.Defuzzification;
using McdaToolkit.Pipeline;
using McdaToolkit.Pipeline.Steps;

namespace McdaToolkit.Fuzzy.Pipeline;

/// <summary>Executes a pre-built MCDA processing pipeline against a fixed fuzzy decision problem.</summary>
public class FuzzyPipelineExecutor<T> : PipelineExecutor<FuzzyMcdaProblem<T>, T>
    where T : struct, IFloatingPointIeee754<T>
{
    internal FuzzyPipelineExecutor(
        IReadOnlyList<IPreProcessingStep<FuzzyMcdaProblem<T>, T>> steps,
        FuzzyMcdaProblem<T> problem)
        : base(steps, problem)
    {
    }

    /// <summary>
    /// Turns the fuzzy problem into a crisp one, so the same data can be ranked by a crisp method and the results
    /// compared. Every rating and weight is defuzzified with <paramref name="method"/>, and the weights are then
    /// divided by their sum so they add up to 1. Steps of this executor are not applied.
    /// </summary>
    /// <param name="method">How each triangular fuzzy number becomes one number.</param>
    /// <returns>
    /// The crisp pipeline stage, where steps such as normalization can be added before <c>Build</c>,
    /// which also reports the crisp validation errors.
    /// </returns>
    /// <remarks>Defuzzification drops the spread of each fuzzy number, so the crisp ranking can differ.</remarks>
    public AppliedCrispPipelineBuilder<T> Defuzzify(DefuzzificationMethod method)
        => AppliedCrispPipelineBuilder<T>.FromProblem(FuzzyProblemDefuzzifier<T>.ToCrisp(Problem, method));
}
