using Microsoft.VisualStudio.TestTools.UnitTesting;
using Optimal.Knapsack;

namespace KnapsackTests;

[TestClass]
public sealed class ZeroOneKnapsackSolverTests
{
	[TestMethod]
	public void GetSelectedItems_ReadmeSample_SelectsOptimalItems()
	{
		var capacity = 67;
		var weights = new[] { 23, 26, 20, 18, 32, 27, 29, 26, 30, 27 };
		var values = new[] { 505d, 352, 458, 220, 354, 414, 498, 545, 473, 543 };
		var solver = new ZeroOneKnapsackSolver(weights, values);

		var selected = solver.GetSelectedItems(weights.Length, capacity);

		CollectionAssert.AreEqual(
			new[] { true, false, false, true, false, false, false, true, false, false },
			selected);
		Assert.IsTrue(TotalWeight(weights, selected) <= capacity);
		Assert.AreEqual(1270d, solver.Objective);
		Assert.AreEqual(1270d, TotalValue(values, selected));
	}

	[TestMethod]
	public void GetSelectedItems_ZeroCapacity_SelectsNothing()
	{
		var solver = new ZeroOneKnapsackSolver([1], [10d]);

		var selected = solver.GetSelectedItems(1, 0);

		CollectionAssert.AreEqual(new[] { false }, selected);
		Assert.AreEqual(0d, solver.Objective);
	}

	[TestMethod]
	public void GetSelectedItems_EmptyInput_ReturnsEmptySelection()
	{
		var solver = new ZeroOneKnapsackSolver([], []);

		var selected = solver.GetSelectedItems(0, 10);

		Assert.AreEqual(0, selected.Count);
		Assert.AreEqual(0d, solver.Objective);
	}

	[TestMethod]
	public void GetSelectedItems_ItemHeavierThanCapacity_IsNotSelected()
	{
		var solver = new ZeroOneKnapsackSolver([5], [10d]);

		var selected = solver.GetSelectedItems(1, 4);

		CollectionAssert.AreEqual(new[] { false }, selected);
		Assert.AreEqual(0d, solver.Objective);
	}

	[TestMethod]
	public void Constructor_MismatchedLengths_Throws()
	{
		var weights = new[] { 1 };
		var values = new[] { 1d, 2d };

		Assert.ThrowsExactly<ArgumentException>(() => new ZeroOneKnapsackSolver(weights, values));
	}

	[TestMethod]
	public void Constructor_NullWeights_Throws()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => new ZeroOneKnapsackSolver(null!, [1d]));
	}

	[TestMethod]
	public void Constructor_NullValues_Throws()
	{
		Assert.ThrowsExactly<ArgumentNullException>(() => new ZeroOneKnapsackSolver([1], null!));
	}

	private static int TotalWeight(int[] weights, List<bool> selected)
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

	private static double TotalValue(double[] values, List<bool> selected)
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
}
