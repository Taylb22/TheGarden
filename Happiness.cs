using System.Drawing;
using TheGarden;

namespace Happiness;
public class HappyMan() {
	public void Act (Gardenkeeper keeper) {
		keeper.Move(
			Random.Shared.Next(-1, 2),
			Random.Shared.Next(-1, 2)
		);
	}
}

public class SadMan() {
	private int happines = 0;

	public void Act (Gardenkeeper keeper) {
		if (keeper.CountNeighborhood("happyman") > 0) {
			keeper.MoveToNext(
				"happyman",
				1,
				5,
				1
			);
			this.happines++;
		} else {
			return;
		}

		switch (this.happines) {
			case 10:
				keeper.ChangeColor(Color.Orange);
				break;
			case 20:
				keeper.ChangeColor(Color.Yellow);
				break;
			case 30:
				keeper.CreateEntityOnNeighborhood("happyman", 0);
				keeper.KillMe();
				break;
		}
	}
}