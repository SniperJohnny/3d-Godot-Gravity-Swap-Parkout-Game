using Godot;
using System;
using System.Diagnostics;

public partial class OutOfBoundsScript : Area3D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		BodyEntered += _on_body_entered;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void _on_body_entered(Node body)
	{
		if (body is PlayerMovement player)
		{
			player.hasGoneOutOfBounds();
			GD.Print("player has gone out of bounds");
		}
	}
}
