# MCDA Toolkit

The MCDA Toolkit is a flexible .NET library designed to support Multi-Criteria Decision Analysis (MCDA) processes. It assists developers and analysts in structuring, evaluating, and solving decision-making problems involving multiple, often conflicting, criteria. The toolkit provides a streamlined interface for implementing various MCDA methods, facilitating informed and transparent decision-making
## Getting started

```bash
dotnet add package McdaToolkit
```

## Extensions

The core package is intentionally minimal and does not include all available features.
Decision methods are provided as separate NuGet packages:

```
McdaToolkit.Extensions.*
```

Install only the extensions you need for your use case. Fuzzy methods also bring in `McdaToolkit.Fuzzy`, the fuzzy counterpart of this package.

Example:
```bash
dotnet add package McdaToolkit.Extensions.Algorithms.Vikor
```

## Example usage (VIKOR)

Below is a complete MCDA pipeline that ranks three laptops with the VIKOR method:

```csharp
using McdaToolkit.Core;
using McdaToolkit.Normalization;
using McdaToolkit.Normalization.Steps;
using McdaToolkit.Pipeline;
using McdaToolkit.Extensions.Algorithms.Vikor;

string[] laptops = ["Laptop A", "Laptop B", "Laptop C"];

var built = new PipelineBuilder<double>()
    .ApplyCrispData(problem =>
    {
        // One row per alternative, one column per criterion.
        problem.WithMatrix(new double[,]
        {
            // battery (h), weight (kg), price
            { 20, 2.0, 30000 },
            { 23, 2.8, 28000 },
            { 30, 1.5, 29000 },
        });
        problem.AddCriterion(c => c.WithName("Battery")
            .WithType(CriterionType.Benefit).WithWeight(0.5));
        problem.AddCriterion(c => c.WithName("Weight")
            .WithType(CriterionType.Cost).WithWeight(0.2));
        problem.AddCriterion(c => c.WithName("Price")
            .WithType(CriterionType.Cost).WithWeight(0.3));
    })
    .ApplyNormalizationStep(n => n.WithMethod(NormalizationMethod.Vector))
    .Build();

if (!built.IsSuccess(out var executor, out var buildError))
{
    Console.WriteLine($"Invalid input: {buildError.Message}");
    return;
}

var vikor = new VikorMethodBuilder<double>()
    .WithParameters(p => p.WithV(0.5))
    .Build();

if (executor.Execute(vikor).IsSuccess(out var byVikor))
{
    var best = byVikor.Solution.BestAlternativeIndex;   // int?, 1-based
    Console.WriteLine(best is int b ? $"VIKOR best: {laptops[b - 1]}" : "VIKOR: no clear winner");
}
```

## Next steps

See the full [documentation](https://sarcasticmoose.github.io/mcda-toolkit) for more details