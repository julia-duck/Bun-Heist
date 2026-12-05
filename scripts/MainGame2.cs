using Godot;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Threading.Tasks.Dataflow;

public partial class MainGame2 : Node2D
{
	[Export]
	public int MaxPillowNum = 3;
	public int CurPillowNum = 0;
	public List<bool> pillowsUsed;
	public int NumBuns = 0;
	public GlobalSound globalSound;
	public Bun bun1;
	public Bun bun2;
	public Bun bun3;
	public int HintNum = 0;
	
	public static int levelNum = 1;
	public static int LevelsUnlocked = 1;
	public static int MaxLevels = 5; //=//~
	public Sprite2D bunCounter1;
	public Sprite2D bunCounter2;
	public Sprite2D bunCounter3;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		pillowsUsed = new List<bool>();
		Sprite2D caughtSprite = GetNode<Sprite2D>("Caught");
		caughtSprite.Hide();
		bunCounter1 = GetNode<Sprite2D>("BunCounter/BunGet1");
		bunCounter2 = GetNode<Sprite2D>("BunCounter/BunGet2");
		bunCounter3 = GetNode<Sprite2D>("BunCounter/BunGet3");

		for (int i = 1; i <= MaxPillowNum; i++) {
			pillowsUsed.Add(false);
			int rand = GD.RandRange(0, 4);
			GetNode<Pillow>("Pillow" + i).SetRandFrame(rand);
			GetNode<Pillow>("Pillow" + i).Show();
		}
		bun1 = GetNode<Bun>("Bun1");
		bun2 = GetNode<Bun>("Bun2");
		bun3 = GetNode<Bun>("Bun3");
		//bun1.Show();
		//bun2.Show();
		//bun3.Show();
		globalSound = GetNode<GlobalSound>("/root/GlobalSound");
		SetupLevel(); //comment out for testing levels
		LevelSelectScreen.part1 = false;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		for (int i = 0; i < MaxPillowNum; i++) {
			Pillow curPillow = GetNode<Pillow>("Pillow" + (i+1));
			if (pillowsUsed[i]){
				curPillow.Enable();
			}
			else {
				curPillow.Disable();
			}
		}
		bunCounter1.Show();
		bunCounter2.Show();
		bunCounter3.Show();
		if (NumBuns == 0) {
			bunCounter1.Hide();
			bunCounter2.Hide();
			bunCounter3.Hide();
		}
		else if (NumBuns == 1) {
			bunCounter2.Hide();
			bunCounter3.Hide();
		}
		else if (NumBuns == 2) {
			bunCounter3.Hide();
		}
	}
	public void GiveHint() {
		if (HintNum < MaxPillowNum) {
			HintNum++;
			for (int i = 1; i <= 3; i++) {
				GetNode<GhostPillowPool>("GhostPillowPool" + i).ShowPillowHint();
			}
			if (!HasHint(levelNum, HintNum + 1)) {
				GetNode<Button>("HintButton").Hide();
			}
		}
		else {
			GetNode<Button>("HintButton").Hide();
		}
	}
	/*Change if hints added*/
	private bool HasHint(int lvl, int pillowNum) {
		if (pillowNum > MaxPillowNum) {
			return false;
		}
		switch (lvl) {
			case 1: return true;
			case 2: return true;
			case 3: return true;
			case 4: return (pillowNum >= 2) ? false : true;
			case 5: return (pillowNum == 3) ? false : true;;
			default: return false;
		}
	}
	
	public void OnPillowButtonClick() {
		//give new pillow
		if (CurPillowNum < MaxPillowNum) {
			CurPillowNum += 1;
			bool added = false;
			int index = 0;
			for (int i = 0; i < CurPillowNum && !added; i++) {
				if (!pillowsUsed[i]) {
					pillowsUsed[i] = true;
					index = i;
					added = true;
				}
			}
			if (!added){
				GD.Print("Pillow not added");
			}
			GetNode<Pillow>("Pillow" + (index+1)).OnStop();
		}
	}

	public void OnStartButtonClick()
	{
		GD.Print("Level " + levelNum);
		GD.Print("---------------------");
		OnRetreatButtonClick();
		GetNode<Button>("PillowButton").Disabled = true;
	}
	public void OnRetreatButtonClick() {
		GetNode<Node2D>("Unfinished").Hide();
		GetNode<Sprite2D>("Baker").Hide();
		GetNode<Sprite2D>("Caught").Hide();
		//enable 3 buns collision shape
		bun1.EnableShape();
		bun2.EnableShape();
		bun3.EnableShape();
		NumBuns = 0;
		bun1.Show();
		bun2.Show();
		bun3.Show();
		GetNode<Button>("PillowButton").Disabled = false;
	}

	public async void OnLose() {
		GetNode<Sprite2D>("Baker").Position = new Vector2(2324, 576);
		GetNode<Sprite2D>("Baker").Show();
		globalSound.PlaySound("thump");
		await ToSignal(GetTree().CreateTimer(1.5f), SceneTreeTimer.SignalName.Timeout);
		AnimationPlayer ani = GetNode<AnimationPlayer>("BakerAni");
		ani.Play("caught");
		globalSound.PlaySound("stone_roll");
		await ToSignal(ani, AnimationPlayer.SignalName.AnimationFinished);
		Sprite2D caughtSprite = GetNode<Sprite2D>("Caught");
		if (GetNode<Sprite2D>("Baker").Visible) {
			caughtSprite.Show();
		}
	}
	
	public async void OnLevelComplete(Node2D hedgie)
	{
		if (NumBuns == 3)
		{	
			globalSound.PlaySound("success");
			var complete = GetNode<Node2D>("Complete");
			complete.Show();
			Button pB = GetNode<Button>("PillowButton");
			Button startB = GetNode<Button>("StartButton");
			Button stopB = GetNode<Button>("StopButton");
			pB.Disabled = true;
			startB.Disabled = true;
			stopB.Disabled = true;
			levelNum ++;
			if (LevelsUnlocked < levelNum) {
				LevelsUnlocked = levelNum;
			}
		}
		else
		{
			GetNode<Node2D>("Unfinished").Show();
		}
	}
	
	public void GetRidOfPillows() {
		for (int i = 0; i < MaxPillowNum; i++) {
			pillowsUsed[i] = false;
		}	
	}

	public void SetupLevel() {
		if (levelNum > MaxLevels)
		{
			Part2Cutscene.first = false;
			GetTree().ChangeSceneToFile("res://scenes/part_2_cutscene.tscn");
		}
		var complete = GetNode<Node2D>("Complete");
		Button pB = GetNode<Button>("PillowButton");
		Button startB = GetNode<Button>("StartButton");
		Button stopB = GetNode<Button>("StopButton");
		pB.Disabled = false;
		startB.Disabled = false;
		stopB.Disabled = false;
		complete.Hide();
		CurPillowNum = 0;
		GetRidOfPillows();
		HintNum = 0;
		HideGhostPillows();
		if (!HasHint(levelNum, 1)) {
			GetNode<Button>("HintButton").Hide();
		}
		else {
			GetNode<Button>("HintButton").Show();
		}
		NumBuns = 0;
		bun1.Show();
		bun2.Show();
		bun3.Show();
		switch (levelNum) {
			case 1:
				SetBunPos(952, 953, 1195, 1049, 706, 1043);
				SetBunUnderwater(true, true, true);
				MoveOffScreen(true, true, false);
				MoveSwan(991, 649);
				break;
			case 2:
				SetBunPos(1376, 565, 1257, 978, 634, 940);
				SetBunUnderwater(false, true, true);
				MoveOffScreen(false, true, true);
				MoveDonut1(991, 649);
				break;
			case 3:
				SetBunPos(1153, 442, 256, 727, 975, 177);
				SetBunUnderwater(false, false, false);
				MoveOffScreen(false, false, false);
				MoveDonut1(1600, 638);
				MoveDonut2(1158, 638);
				MoveSwan(712, 638);
				break;
			case 4:
				// SetBunPos(1071, 693, 975, 177, 574, 879);
				SetBunPos(1071, 693, 1150, 374, 574, 879);
				SetBunUnderwater(false, false, true);
				MoveOffScreen(true, true, false);
				MoveSwan(333, 641);
				break;
			case 5:
				SetBunPos(1272, 919, 628, 1100, 1150, 374);
				SetBunUnderwater(true, true, false);
				MoveOffScreen(false, true, false);
				MoveDonut1(350, 638);
				MoveSwan(1600, 638);
				break;
		}
	}
	private void HideGhostPillows() {
		for (int i = 1; i <= 3; i++) {
			GetNode<GhostPillowPool>("GhostPillowPool" + i).Hide();
		}
	}
	private void SetBunPos(int bun1X, int bun1Y, int bun2X, int bun2Y, int bun3X, int bun3Y) {
		bun1.Position = new Vector2(bun1X, bun1Y);
		bun2.Position = new Vector2(bun2X, bun2Y);
		bun3.Position = new Vector2(bun3X, bun3Y);
	}
	public void MoveDonut1(int x, int y) {
		GetNode<Node2D>("Donut1").Position = new Vector2(x, y);
	}
	public void MoveDonut2(int x, int y) {
		GetNode<Node2D>("Donut2").Position = new Vector2(x, y);
	}
	public void MoveSwan(int x, int y) {
		GetNode<Node2D>("Swan").Position = new Vector2(x, y);
	}

	//put whether or not the bun is underwater (to decide whether to use the regular or underwater sprite)
	public void SetBunUnderwater(bool bun1, bool bun2, bool bun3)
	{
		GetNode<Bun>("Bun1").Bubble(bun1);
		GetNode<Bun>("Bun2").Bubble(bun2);
		GetNode<Bun>("Bun3").Bubble(bun3);
	}

	public void MoveOffScreen(bool donut1, bool donut2, bool swan)
	{
		if (donut1)
		{
			MoveDonut1(-500, -500);
		}
		if (donut2)
		{
			MoveDonut2(-500, -500);
		}
		if (swan)
		{
			MoveSwan(-500, -500);
		}
	}
}
