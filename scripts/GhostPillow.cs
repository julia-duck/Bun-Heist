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
						//case 1: PlacePillow(-0.08f, 639, 1005); break;
						//case 2: PlacePillow(-0.73f, 1251, 970); break;
					}
					break;
				case 4: 
					Show();
					switch (pillowNum) {
						// case 1: PlacePillow(0.481f, 631, 817); break;
						// case 2: PlacePillow(-2.416f, 1651, 100); break;
						// case 3: PlacePillow(-0.64f, 1086, 796); break;
						// case 1: PlacePillow(-2.4383621f, 1658, 104); break;
						// case 1: PlacePillow(-1.056345f, 1902, 388); break;
						// case 2	: PlacePillow(1.5549246f, 57, 49); break;
						case 1: PlacePillow(0.4756952f, 629, 819);break;
						case 2: PlacePillow(-2.3968225f, 1655, 106);break;
						case 3: PlacePillow(-0.26916748f, 1058, 828);break;
					}
					break;
				case 5:
					Show();
					switch (pillowNum) {
						case 1: PlacePillow(0f, 711, 748); break;
						case 2: PlacePillow(-0.69f, 1465, 961); break;
					}
					break;
				case 6:
					Show();
					switch (pillowNum) {
						case 1: PlacePillow(0f, 1571, 945); break;
						case 2: PlacePillow(0f, 537, 614); break;
						case 3: PlacePillow(-0.92f, 1874, 650); break;
					}
					break;
				case 7:
					Show();
					switch (pillowNum) {
						case 1: PlacePillow(0.3f, 551, 779); break; //799
						case 2: PlacePillow(-1.06f, 1787, 320); break;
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
