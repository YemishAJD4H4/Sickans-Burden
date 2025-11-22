using Godot;
using System;

public partial class Global : Node
{
	public static CharacterBody2D playerBody; //Globalize the player characther variable, in order to get access from every class
	
	public static bool playerAlive; 
	public static Area2D playerDamageZone; 
	public static int playerDamageAmount; 
	
	
	public static Area2D enemyDamageZone;
	public static int enemyDamageAmount; 
	
	public static int CurrentWave; 
	public static bool MovingToNextWave; 
	
	public static int HighScore = 0; 
	public static int CurrentScore; 
	public static int PreviousScore; 
	
}
