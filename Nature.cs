using TheGarden;

namespace Nature;
public class Plant {
	private int energy = 0;

	public void Act (Gardenkeeper keeper) {
		this.energy += Random.Shared.Next(0, 10);

		if (this.energy > 100) {
			this.energy = 100;
		}

		if (this.energy > 50 && Random.Shared.Next(0, 100) < 5) {
			keeper.ReproduceOnNeighborhood(1);
			this.energy -= 100;
		}
	}
}

public class Cow {
	private int energy = 100;

	public void Act (Gardenkeeper keeper) {
		bool LowEnergy = (this.energy < 50);
		
		if (LowEnergy && keeper.CountNeighborhood("plant", 1) > 0) {
			keeper.KillEntityOnNeighborhood("plant", 1);
			this.energy += 5;
			return;
		}

		if (LowEnergy && 
			keeper.CountNeighborhood("plant", 5) > 0) {
				keeper.MoveToNext(
					"plant",
					1,
					5,
					1
				);
		} else {
			keeper.Move(
				Random.Shared.Next(-1, 2),
				Random.Shared.Next(-1, 2)
			);
		}

		if (!LowEnergy
			&& Random.Shared.Next(0, 100) < 15
			&& keeper.CountNeighborhood("cow", 1) > 0) {

				keeper.ReproduceOnNeighborhood(1);
				this.energy -= 50;
		}

		this.energy--;
		if (this.energy < 0) {
			keeper.CreateEntityOnNeighborhood("plant", 0);
			keeper.KillMe();
		}
	}
}

public class Wolf {
	private int energy = 100;

	public void Act (Gardenkeeper keeper) {
		bool LowEnergy = (this.energy < 50);
		
		if (LowEnergy && keeper.CountNeighborhood("cow", 1) > 0) {
			keeper.KillEntityOnNeighborhood("cow", 1);
			this.energy += 25;
			return;
		}

		if (LowEnergy && 
			keeper.CountNeighborhood("cow", 5) > 0) {
				keeper.MoveToNext(
					"cow",
					1,
					5,
					1
				);
		} else {
			keeper.Move(
				Random.Shared.Next(-1, 2),
				Random.Shared.Next(-1, 2)
			);
		}

		if (!LowEnergy
			&& Random.Shared.Next(0, 100) < 5
			&& keeper.CountNeighborhood("wolf", 1) > 0) {

				keeper.ReproduceOnNeighborhood(1);
				this.energy -= 5;
		}

		this.energy--;
		if (this.energy < 0) {
			keeper.CreateEntityOnNeighborhood("plant", 0);
			keeper.KillMe();
		}
	}
}