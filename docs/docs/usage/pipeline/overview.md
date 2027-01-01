---
sidebar_position: 1
description: The five steps every ranking goes through, on one worked example.
---

# Overview

Every ranking goes through the same five steps, in this order:

1. **Describe the problem** with `ApplyCrispData`: the matrix and the criteria. See [Describing the problem](./problem.mdx).
2. **Add preprocessing steps**, such as `ApplyNormalizationStep`. See [Normalization](../normalization.md).
3. **Build**: `Build()` validates the input and gives you an executor. See [Build and execute](./build-and-execute.mdx).
4. **Run a method** with `executor.Execute(method)`.
5. **Read the result** from `Solution`.

This page follows one example through all five. It's the program from
[First ranking](../../get-started/first-ranking.mdx), with each step marked.

## In code

```csharp
var built = new PipelineBuilder<double>()
    // 1. Describe the problem
    .ApplyCrispData(problem =>
    {
        problem.WithMatrix(new double[,]
        {
            { 20, 2.0, 30000 },   // Laptop A: battery (h), weight (kg), price
            { 23, 2.8, 28000 },   // Laptop B
            { 30, 1.5, 29000 },   // Laptop C
        });
        problem.AddCriterion(c => c.WithName("Battery")
            .WithType(CriterionType.Benefit).WithWeight(0.5));
        problem.AddCriterion(c => c.WithName("Weight")
            .WithType(CriterionType.Cost).WithWeight(0.2));
        problem.AddCriterion(c => c.WithName("Price")
            .WithType(CriterionType.Cost).WithWeight(0.3));
    })
    // 2. Add preprocessing steps
    .ApplyNormalizationStep(n => n.WithMethod(NormalizationMethod.Vector))
    // 3. Build and validate
    .Build();

if (!built.IsSuccess(out var executor, out var error))
{
    Console.WriteLine(error.Message);
    return;
}

// 4. Run a method
var topsis = new TopsisMethodBuilder<double>().Build();
if (!executor.Execute(topsis).IsSuccess(out var solved)) return;

// 5. Read the result
var scores = solved.Solution.Alternatives;          // one entry per laptop, in input order
var best = solved.Solution.BestAlternativeIndex;    // 1-based: 3 = Laptop C
```

## The data at each step

This is what the numbers look like as they pass through the pipeline above:

|  | Input | After normalization | Score |
| --- | :---: | :---: | :---: |
| Laptop A | 20 · 2.0 · 30 000 | 0.468 · 0.524 · 0.000 | 0.259 |
| Laptop B | 23 · 2.8 · 28 000 | 0.538 · 0.000 · 0.894 | 0.589 |
| Laptop C | 30 · 1.5 · 29 000 | 0.701 · 0.852 · 0.447 | **0.647** |

After [normalization](../normalization.md) every column is on the same scale and higher is better in
all of them, including weight and price. The method only sees this normalized matrix and the weights.
How to fill in the matrix and criteria is on [Describing the problem](./problem.mdx); validation and
reading results are on [Build and execute](./build-and-execute.mdx).
