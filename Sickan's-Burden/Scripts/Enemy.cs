using Godot;
using System;
using System.Collections.Generic; 

public partial class Enemy : CharacterBody2D
{
	public float Speed = 50.0f;
	public AnimatedSprite2D animatedSpriteEnemy;
	
	//Added BY Sickan
	public Vector2 dir; //Variable for the enemy's direction
	public bool is_enemy_chase;  //boolean to decide whenever if enemy is chasing the player
	private Timer _timer; //Timer variable
	private CharacterBody2D player; //Player Variable
	private Area2D area; 
	private Area2D AttackZone; 
	
	
	public int Health = 50; 
	public int HealthMax = 50; 
	public int HealthMin = 0; 
	private bool Dead = false; 
	private bool TakingDamage = false; 
	private bool IsRoaming = false; 
	private bool deathAnimPlayed = false;
	private int DamageToDeal = 20; 
	private bool CanTakeDamage = true;
	private bool IsAttacking = false;
	private float AttackDuration = 1.8f;  
	private float AttackHitTime = 1.1f;  
	
	private int PointsForKills = 100;  
	
	
	
	
	
	public override void _Ready()
	{
		is_enemy_chase = false; //Does enemy chase the player
		
		animatedSpriteEnemy = GetNode<AnimatedSprite2D>("AnimatedSprite2D"); //Assign the EnemySprite to animatedSpriteEnemy variable
		animatedSpriteEnemy.Connect("animation_finished", new Callable(this, "OnAnimationFinished"));

		
		area = GetNode<Area2D>("EnemyHitbox");
		area.AreaEntered += OnHitboxBodyEntered;
		
		_timer = GetNode<Timer>("Timer"); //Assign the Timer node to Timer variable
		_timer.Timeout += OnTimerTimeout;
		
		AttackZone = GetNode<Area2D>("EnemyDealDamageZone");
		AttackZone.AreaEntered += OnAttackZoneEntered;
	}
	
	
	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;
		
		
		Global.enemyDamageAmount = DamageToDeal; 
		Global.enemyDamageZone = GetNode<Area2D>("EnemyDealDamageZone");
		
		if(Global.playerAlive){
			is_enemy_chase = true; 
		} else if(!Global.playerAlive){
			is_enemy_chase = false; 
		}
		

		// Update movement logic
		player = Global.playerBody;
		
		
		if (!Dead)
		{
			
			if (!IsOnFloor())
			{
				velocity += GetGravity() * (float)delta; // Use project gravity
			}
			IsRoaming = true;

			if (!TakingDamage && is_enemy_chase)
			{
				var moveDir = (player.Position - Position).Normalized();
				velocity.X = moveDir.X * Speed; // keep gravity's Y value intact
			}
			else if (TakingDamage)
			{
				var knockbackDir = (player.Position - Position).Normalized() * -5;
				velocity = knockbackDir;
			}
			else
			{
				Speed = 50.0f; // Reset normal speed (you had 500 here!)
				velocity.X = dir.X * Speed; // Maintain direction
			}
			
			
		}
		else
		{
			velocity.X = 0; // Stop moving when dead
		}
		if (Dead) // Turn off the hitbox
		{
			Velocity = Vector2.Zero;
			DamageToDeal = 0;
		}

		
		CheckAttackZone();
		// Handle animation separatelya
		HandleAnimation();
		// Apply final velocity and move
		Velocity = velocity;
		MoveAndSlide();
		
		
	}

	

	
	
	//Times to choose between for how long should enemy move in a ceratain direction
	public void OnTimerTimeout(){
		_timer.WaitTime = Choose(new float[] { 1.0f, 1.5f, 2.0f });
		
		if(is_enemy_chase == false){
			dir = Choose(new Vector2[] { Vector2.Right, Vector2.Left});
		}
	}
	
	//Animation method for the enemy
	private async void HandleAnimation()
	{
		if (!Dead && !TakingDamage && !IsAttacking)
		{
			if (Velocity.X > 0)
				animatedSpriteEnemy.FlipH = false; // Facing right
			else if (Velocity.X < 0)
				animatedSpriteEnemy.FlipH = true; // Facing left

			// Play idle/walk animations
		if (Mathf.Abs(Velocity.X) > 1)
			animatedSpriteEnemy.Play("Walk");
		else
			animatedSpriteEnemy.Play("Idle");
		}
		
		else if (!Dead && TakingDamage && !IsAttacking)
		{
			animatedSpriteEnemy.Play("Hit");
			await ToSignal(GetTree().CreateTimer(0.77), SceneTreeTimer.SignalName.Timeout);
			TakingDamage = false; 
		} 
		
		else if (Dead && !deathAnimPlayed && !IsAttacking)
		{
			animatedSpriteEnemy.Play("Dead");
			deathAnimPlayed = true;
			OnAnimationFinished("Dead");
		}   

		if (IsAttacking)
			animatedSpriteEnemy.Play("Attack");
	}

	private void OnAttackZoneEntered(Node body)
	{
		if (body == Global.playerBody && !IsAttacking && !Dead)
		{
			StartAttack();
		}
	}
	
	private async void StartAttack()
	{
		IsAttacking = true;
		Velocity = Vector2.Zero; // Stop moving while attacking
		

		// Wait until the hit frame, if you want damage timing (optional)
		await ToSignal(GetTree().CreateTimer(AttackHitTime), SceneTreeTimer.SignalName.Timeout);

		// Damage is already handled in player, so we don’t do anything here

		// Wait until the attack animation finishes
		await ToSignal(GetTree().CreateTimer(AttackDuration - AttackHitTime), SceneTreeTimer.SignalName.Timeout);

		IsAttacking = false;
	}
	
	
	//Randomize method for the TIMER
	private T Choose<T>(T[] array)
	{
		// Shuffle using Fisher–Yates algorithm
		Random random = new Random();
		for (int i = array.Length - 1; i > 0; i--)
		{
			int j = random.Next(i + 1);
			(array[i], array[j]) = (array[j], array[i]);
		}
		return array[random.Next(array.Length)];
	}
	private void OnHitboxBodyEntered(Node body)
	{
		if(body == Global.playerDamageZone){
			var damage = Global.playerDamageAmount;
			TakeDamage(damage); 
			
		}
	}
	private async void TakeDamage(int damage)
	{
		if(Health > 0){
			Health -= damage; 
			TakingDamage = true; 
			if(Health <= 0){
				Health = 0; 
				Dead = true;
			}
			TakeDamageCooldown(1.0f);
			
		}
			
		

	}
	private void CheckAttackZone()
	{
		if (Dead || IsAttacking) return;

		if (AttackZone.OverlapsBody(Global.playerBody))
		{
			StartAttack();
		}
	}
	
	private async void TakeDamageCooldown(float waitTime){
		
		CanTakeDamage = false; // Start cooldown
		await ToSignal(GetTree().CreateTimer(waitTime), SceneTreeTimer.SignalName.Timeout); // Wait for 1 second
		CanTakeDamage = true; // Cooldown over
	}
	private async void OnAnimationFinished(string animName)
	{
		 if (animName == "Dead")
		{
			Global.CurrentScore += PointsForKills; 
			CollisionLayer = 0;
			CollisionMask = 0;
			await ToSignal(GetTree().CreateTimer(5), SceneTreeTimer.SignalName.Timeout);
			QueueFree(); 
		}
		else if (animName == "Hit")
		{
			TakingDamage = false; // End hit animation
		}
	}
}
