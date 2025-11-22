using Godot;
using System;

public partial class DeathScreen : Control
{
	public override void _Ready()
	{
		GetNode<Button>("BackToTheMenu").Connect("pressed", new Callable(this, nameof(BackToTheMenuPressed)));
	}
	
	private void BackToTheMenuPressed(){
		GetTree().ChangeSceneToFile("res://Scenes/main_menu.tscn");
	}
}
