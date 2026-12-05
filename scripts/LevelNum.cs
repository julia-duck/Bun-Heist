using Godot;
using System;

public partial class LevelNum : Button
{
	[Export]
	public int ButtonNum; 
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
	public void OnLevelSelectOpen()
	{
		int levels;
		if (LevelSelectScreen.part1)
		{
			levels = MainGame.LevelsUnlocked;
		}
		else
		{
			levels = MainGame2.LevelsUnlocked;
		}
		GD.Print("levels: " + levels);
		if (levels >= ButtonNum)
		{
			Disabled = false;
			Show();
		}
		else {
			Disabled = true;
			Hide();
		}
		// // //=debug (unlock all levels)
		// Disabled = false;
		// Show();
	}
	public void OnButtonPressed() {
		GetParent().GetNode<LevelSelectScreen>("..").UpdateSelectedLevel(ButtonNum);
	}
}
