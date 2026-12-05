using Godot;
using System;
using System.Numerics;

public partial class Hedgie : CharacterBody2D
{
	[Signal]
	public delegate void LoseEventHandler();
	[Export]
	public int StartX = 0;
	[Export]
	public int StartY = 0;
	[Export]
	public int StartVelocity = 500;
	[Export] //unexport later
	public int CushionBounciness = 1000;
	
	public const float Speed = 300.0f;
	public const float BuoyancyConst = 0.015f;
	public const float WaterSlowDown = 0.99f;
	public const int WaterY = 800;
	public float Gravity = 0.0003F;
	public bool EnablePhysics = false;
	public GlobalSound globalSound;
	public bool underwater = false;

	public override void _Ready()
	{
		globalSound = GetNode<GlobalSound>("/root/GlobalSound");
	}

	public override void _PhysicsProcess(double delta)
	{
		if (EnablePhysics)
		{
			Godot.Vector2 velocity = Velocity;
			// Add the gravity.
			Godot.Vector2 accel = Godot.Vector2.Zero;
			if (!IsOnFloor())
			{
				velocity += GetGravity() * (float)delta;
			}
			if (underwater)
			{
				var depth = (Position.Y - WaterY); //0 when hedgie is at top of water
				float WaterAccel = -(float) BuoyancyConst * depth * GetGravity().Y * (float) delta;
				velocity += new Godot.Vector2(0, WaterAccel);
				velocity *= WaterSlowDown;
			}
			Velocity = velocity;
			MoveAndSlide();
			int collisionCount = GetSlideCollisionCount();
			for (int i = 0; i < collisionCount; i++) {
				var info = GetSlideCollision(i);
				var collider = info.GetCollider();

				if (collider is StaticBody2D body)
				{
					var colliderLayer = body.GetCollisionLayer();
					//pillow
					if (colliderLayer == 8) { //1000 = layer 4
						Velocity += info.GetNormal() * new Godot.Vector2(CushionBounciness, CushionBounciness);
						globalSound.PlaySound("bounce");
					}
					//floor
					else if (colliderLayer == 16) //10000 = layer 5
					{
						EnablePhysics = false;
						Velocity = Godot.Vector2.Zero;
						EmitSignal(SignalName.Lose);
					}
				}
			}
		}
	}

	public void OnStartPhysics()
	{
		EnablePhysics = true;
		Position = new Godot.Vector2(StartX, StartY);
		Velocity = new Godot.Vector2(StartVelocity, 0);

	}
	public void OnStopPhysics()
	{
		EnablePhysics = false;
		Position = new Godot.Vector2(StartX, StartY);
		Velocity = Godot.Vector2.Zero;
	}
	public void OnFinishLevel(Node2D player)
	{
		EnablePhysics = false;
	}

	public void OnEnterWater(Node2D hedgie)
	{
		underwater = true;
	}
	public void OnExitWater(Node2D hedgie)
	{
		underwater = false;
	}
}
