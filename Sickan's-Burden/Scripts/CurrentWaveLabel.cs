using Godot;
using System;

public partial class CurrentWaveLabel : RichTextLabel
{
	private String DefaultText = "CURRENT WAVE: "; 
	
	public override void _Process(double delta)
	{
		string text = DefaultText + Global.CurrentWave.ToString();
		this.Text = text; 
	}
}
