using TheGarden;

namespace RockPaperScissors;
public class Rock
{
	public void Act (Gardenkeeper keeper)
	{
		keeper.MoveToNext(
			"Scissors",
			1,
			50,
			1
		);

		if (keeper.CountNeighborhood("Scissors", 1) > 0)
		{
			keeper.KillEntityOnNeighborhood("Scissors", 1);
			keeper.ReproduceOnNeighborhood(0);
		}
	}
}

public class Paper
{
	public void Act (Gardenkeeper keeper)
	{
		keeper.MoveToNext(
			"rock",
			1,
			50,
			1
		);

		if (keeper.CountNeighborhood("rock", 1) > 0)
		{
			keeper.KillEntityOnNeighborhood("rock", 1);
			keeper.ReproduceOnNeighborhood(0);
		}
	}
}

public class Scissors
{
	public void Act (Gardenkeeper keeper)
	{
		keeper.MoveToNext(
			"paper",
			1,
			50,
			1
		);

		if (keeper.CountNeighborhood("paper", 1) > 0)
		{
			keeper.KillEntityOnNeighborhood("paper", 1);
			keeper.ReproduceOnNeighborhood(0);
		}
	}
}