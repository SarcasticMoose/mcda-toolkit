---
sidebar_position: 2
description: How the normalization step rescales each column, the five methods, and which to pick.
---

# Normalization

Criteria come in different units: hours, kilograms, prices in thousands. Some are better when higher,
some when lower. The normalization step turns every column into numbers on a common scale where
higher is always better, so the method can compare them.

```csharp
.ApplyNormalizationStep(n => n.WithMethod(NormalizationMethod.Vector))
```

Without `WithMethod`, the step uses `MinMax`.

:::warning[Add a normalization step when you have cost criteria]
The decision methods treat every column as higher-is-better. The normalization step is the only place
where `CriterionType.Cost` is applied. Without it, the laptops example ranks the most expensive
laptop first: price is treated as higher-is-better, and its large numbers dominate the other columns.
:::

## Two stages per column

The step works on one column at a time:

1. **Direction.** A `Benefit` column is left as it is. A `Cost` column is replaced by `max − x`, so the
   lowest value becomes the largest.
2. **Scale.** The chosen formula rescales the column.

Here is the price column from the laptops example, a cost criterion:

|  | Laptop A | Laptop B | Laptop C |
| --- | ---: | ---: | ---: |
| Price | 30 000 | 28 000 | 29 000 |
| after `max − x` | 0 | 2 000 | 1 000 |
| `MinMax` | 0.000 | 1.000 | 0.500 |
| `Max` | 0.000 | 1.000 | 0.500 |
| `Sum` | 0.000 | 0.667 | 0.333 |
| `Vector` | 0.000 | 0.894 | 0.447 |

The cheapest laptop, B, now has the highest value, and the most expensive one has 0. Battery life is a
benefit criterion, so it goes straight to the formula:

|  | Laptop A | Laptop B | Laptop C |
| --- | ---: | ---: | ---: |
| Battery (h) | 20 | 23 | 30 |
| `MinMax` | 0.000 | 0.300 | 1.000 |
| `Max` | 0.667 | 0.767 | 1.000 |
| `Sum` | 0.274 | 0.315 | 0.411 |
| `Vector` | 0.468 | 0.538 | 0.701 |
| `Logarithmic` | 0.314 | 0.329 | 0.357 |

## Methods

Each formula is applied to the column $x_1, \dots, x_m$ after the direction stage.

| Method | Formula | Result |
| --- | --- | --- |
| `MinMax` | $\dfrac{x_i - \min x}{\max x - \min x}$ | worst 0, best 1 |
| `Max` | $\dfrac{x_i}{\max x}$ | best 1 |
| `Sum` | $\dfrac{x_i}{\sum_k x_k}$ | column sums to 1 |
| `Vector` | $\dfrac{x_i}{\sqrt{\sum_k x_k^2}}$ | column has length 1 |
| `Logarithmic` | $\dfrac{\ln x_i}{\sum_k \ln x_k}$ | column sums to 1 |

## Which one to use

The choice changes the scores. For the laptops, scored with the method from [First ranking](../get-started/first-ranking.mdx), the order stays the same, but the gaps differ:

| Normalization | Laptop A | Laptop B | Laptop C |
| --- | ---: | ---: | ---: |
| `MinMax` | 0.173 | 0.454 | 0.788 |
| `Max` | 0.259 | 0.568 | 0.667 |
| `Sum` | 0.260 | 0.602 | 0.634 |
| `Vector` | 0.259 | 0.589 | 0.647 |

- **`Vector`** is a safe default.
- **`MinMax`** stretches every column to the full 0 to 1 range, which here spreads the scores furthest apart.
- Some methods rescale each column on their own. For them `MinMax`, `Max`, `Sum` and `Vector` give the
  same result; the method's page says when that's the case.

Some inputs give `NaN` instead of a number, and the run still returns a successful result:

- `Logarithmic` takes the logarithm of each value, so every value must be above zero. That rules out
  cost criteria: after `max − x` a cost column always contains a 0.
- `MinMax` on a column where every value is the same divides by zero. So does `Max` on such a column
  when it is a cost criterion.

Add one normalization step per pipeline. Each step runs on the output of the previous one, so a second
step would flip the cost columns back.
