using Godot;
using System;

public partial class Pillow : StaticBody2D
{
	[Export]
	public int pillowNum;
	
	public int frameNum = 1;
	public bool follow = false;
	public bool moveable = true;
	public bool rotate = false;
	public float XOffset = 0f;
	public float YOffset = 0f;

	public bool mouseOnPillow = false;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		InputPickable = true;
		moveable = true;
		rotate = false;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (follow) {
			if (Input.IsMouseButtonPressed(MouseButton.Left)) {
				Vector2 offset = new Vector2(XOffset, YOffset);
				GlobalPosition = GetViewport().GetMousePosition() + offset;
			}
			else {
				follow = false;
			}
		}
		if (rotate && moveable)
		{
			var mousePos = GetViewport().GetMousePosition();
			var deltaY = mousePos.Y - Position.Y;
			var deltaX = mousePos.X - Position.X;
			var angle =  -Math.Atan(deltaX / deltaY);
			if (deltaY > 0) //if the mouse is above
			{
				angle -= Math.PI;
			}
			Rotation = (float) angle;
		}
		GetNode<Sprite2D>("Sprite2D").Frame = frameNum;
	}

	public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx) {
		if (@event is InputEventMouseButton mouse && moveable) {
			Vector2 mousePos = GetViewport().GetMousePosition();
			Vector2 pillowPos = GlobalPosition;
			if (mouse.Pressed && mouseOnPillow)
			{
				XOffset = pillowPos.X - mousePos.X;
				YOffset = pillowPos.Y - mousePos.Y;
				follow = true;
			}
		}
	}
	public void SetRandFrame(int num) {
		frameNum = num;
	}
	public void OnStart() {
		moveable = false;
		GetNode<Node2D>("Buttons").Hide();
		
		//for hint system //=
		var parent = GetParent();
		bool print = false;
		if (parent.Name == "MainGame")
		{
			print = GetNode<MainGame>("..").pillowsUsed[pillowNum-1];
		}
		else if (parent.Name == "MainGame2") {
			print = GetNode<MainGame2>("..").pillowsUsed[pillowNum-1];
		}
		if (print) {
			// GD.Print("Pillow " + pillowNum);
			// GD.Print("Rotation: " + Rotation);
			// GD.Print("Coordinates: (" + Position.X + ", " + Position.Y + ")");
			GD.Print("Parameters for pillow " + pillowNum + " : (" + Rotation + "f, " + Position.X + ", " + Position.Y + ")");		
		}
		
	}

	public void OnStop() {
		moveable = true;
		GetNode<Node2D>("Buttons").Show();
	}
	
	public void OnRotateButtonDown()
	{
		rotate = true;
	}
	public void OnRotateButtonUp()
	{
		rotate = false;
	}
	public void OnDeletePressed()
	{
		if (moveable)
		{
			if (GetParent().Name == "MainGame")
			{
			 	MainGame root = GetNode<MainGame>("..");
				root.pillowsUsed[pillowNum-1] = false;
				root.CurPillowNum --;
			}
			else
			{
			 	MainGame2 root = GetNode<MainGame2>("..");
				root.pillowsUsed[pillowNum-1] = false;
				root.CurPillowNum --;
			}
		}
	}
	public void Disable()
	{
		Hide();
		GetNode<CollisionShape2D>("CollisionShape2D").Disabled = true;
	}
	public void Enable() {
		Show();
		GetNode<CollisionShape2D>("CollisionShape2D").Disabled = false;
	}

	public void OnMouseEntered()
	{
		mouseOnPillow = true;
	}
	public void OnMouseExited()
	{
		mouseOnPillow = false;
	}
}
