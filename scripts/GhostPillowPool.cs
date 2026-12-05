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
						case 1: PlacePillow(0.6067672f, 343, 885); break;
						case 2: PlacePillow(-0.5549957f, 1271, 1106); break;
						case 3: PlacePillow(-3.9614599f, 680, 54); break;
						default: Hide(); break;
					}
					break;
				case 2: 
					Show();
					switch (pillowNum) {
						case 1: PlacePillow( 0.7291196f, 485, 1009); break;
						case 2: PlacePillow(-0.9394474f, 1329, 1042); break;
						case 3: PlacePillow(0.23374318f, 1068, 696); break;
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
						case 1: PlacePillow(0.9113108f, 1051, 779); break;
						case 2: PlacePillow(1.3642603f, 503, 852); break;
						case 3: PlacePillow(-4.6880035f, 582, 370); break;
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
