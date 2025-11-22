using Godot;
using System;

public partial class Game : Node2D
{
	public int CurrentWave = 0;
	
	[Export]
	public PackedScene EnemyScene { get; set; } 
	
	
	
	
	private AnimationPlayer SceneTransitionAnimation; 
	
	public int StartingNodes; 
	public int CurrentNodes; 
	public bool WaveSpawnEnded; 
	
	public override void _Ready()
	{
		SceneTransitionAnimation = GetNode<AnimationPlayer>("SceneTransitionAnimation/AnimationPlayer");
		
		CurrentWave = 0; 
		Global.CurrentWave = CurrentWave; 
		Global.CurrentScore = 0;
		StartingNodes = GetChildCount(); //Amount of the child nodes WITHOUT the enemies
		CurrentNodes = GetChildCount();  // Amount of the nodes thorough the game
		//If Starting and Current nodes equals each other ==> Advance to the next wave
		PositionToNextWave(); 
		 
	}
	
	public async void PositionToNextWave(){
		if(CurrentNodes == StartingNodes){
			if(CurrentWave != 0){
				Global.MovingToNextWave= true; 
			}
			WaveSpawnEnded = false;
			SceneTransitionAnimation.Play("between_wave");
			CurrentWave += 1; 
			Global.CurrentWave = CurrentWave; 
			await ToSignal(GetTree().CreateTimer(0.5f), SceneTreeTimer.SignalName.Timeout);
			PrepareSpawn(2, 2);
			GD.Print("Current Wave: " + CurrentWave);
			if (Global.playerBody != null){
				((Player)Global.playerBody).ResetHealth();
			}
		}
		
	}
	
	public void PrepareSpawn(float Multiplier, int MobSpawns){
		float result = CurrentWave * Multiplier;
		int MobAmount = Mathf.RoundToInt(result);
		float MobWaitTime = 2.0f; 
		GD.Print("Mob Amount: " + MobAmount); 
		int MobSpawnRounds = MobAmount / MobSpawns;
		SpawnT(MobSpawnRounds, MobWaitTime); 
	}
	
	public async void SpawnT( int MobSpawnRounds, float MobWaitTime){
		Marker2D EnemySpawn1 = GetNode<Marker2D>("EnemySpawnPoint1");
		Marker2D EnemySpawn2 = GetNode<Marker2D>("EnemySpawnPoint2");
		
		if (MobSpawnRounds >= 1)
		{
			for (int i = 0; i < MobSpawnRounds; i++)
			{
				var enemy1 = EnemyScene.Instantiate<Node2D>();
				enemy1.GlobalPosition = EnemySpawn1.GlobalPosition;
				AddChild(enemy1);
				
				var enemy2 = EnemyScene.Instantiate<Node2D>();
				enemy2.GlobalPosition = EnemySpawn2.GlobalPosition;
				AddChild(enemy2);
				
				await ToSignal(GetTree().CreateTimer(MobWaitTime), SceneTreeTimer.SignalName.Timeout);
			}
			
		}
		WaveSpawnEnded = true; 
	}

	
	public override void _Process(double delta)
	{
		if(!Global.playerAlive){
			UpdateScore();
		}
		
		CurrentNodes = GetChildCount();
		
		if(WaveSpawnEnded){
			PositionToNextWave();
		}
	}
	
	public void UpdateScore(){
		
		Global.PreviousScore = Global.CurrentScore; 
		if(Global.CurrentScore > Global.HighScore){
			Global.HighScore = Global.CurrentScore; 
		}
		 
	}
}
