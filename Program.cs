using System.Drawing;
using TheGarden;
using City;
using Scape;
using OnePiece;
using Happiness;
using Nature;
using RockPaperScissors;
using Minecraft;

var garden = new Garden();
garden.ChangeColor(Color.Gray);

garden.Add("explosion", Color.Orange);
garden.Add("armoredplayer", Color.Silver);
garden.AddRandom("pig", Color.Pink, 40);
garden.AddRandom("mine", Color.Black, 10);
garden.AddRandom("player", Color.Cyan, 10);
garden.AddRandom("zombie", Color.Green, 20);
garden.AddRandom("creeper", Color.LimeGreen, 20);
garden.Run();
