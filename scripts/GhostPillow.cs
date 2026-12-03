using Godot;
using System;

public partial class GhostPillow : Sprite2D
{
	[Export]
	public int pillowNum;
	private MainGame root;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		root = GetNode<MainGame>("..");
		Hide();
	}
	
	/* returns true or false if the level has hints*/ 
	public void ShowPillowHint() {
		if (root.HintNum >= pillowNum) {
			int lvlNum = MainGame.levelNum;
			//sorry for this in advance
			switch (lvlNum) {
				case 2: 
					Show();
					switch (pillowNum) {
						case 1: PlacePillow(0f, 127, 713); break;
						case 2: PlacePillow(-1.544f, 511, 582); break;
						default: Hide(); break;
					}
					break;
				case 3: 
					Show();
					switch (pillowNum) {
						case 1: PlacePillow(0.36f, 669, 943); break;
						case 2: PlacePillow(-2.9f, 1181, 300); break;
						case 3: PlacePillow(-0.37f, 1250, 934); break;
					}
					break;
				case 4: 
					Show();
					switch (pillowNum) {
						case 1: PlacePillow(0.481f, 631, 817); break;
						case 2: PlacePillow(-2.416f, 1651, 100); break;
						case 3: PlacePillow(-0.64f, 1086, 796); break;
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
