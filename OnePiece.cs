using System.Drawing;
using TheGarden;

namespace OnePiece;
public class Treasure {
	public void Act(Gardenkeeper keeper) {

	}
};

public class Pirate {
	private bool happy = false;
	private Tuple<int, int> center;

	public void Act(Gardenkeeper keeper) {
		if (happy) {
			keeper.ChangeColor(Color.Yellow);
			Dance(keeper);
			return;
		}

		if (keeper.CountNeighborhood("treasure", 5) > 0) {
			keeper.MoveToNext(
				"treasure",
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

		if (keeper.KillEntityOnNeighborhood("treasure", 1)) {
			this.happy = true;
			this.center = Tuple.Create(
				keeper.GetMyXPosition(),
				keeper.GetMyYPosition()
			);
		}
	}

	private void Dance(Gardenkeeper keeper) {
		int myX = keeper.GetMyXPosition();
		int myY = keeper.GetMyYPosition();
		if (center.Item1 != myX ||
			center.Item2 != myY) {
				keeper.Move(
					center.Item1 - myX,
					center.Item2 - myY
				);
		} else {
			keeper.Move(
				Random.Shared.Next(-1, 2),
				Random.Shared.Next(-1, 2)
			);
		}
	}
}