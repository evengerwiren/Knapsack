extern alias legacy;

using LegacySolver = legacy::Optimal.Knapsack.ZeroOneKnapsackSolver;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Optimal.Knapsack;

namespace KnapsackTests;

[TestClass]
public sealed class SolverParityTests
{
	[TestMethod]
	public void GetSelectedItems_ReadmeSample_MatchesLegacySolver()
	{
		var weights = new[] { 23, 26, 20, 18, 32, 27, 29, 26, 30, 27 };
		var values = new[] { 505d, 352, 458, 220, 354, 414, 498, 545, 473, 543 };

		AssertSameSelection(weights, values, weights.Length, 67);
	}

	[TestMethod]
	public void GetSelectedItems_PositiveWeights_MatchesLegacySolver()
	{
		var random = new Random(20261207);

		for (var caseIndex = 0; caseIndex < 400; caseIndex++)
		{
			var length = random.Next(0, 16);
			var weights = new int[length];
			var values = new double[length];
			for (var index = 0; index < length; index++)
			{
				weights[index] = random.Next(1, 21);
				values[index] = random.Next(-10, 80) * 0.5d;
			}

			var numItems = random.Next(0, length + 1);
			var capacity = random.Next(0, 50);
			AssertSameSelection(weights, values, numItems, capacity);
		}
	}

	[TestMethod]
	public void GetSelectedItems_ZeroWeightItem_ImprovesOnLegacyAndMatchesBruteForce()
	{
		// Legacy returns 0 as soon as capacity is 0, so it drops an already available free item
		// and then rejects the weight-1 item. Optimal value is 5 + 3.
		var weights = new[] { 0, 1 };
		var values = new[] { 5d, 3d };

		var legacySelection = new LegacySolver(weights, values).GetSelectedItems(2, 1);
		var current = new ZeroOneKnapsackSolver(weights, values);
		var currentSelection = current.GetSelectedItems(2, 1);

		Assert.AreEqual(5d, SumSelected(values, legacySelection));
		CollectionAssert.AreEqual(new[] { true, true }, currentSelection);
		Assert.AreEqual(8d, current.Objective);
		Assert.AreEqual(8d, BruteForceValue(weights, values, 2, 1));
	}

	[TestMethod]
	public void GetSelectedItems_RandomInputs_MatchesBruteForceOptimum()
	{
		var random = new Random(20261207);

		for (var caseIndex = 0; caseIndex < 400; caseIndex++)
		{
			var length = random.Next(0, 16);
			var weights = new int[length];
			var values = new double[length];
			for (var index = 0; index < length; index++)
			{
				weights[index] = random.Next(0, 21);
				values[index] = random.Next(-10, 80) * 0.5d;
			}

			var numItems = random.Next(0, length + 1);
			var capacity = random.Next(0, 50);
			var legacySelection = new LegacySolver(weights, values).GetSelectedItems(numItems, capacity);
			var current = new ZeroOneKnapsackSolver(weights, values);
			current.GetSelectedItems(numItems, capacity);

			var expected = BruteForceValue(weights, values, numItems, capacity);
			Assert.AreEqual(expected, current.Objective, 0d, $"Case {caseIndex} did not reach the brute-force optimum.");
			Assert.IsTrue(
				SumSelected(values, legacySelection) <= current.Objective,
				$"Case {caseIndex}: legacy value exceeded the new solver.");
		}
	}

	private static void AssertSameSelection(int[] weights, double[] values, int numItems, int capacity)
	{
		var legacy = new LegacySolver(weights, values);
		var current = new ZeroOneKnapsackSolver(weights, values);

		var legacySelection = legacy.GetSelectedItems(numItems, capacity);
		var currentSelection = current.GetSelectedItems(numItems, capacity);
		var description =
			$"weights=[{string.Join(',', weights)}], values=[{string.Join(',', values)}], numItems={numItems}, capacity={capacity}";

		CollectionAssert.AreEqual(legacySelection, currentSelection, description);
		Assert.AreEqual(SumSelected(values, legacySelection), current.Objective, 0d, description);
		Assert.AreEqual(BruteForceValue(weights, values, numItems, capacity), current.Objective, 0d, description);
		Assert.IsTrue(SumSelectedWeights(weights, currentSelection) <= capacity, description);
	}

	private static double BruteForceValue(int[] weights, double[] values, int numItems, int capacity)
	{
		var best = 0d;
		var combinations = 1 << numItems;
		for (var mask = 0; mask < combinations; mask++)
		{
			var weight = 0;
			var value = 0d;
			for (var index = 0; index < numItems; index++)
			{
				if ((mask & (1 << index)) == 0)
				{
					continue;
				}

				weight += weights[index];
				value += values[index];
			}

			if (weight <= capacity && value > best)
			{
				best = value;
			}
		}

		return best;
	}

	private static double SumSelected(double[] values, List<bool> selected)
	{
		var total = 0d;
		for (var index = 0; index < selected.Count; index++)
		{
			if (selected[index])
			{
				total += values[index];
			}
		}

		return total;
	}

	private static int SumSelectedWeights(int[] weights, List<bool> selected)
	{
		var total = 0;
		for (var index = 0; index < selected.Count; index++)
		{
			if (selected[index])
			{
				total += weights[index];
			}
		}

		return total;
	}
}
