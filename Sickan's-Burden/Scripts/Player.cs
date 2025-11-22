using Godot;
using System;
using System.Threading.Tasks;

public partial class Player : CharacterBody2D
{
	public const float Speed = 130.0f;
	public const float JumpVelocity = -300.0f;

	private AnimatedSprite2D animatedSprite;
	
	private Area2D DealDamageZone;
	private string AttackType;
	private bool CurrentAttack;

	public int Health = 100; 
	public int HealthMax = 100; 
	public int HealthMin = 0; 
	private bool CanTakeDamage;
	private bool Dead;
	private bool isTakingDamage = false;
	
	private float timeInEnemyHitbox = 0f; // How long player has been in hitbox
	private bool playerInHitbox = false;
	
	public override void _Ready()
	{
		Global.playerBody = this;
		CurrentAttack = false;
		animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		DealDamageZone = GetNode<Area2D>("DealDamageZone");
		animatedSprite.AnimationFinished += OnAnimationFinished;
		Dead = false;
		CanTakeDamage = true;
		
		Global.playerAlive = true;
		
		
	}

	public override void _PhysicsProcess(double delta)
	{
		
		Vector2 velocity = Velocity;
		
		 
		// Apply gravity
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		Global.playerDamageZone = DealDamageZone;
		Vector2 direction = Input.GetVector("move_left", "move_right", "ui_up", "ui_down");

		if (!Dead)
		{
			// Jump
			if (Input.IsActionJustPressed("jump") && IsOnFloor())
			{
				velocity.Y = JumpVelocity;
			}

			// Horizontal movement
			if (direction != Vector2.Zero)
			{
				velocity.X = direction.X * Speed;
			}
			else
			{
				velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			}

			// Attack logic
			if (!CurrentAttack)
			{
				if (Input.IsActionJustPressed("left_mouse") || Input.IsActionJustPressed("right_mouse"))
				{
					CurrentAttack = true;
					AttackType = Input.IsActionJustPressed("left_mouse") ? "Light" : "Heavy";
					SetDamage(AttackType);
					HandleAttackAnimation(AttackType);
				}
			}

			// Animation logic
			if (!CurrentAttack)
			{
				if (direction != Vector2.Zero)
					animatedSprite.Play("Run");
				else
					animatedSprite.Play("Idle");
			}

			// Flip the sprite
			if (direction.X > 0)
			{
				animatedSprite.FlipH = false; // Facing right
				DealDamageZone.Scale = new Vector2(1, DealDamageZone.Scale.Y);
			}
			else if (direction.X < 0)
			{
				animatedSprite.FlipH = true; // Facing left
				DealDamageZone.Scale = new Vector2(-1, DealDamageZone.Scale.Y);
			}

			 CheckHitbox((float)delta);
		}

		// Final movement
		Velocity = velocity;
		MoveAndSlide();
	}

	private void CheckHitbox(float delta)
	{
		var hitboxNode = GetNodeOrNull<Area2D>("PlayerHitbox");
		if (hitboxNode == null) return; 

		var hitboxAreas = hitboxNode.GetOverlappingAreas();
		int damage = 0;

		if (hitboxAreas.Count > 0)
		{
			var hitbox = (Area2D)hitboxAreas[0];
			var parent = hitbox.GetParent();

			if (parent is Enemy){
				damage = Global.enemyDamageAmount;
				playerInHitbox = true; 
			}
			else
			{
			playerInHitbox = false;
			timeInEnemyHitbox = 0f;
		}

			// If in hitbox, accumulate time
			if (playerInHitbox)
			{
				timeInEnemyHitbox += delta;

				if (timeInEnemyHitbox >= 1.1f && CanTakeDamage)
				{
					TakeDamage(damage); 
					timeInEnemyHitbox = 0f; // reset timer after damage
				}
			}
			
				
		}
	}

	private async void TakeDamage(int damage)
	{
		if (damage == 0 || isTakingDamage) return; // prevent multiple hits

		isTakingDamage = true; // start invincibility
		CanTakeDamage = false;  // if you still use CanTakeDamage elsewhere

		
		await ToSignal(GetTree().CreateTimer(1.0), SceneTreeTimer.SignalName.Timeout);

		if (Health > 0)
		{
			Health -= damage;
			GD.Print("Player's health: " + Health);

			if (Health <= 0)
			{
				Health = 0;
				Dead = true;
				Global.playerAlive = false;
				
				HandleDeathAnimation(); 
			}

			TakeDamageCooldown(2.0f);
		}

		isTakingDamage = false; // allow damage again
		CanTakeDamage = true;
	}
	private async void HandleDeathAnimation(){
		Velocity = Vector2.Zero; //Player cant move
		SetPhysicsProcess(false); //Physics do not obey 
		 
		animatedSprite.Play("Death");
		
		await ToSignal(GetTree().CreateTimer(0.5f), "timeout");
		GetNode<Camera2D>("Camera2D").Zoom = new Vector2(4 ,4);
		
		await ToSignal(GetTree().CreateTimer(3.5), SceneTreeTimer.SignalName.Timeout);
		this.QueueFree();
		
		GetTree().ChangeSceneToFile("res://Scenes/death_screen.tscn");
		
		
	}
	private async void TakeDamageCooldown(float waitTime){
		
		CanTakeDamage = false; // Start cooldown
		await ToSignal(GetTree().CreateTimer(waitTime), SceneTreeTimer.SignalName.Timeout); // Wait for 1 second
		CanTakeDamage = true; // Cooldown over
	}

	private void HandleAttackAnimation(string AttackType)
	{
		if (CurrentAttack)
		{
			var animation = "Attack_" + AttackType;
			GD.Print(animation);
			animatedSprite.Play(animation);
			ToggleDamageCollisions(AttackType);
		}
	}

	public async Task ToggleDamageCollisions(string AttackType)
	{
		var DamageZoneCollision = DealDamageZone.GetNode<CollisionShape2D>("CollisionShape2D");
		float WaitTime = 0f;

		if (AttackType == "Heavy")
		{
			WaitTime = 0.67f;
		}
		else if (AttackType == "Light")
		{
			WaitTime = 0.42f;
		}

DamageZoneCollision.Disabled = false;
await ToSignal(GetTree().CreateTimer(WaitTime), SceneTreeTimer.SignalName.Timeout);
DamageZoneCollision.Disabled = true;
	}

	private void OnAnimationFinished()
	{
		CurrentAttack = false;
	}

	private int SetDamage(string AttackType)
	{
		 int CurrentDamageToDeal = 0;
 	 	 if (AttackType == "Light")
 		{
	 			CurrentDamageToDeal = 15;
 		}
 		else if (AttackType == "Heavy")
 		{
	 		CurrentDamageToDeal = 30;
 		}
 		Global.playerDamageAmount = CurrentDamageToDeal;
 		return CurrentDamageToDeal;
	}
	
	public void ResetHealth()
	{
		Health = HealthMax; 
		GD.Print("Player health reset to " + Health);
	}
}
