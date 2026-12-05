using Godot;
using System;

public partial class Settings : CanvasLayer
{
	private Control panel;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		panel = GetNode<Control>("Panel");
		panel.Hide();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnSettingsPressed()
	{
		if (panel.Visible)
		{
			panel.Hide();
		}
		else
		{
			panel.Show();
		}
	}
	public void OnLevelSelectPressed()
	{
		GetParent().GetNode<LevelSelectScreen>("LevelSelectScreen").OnShow();
		panel.Hide();
	}

	public void OnQuitPressed()
	{
		
	}
}
