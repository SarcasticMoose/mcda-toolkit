# McdaToolkit.Fuzzy

Fuzzy foundation of the [MCDA Toolkit](https://github.com/SarcasticMoose/mcda-toolkit). Ratings of alternatives and criterion weights can be given as triangular fuzzy numbers (l, m, u) or as linguistic terms such as "Good" or "Very High".

The package contains the fuzzy decision problem, its builders and validation, predefined linguistic scales and the pipeline that runs fuzzy methods.

You don't install it on its own: every fuzzy method package depends on it, so it comes with the method.

```bash
dotnet add package McdaToolkit.Extensions.Algorithms.FuzzyTopsis
```
