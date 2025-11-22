using Godot;
using System;

public partial class HealthBar : ProgressBar
{
	 private Node Parent;

	public override void _Ready()
	{
		Parent = GetParent();
	}

	public override void _Process(double delta)
	{
		
		if (Parent == null)
			return;

		
		int health = (int)Parent.Get("Health");
		int healthMax = (int)Parent.Get("HealthMax");
		int healthMin = (int)Parent.Get("HealthMin");

		Value = health;

		
		if (health != healthMax)
		{
			Visible = true;
			if (health == healthMin)
				Visible = false;
		}
		else
		{
			Visible = false;
		}
		
	}
}
