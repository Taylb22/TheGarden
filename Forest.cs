using TheGarden;

namespace Forest;
public class Tree {
	private int Timer {get; set;} = 30;

	public void Act (Gardenkeeper keeper) {
		Timer--;
		if (Timer > 0) {
			return;
		}
		Timer = 30;

		if (keeper.CountNeighborhood("tree", 1) > 6) {
			keeper.KillMe();
			return;
		}

		if (Random.Shared.Next(100) < 10) {
			keeper.CreateEntityOnNeighborhood("tree", 1);
		}
	}
}