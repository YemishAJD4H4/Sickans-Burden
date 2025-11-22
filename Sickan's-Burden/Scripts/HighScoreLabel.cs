using Godot;
using System;

public partial class HighScoreLabel : RichTextLabel
{
	private String DefaultText = "HIGH SCORE: "; 
	
	public override void _Process(double delta)
	{
		string text = DefaultText + Global.HighScore.ToString();
		this.Text = text; 
	}
}
