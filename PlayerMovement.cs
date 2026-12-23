using Godot;
using System;

public partial class PlayerMovement : CharacterBody3D
{
	[Export] 
	public int speed { get; set; } = 14;

	[Export] 
	public int fallAcceleration { get; set; } = 75;

	[Export] public float jumpstrength { get; set; } = 75;
	
	private Vector3 _targetVelocity = Vector3.Zero;

	public override void _PhysicsProcess(double delta)
	{
		var direction = Vector3.Zero;

		if (Input.IsActionPressed("move_right"))
		{
			direction.X += 1;
		}

		if (Input.IsActionPressed("move_left"))
		{
			direction.X -= 1;
		}

		if (Input.IsActionPressed("move_forward"))
		{
			direction.Z -= 1;
		}

		if (Input.IsActionPressed("move_backwards"))
		{
			direction.Z += 1;
		}

		

		if (direction != Vector3.Zero)
		{
			direction = direction.Normalized();

			GetNode<Node3D>("Pivot").Basis = Basis.LookingAt(direction);
			
		}
		// Ground velocity
		_targetVelocity.X = direction.X * speed;
		_targetVelocity.Z = direction.Z * speed;

		// Vertical velocity
		if (!IsOnFloor()) // If in the air, fall towards the floor. Literally gravity
		{
			_targetVelocity.Y -= fallAcceleration * (float)delta;
		}
		else
		{
			if (Input.IsActionJustPressed("jump"))
			{
				_targetVelocity.Y = jumpstrength;
			}
			else
			{
				_targetVelocity.Y = 0;
			}
		}

		// Moving the character
		Velocity = _targetVelocity;
		MoveAndSlide();
	}
} 
