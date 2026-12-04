using Godot;
using System;

public partial class LevelSelectScreen : CanvasLayer
{
	public int LevelSelected = 1;
	public int NumLevels = 7;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Hide();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void OnShow()
	{
		for (int i = 1; i <= NumLevels; i++) {
			GetNode<LevelNum>("LevelNum" + i).OnLevelSelectOpen();
		}
		Show();
	}
	public void OnSelectLevel() {
		MainGame.levelNum = LevelSelected;
		GetNode<MainGame>("..").SetupLevel();
		Hide();
	}
	public void OnExit() {
		Hide();
	}
	public void UpdateSelectedLevel(int lvl) {
		GetNode<Label>("LevelSelected").Text = "You Selected: Level " + lvl;
		GetNode<Button>("LevelNum" + LevelSelected).SelfModulate = new Color("ffffff");
		GetNode<Button>("LevelNum" + lvl).SelfModulate = new Color("8c8c8c");
		LevelSelected = lvl;
	}
	
}
