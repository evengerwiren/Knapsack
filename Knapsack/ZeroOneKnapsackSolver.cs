namespace Optimal.Knapsack;

public sealed class ZeroOneKnapsackSolver
{
	private readonly int[] _weights;
	private readonly double[] _values;

	public ZeroOneKnapsackSolver(int[] weights, double[] values)
	{
		ArgumentNullException.ThrowIfNull(weights);
		ArgumentNullException.ThrowIfNull(values);

		if (weights.Length != values.Length)
		{
			throw new ArgumentException("Weights and values must have the same length.", nameof(values));
		}

		foreach (var weight in weights)
		{
			ArgumentOutOfRangeException.ThrowIfNegative(weight);
		}

		_weights = weights.ToArray();
		_values = values.ToArray();
	}

	public double Objective { get; private set; }

	public List<bool> GetSelectedItems(int numItems, int capacity)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(numItems);
		ArgumentOutOfRangeException.ThrowIfGreaterThan(numItems, _weights.Length);
		ArgumentOutOfRangeException.ThrowIfNegative(capacity);

		var bestValue = new double[numItems + 1, capacity + 1];
		var takeItem = new bool[numItems + 1, capacity + 1];

		for (var item = 1; item <= numItems; item++)
		{
			var weight = _weights[item - 1];
			var value = _values[item - 1];

			for (var remaining = 0; remaining <= capacity; remaining++)
			{
				var skip = bestValue[item - 1, remaining];
				if (weight <= remaining)
				{
					var include = bestValue[item - 1, remaining - weight] + value;
					if (include > skip)
					{
						bestValue[item, remaining] = include;
						takeItem[item, remaining] = true;
						continue;
					}
				}

				bestValue[item, remaining] = skip;
			}
		}

		var selected = new bool[numItems];
		var currentCapacity = capacity;
		for (var item = numItems; item >= 1; item--)
		{
			if (!takeItem[item, currentCapacity])
			{
				continue;
			}

			selected[item - 1] = true;
			currentCapacity -= _weights[item - 1];
		}

		Objective = 0;
		var selection = new List<bool>(numItems);
		for (var index = 0; index < numItems; index++)
		{
			selection.Add(selected[index]);
			if (selected[index])
			{
				Objective += _values[index];
			}
		}

		return selection;
	}
}
