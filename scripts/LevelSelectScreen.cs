using Godot;
using System;

public partial class LevelSelectScreen : CanvasLayer
{
	public int LevelSelected = 1;
	public int NumLevels = 7;
	public int NumLevelsPart2 = 5;
	public static bool part2Unlocked = false;//false; //= //change to true for testing world 2
	public static bool part1 = true;//true; //= //change to false for testing world 2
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
		// GD.Print(part2Unlocked);//=
		if (part1)
		{
			GetNode<Node2D>("Part2").Hide();
			for (int i = 1; i <= NumLevels; i++) {
				GetNode<LevelNum>("Part1/LevelNum" + i).OnLevelSelectOpen();
			}
			if (part2Unlocked)
			{
				GetNode<Button>("Part1/ToPart2").Show();
			}
			else
			{
				GetNode<Button>("Part1/ToPart2").Hide();
			}
		}
		else
		{
			GetNode<Node2D>("Part2").Show();
			for (int i = 1; i <= NumLevelsPart2; i ++)
			{
				GetNode<LevelNum>("Part2/LevelNum" + i).OnLevelSelectOpen();
			}
		}
		Show();
	}
	public void OnSelectLevel() {
		if (part1)
		{
			MainGame.levelNum = LevelSelected;
			if (GetParent().Name != "MainGame")
			{
				GetTree().ChangeSceneToFile("res://scenes/main_game.tscn");
			}
			else
			{
				GetNode<MainGame>("..").SetupLevel();
			}
		}
		else
		{
			MainGame2.levelNum = LevelSelected;
			if (GetParent().Name != "MainGame2")
			{
				GetTree().ChangeSceneToFile("res://scenes/main_game_2.tscn");
			}
			else
			{
				GetNode<MainGame2>("..").SetupLevel();
			}
		}
		Hide();
	}
	public void OnExit() {
		Hide();
	}
	public void UpdateSelectedLevel(int lvl) {
		Node2D part;
		if (part1)
		{
			part = GetNode<Node2D>("Part1");
		}
		else
		{
			part = GetNode<Node2D>("Part2");
		}
		GetNode<Label>("LevelSelected").Text = "You Selected: Level " + lvl;
		part.GetNode<Button>("LevelNum" + LevelSelected).SelfModulate = new Color("ffffff");
		part.GetNode<Button>("LevelNum" + lvl).SelfModulate = new Color("8c8c8c");
		LevelSelected = lvl;
	}

	public void OnPart1Click()
	{
		part1 = true;
		UpdateSelectedLevel(1);
		OnShow();
	}
	public void OnPart2Click()
	{
		part1 = false;
		UpdateSelectedLevel(1);
		OnShow();
	}
	
}
