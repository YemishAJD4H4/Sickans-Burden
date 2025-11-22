using Godot;
using System;

public partial class CurrentScoreLabel : RichTextLabel
{
	private String DefaultText = "CURRENT SCORE: "; 
	
	public override void _Process(double delta)
	{
		string text = DefaultText + Global.CurrentScore.ToString();
		this.Text = text; 
	}
}
