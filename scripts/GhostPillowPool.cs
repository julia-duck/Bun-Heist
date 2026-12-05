using Godot;
using System;

public partial class GhostPillowPool : Sprite2D
{
	[Export]
	public int pillowNum;
	private MainGame2 root;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		root = GetNode<MainGame2>("..");
		Hide();
	}
	
	/* returns true or false if the level has hints*/ 
	public void ShowPillowHint() {
		if (root.HintNum >= pillowNum) {
			int lvlNum = MainGame2.levelNum;
			//sorry for this in advance
			switch (lvlNum) {
				case 1: 
					Show();
					switch (pillowNum) {
						case 1: PlacePillow(-0.64181477f, 1273, 1095); break;
						case 2: PlacePillow(0.86718255f, 361, 888); break;
					}
					break;
				case 2: 
					Show();
					switch (pillowNum) {
						//case 1: PlacePillow( 0.7291196f, 485, 1009); break;
						//case 2: PlacePillow(-0.9394474f, 1329, 1042); break;
						//case 3: PlacePillow(0.23374318f, 1068, 696); break;
						case 1: PlacePillow(0.5201911f, 485, 857); break;
						case 2: PlacePillow(0.38260722f, 1035, 306); break;
						default: Hide(); break;
					}
					break;
				case 3: 
					Show();
					switch (pillowNum) {
						case 1: PlacePillow(-0.14743717f, 1349, 729); break;
						case 2: PlacePillow(0.5446508f, 193, 778); break;
						default: Hide(); break;
					}
					break;
				case 4: 
					Show();
					switch (pillowNum) {
						case 1: PlacePillow(0.70311016f, 535, 903); break;
						default: Hide(); break;
					}
					break;
				case 5: 
					Show();
					switch (pillowNum) {
						case 1: PlacePillow(0f, 1269, 1024); break;
						case 2: PlacePillow(0.59023976f, 551, 1133); break;
						default: Hide(); break;
					}
					break;
			}
		}
	}
	
	private void PlacePillow(float rotation, int x, int y) {
		Rotation = rotation;
		Position = new Vector2(x, y);
	}
}
