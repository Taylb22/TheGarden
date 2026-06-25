using TheGarden;

namespace City;
public class House {
	private int Timer { get; set; } = 30;

	public void Act (Gardenkeeper keeper) {
		Timer--;
		if (Timer > 0) {
			return;
		}

		int lucky = Random.Shared.Next(100);
		if (lucky < 100) {
			keeper.CreateEntityOnNeighborhood("house", 1);
		}
		this.Timer = 30;
	}
}