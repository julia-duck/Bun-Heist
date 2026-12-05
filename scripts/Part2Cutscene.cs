using Godot;
using System;

public partial class Part2Cutscene : Node2D
{
	public static bool first = true;
	// Called when the node enters the scene tree for the first time.
	public override async void _Ready()
	{
		var anim = GetNode<AnimationPlayer>("AnimationPlayer");
		if (first)
		{
			anim.Play("part_2_cutscene");
			await ToSignal(anim, AnimationPlayer.SignalName.AnimationFinished);
			GetTree().ChangeSceneToFile("res://scenes/main_game_2.tscn");
		}
		else
		{
			GetNode<Node2D>("EndCutscene").Show();
			GetNode<Node2D>("Hedgie").Show();
			anim.Play("end_cutscene");
			await ToSignal(anim, AnimationPlayer.SignalName.AnimationFinished);
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
	public void OnBackButtonPressed()
	{
		MainGame2.levelNum = MainGame2.MaxLevels;
		GetTree().ChangeSceneToFile("res://scenes/main_game_2.tscn");
	}
}
