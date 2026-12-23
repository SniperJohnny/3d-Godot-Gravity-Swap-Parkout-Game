using Godot;
using System;

public partial class PlayerMovement : CharacterBody3D
{

	public int health = 5;
	public int maxHealth = 5;
	[Export] 
	public int speed { get; set; } = 14;

	[Export] 
	public float fallAcceleration { get; set; } = 37.5f;

	[Export] public float jumpstrength { get; set; } = 25f;
	private bool hasswitchedgravityinair = false;

	private Transform3D lastValidLocation;
	
	private Vector3 _targetVelocity = Vector3.Zero;
	

	public override void _Ready()
	{
		lastValidLocation = this.Transform;
	}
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

			// Move relative to the camera view.
			var cameraRig = GetNodeOrNull<ThirdPersonCamera>("CameraRig");
			if (cameraRig != null)
			{
				direction = direction.Rotated(Vector3.Up, cameraRig.Yaw);
			}

			GetNode<Node3D>("Pivot").Basis = Basis.LookingAt(direction);
			
		}
		// Ground velocity
		_targetVelocity.X = direction.X * speed;
		_targetVelocity.Z = direction.Z * speed;

		// Vertical velocity
		if (!IsOnFloor()) // If in the air, fall towards the floor. Literally gravity
		{
			if (Input.IsActionJustPressed("swap_gravity") && !(hasswitchedgravityinair))
			{
				fallAcceleration = -fallAcceleration;
				jumpstrength = -jumpstrength;
				hasswitchedgravityinair = true;
			}
			_targetVelocity.Y -= fallAcceleration * (float)delta;
		}
		else
		{
			hasswitchedgravityinair = false;
			if (Input.IsActionJustPressed("swap_gravity"))
			{
				fallAcceleration = -fallAcceleration;
				jumpstrength = -jumpstrength;
				_targetVelocity.Y -= fallAcceleration * (float)delta;
			}
			else if (Input.IsActionJustPressed("jump"))
			{
				_targetVelocity.Y = jumpstrength;
			}
			else
			{
				_targetVelocity.Y = 0;
			}

			lastValidLocation = this.Transform;
		}

		// Moving the character
		Velocity = _targetVelocity;
		MoveAndSlide();
	}

	public void hasGoneOutOfBounds()
	{
		health -= 1;
		if (health <= 0)
		{
			//back to main Menu
		}
		else
		{
			this.Transform = lastValidLocation;
		}
	}
} 
