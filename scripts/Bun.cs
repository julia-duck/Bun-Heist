using Godot;
using System;

public partial class Bun : Area2D
{
	[Export]
	public bool Underwater {get; set;} = false;
	public GlobalSound globalSound;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		if (Underwater)
		{
			GetNode<Node2D>("Bubble").Show();
		}
		globalSound = GetNode<GlobalSound>("/root/GlobalSound");
		Show();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnBodyEntered(Node2D hedgie)
	{
		Hide();
		CollisionShape2D colShape = GetNode<CollisionShape2D>("CollisionShape2D");
		colShape.SetDeferred("disabled", true);
		if (GetParent().Name == "MainGame")
		{
			MainGame par = GetNode<MainGame>("..");
			par.NumBuns++;
		}
		else
		{
			MainGame2 par = GetNode<MainGame2>("..");
			par.NumBuns++;
		}
		globalSound.PlaySound("collect_bun");
	}
	public void EnableShape() {
		CollisionShape2D colShape = GetNode<CollisionShape2D>("CollisionShape2D");
		colShape.Disabled = false;
	}

	public void Bubble(bool yes)
	{
		if (yes)
		{
			GetNode<Node2D>("Bubble").Show();
		}
		else
		{
			GetNode<Node2D>("Bubble").Hide();
		}
	}
}
