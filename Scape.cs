using TheGarden;

namespace Scape;
public class Police {
	public void Act (Gardenkeeper keeper) {
		keeper.Move(Random.Shared.Next(-1, 2),0);

		keeper.KillEntityOnNeighborhood("criminal", 0);
	}
}

public class Criminal {
	public void Act (Gardenkeeper keeper) {
		keeper.Move(0, Random.Shared.Next(-1, 2));
	}
}