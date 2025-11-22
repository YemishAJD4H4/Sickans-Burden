using Godot;
using System;

public partial class PreviousRoundLabel : RichTextLabel
{
	private String DefaultText = "SCORE: "; 
	
	public override void _Process(double delta)
	{
		string text = DefaultText + Global.PreviousScore.ToString();
		this.Text = text; 
	}
}
