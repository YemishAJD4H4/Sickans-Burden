using Godot;
using System;

public partial class MainMenu : Control
{
	
	public override void _Ready()
	{
		GetNode<Button>("VBoxContainer/StartButton").Connect("pressed", new Callable(this, nameof(OnStartPressed)));
		GetNode<Button>("VBoxContainer/CreditsButton").Connect("pressed", new Callable(this, nameof(OnCreditsPressed)));
		GetNode<Button>("VBoxContainer/QuitButton").Connect("pressed", new Callable(this, nameof(OnQuitPressed)));
	}
	
	private void OnStartPressed(){
		GetTree().ChangeSceneToFile("res://Scenes/game.tscn"); 
	}
	private void OnCreditsPressed(){
		GetTree().ChangeSceneToFile("res://Scenes/credits.tscn"); 
	}
	private void OnQuitPressed(){
		GetTree().Quit();
	}
	
}
