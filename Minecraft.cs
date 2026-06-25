using TheGarden;

namespace Minecraft;
public class Mine {
	public void Act (Gardenkeeper keeper) {
		return;
	}
}

public class Pig {
	public void Act (Gardenkeeper keeper) {
		keeper.Move(
			Random.Shared.Next(-1, 2),
			Random.Shared.Next(-1, 2)
		);
	}
}

public class Player {
	double hunger = 20;
	public void Act (Gardenkeeper keeper) {
		this.hunger -= 0.2;

		if (this.hunger <= 10.0
			&& keeper.CountNeighborhood("pig", 5) > 0) {
				keeper.MoveToNext(
					"pig",
					1,
					5,
					1
				);
		} else {
			keeper.Move(
				Random.Shared.Next(-1,2),
				Random.Shared.Next(-1,2)
			);
		}

		if (keeper.CountNeighborhood("mine", 0) > 0) {
			keeper.KillEntityOnNeighborhood("mine", 0);
			keeper.CreateEntityOnNeighborhood("armoredplayer", 0);
			keeper.KillMe();
		}

		if (this.hunger <= 10.0
			&& keeper.CountNeighborhood("pig", 1) > 0) {
				keeper.KillEntityOnNeighborhood("pig", 1);
				this.hunger += 5;
				if (this.hunger > 20) {
					this.hunger = 20;
				}
		}

		if (this.hunger <= 0.0) {
			keeper.KillMe();
		}
	}
}

public class ArmoredPlayer () {
	double hunger = 20;
	public void Act (Gardenkeeper keeper) {
		this.hunger -= 0.2;

		if (this.hunger <= 10.0
			&& keeper.CountNeighborhood("pig", 5) > 0) {
				keeper.MoveToNext(
					"pig",
					1,
					5,
					1
				);
		} else {
			keeper.Move(
				Random.Shared.Next(-1,2),
				Random.Shared.Next(-1,2)
			);
		}

		if (this.hunger <= 10.0
			&& keeper.CountNeighborhood("pig", 1) > 0) {
				keeper.KillEntityOnNeighborhood("pig", 1);
				this.hunger += 5;
				if (this.hunger > 20) {
					this.hunger = 20;
				}
		}

		if (this.hunger <= 0.0) {
			keeper.KillMe();
		}
	}
}

public class Zombie {
	public void Act (Gardenkeeper keeper) {
		if (keeper.CountNeighborhood("armoredplayer", 5) > 0) {
				keeper.MoveToNext(
					"armoredplayer",
					1,
					5,
					1
				);
		} else if (keeper.CountNeighborhood("player", 5) > 0) {
			keeper.MoveToNext(
					"player",
					1,
					5,
					1
				);
		} else {
			keeper.Move(
				Random.Shared.Next(-1,2),
				Random.Shared.Next(-1,2)
			);
		}

		if (keeper.CountNeighborhood("armoredplayer", 1) > 0) {
			keeper.KillEntityOnNeighborhood("armoredplayer", 1);
			keeper.CreateEntityOnNeighborhood("player", 1);
			keeper.KillMe();
		} else if (keeper.CountNeighborhood("player", 1) > 0) {
			keeper.KillEntityOnNeighborhood("player", 1);
		}
	}
}

public class Explosion {
	private int Duration = 3;
	public void Act(Gardenkeeper keeper)
    {
        Duration--;
        if (Duration == 0)
            keeper.KillMe();
        
		if (keeper.CountNeighborhood("armoredplayer", 0) > 0) {
			 keeper.KillEntityOnNeighborhood("armoredplayer", 0);
			 keeper.CreateEntityOnNeighborhood("player", 1);
		}

        keeper.KillEntityOnNeighborhood("player", 0);
    }
}

public class Creeper {
	private int timer = 3;
	public void Act (Gardenkeeper keeper) {
		if (keeper.CountNeighborhood("armoredplayer", 5) > 0) {
				keeper.MoveToNext(
					"armoredplayer",
					1,
					5,
					1
				);
		} else if (keeper.CountNeighborhood("player", 5) > 0) {
			keeper.MoveToNext(
					"player",
					1,
					5,
					1
				);
		} else {
			keeper.Move(
				Random.Shared.Next(-1,2),
				Random.Shared.Next(-1,2)
			);
		}

		if (keeper.CountNeighborhood("armoredplayer", 1) > 0
			|| keeper.CountNeighborhood("player", 1) > 0)
		{
			this.timer--;
			if (this.timer == 0) {
				keeper.CreateEntityOnNeighborhood("explosion", 0);
				for (int i = 1; i < 4; i++)
					{
						keeper.CreateEntityOnNeighborhood("explosion", 0, i);
						keeper.CreateEntityOnNeighborhood("explosion", 0, -i);
						keeper.CreateEntityOnNeighborhood("explosion", i, 0);
						keeper.CreateEntityOnNeighborhood("explosion", -i, 0);
					}
				keeper.KillMe();
			}
		}
	}
}