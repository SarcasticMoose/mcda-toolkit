using System.Numerics;
using LightResults;
using McdaToolkit.Core;
using McdaToolkit.Core.Abstractions;
using McdaToolkit.Fuzzy.Abstractions;

namespace McdaToolkit.Fuzzy.Pipeline;

/// <summary>Executes fuzzy MCDA methods against a validated fuzzy decision problem.</summary>
public class FuzzyPipelineExecutor<T>
    where T : struct, IFloatingPointIeee754<T>
{
    private readonly FuzzyMcdaProblem<T> _problem;

    internal FuzzyPipelineExecutor(FuzzyMcdaProblem<T> problem)
    {
        _problem = problem;
    }

    /// <summary>Executes the given method and returns its result.</summary>
    public Result<McdaSolved<T, TMcdaResult>> Execute<TMcdaResult>(IFuzzyMcdaMethod<T, TMcdaResult> method)
        where TMcdaResult : IMcdaResult<T>
        => Result.Success(new McdaSolved<T, TMcdaResult> { Solution = method.Execute(_problem) });
}
