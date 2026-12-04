using Godot;
using System;

public partial class Part2Cutscene : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override async void _Ready()
	{
		var anim = GetNode<AnimationPlayer>("AnimationPlayer");
		anim.Play("part_2_cutscene");
		await ToSignal(anim, AnimationPlayer.SignalName.AnimationFinished);
		GetTree().ChangeSceneToFile("res://scenes/main_game_2.tscn");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
