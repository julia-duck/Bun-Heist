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
						case 1: PlacePillow(0.71f, 453, 1037); break;
						case 2: PlacePillow(-1.12f, 1405, 1076); break;
						case 3: PlacePillow(0.2f, 966, 700); break;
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
