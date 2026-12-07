# Optimal.Knapsack

A zero/one knapsack solver for .NET 10. It uses the classic dynamic programming algorithm from https://en.wikipedia.org/wiki/Knapsack_problem.

Getting an optimal knapsack is as easy as this:

```csharp
var capacity = 67;
var weights = new int[] { 23, 26, 20, 18, 32, 27, 29, 26, 30, 27 };
var values = new double[] { 505, 352, 458, 220, 354, 414, 498, 545, 473, 543 };

var solver = new ZeroOneKnapsackSolver(weights, values);
var isInKnapsack = solver.GetSelectedItems(weights.Length, capacity);
double totalValue = solver.Objective;
```
