using Godot;

// Third-person orbit camera. Works with the mouse and the right stick.
// The CameraRig node is the child of the player. It has a PitchPivot child,
// and the Camera3D child sits behind the pivot along +Z.
public partial class ThirdPersonCamera : Node3D
{
	[Export] public float MouseSensitivity { get; set; } = 0.0025f;
	[Export] public float ControllerSensitivity { get; set; } = 2.5f;
	[Export] public float MinPitchDegrees { get; set; } = -70f;
	[Export] public float MaxPitchDegrees { get; set; } = 60f;
	[Export] public float Distance { get; set; } = 4f;
	[Export] public Vector3 TargetOffset { get; set; } = new Vector3(0f, 1.2f, 0f);

	private Node3D _pivot;
	private Camera3D _camera;
	private Node3D _target;

	private float _yaw;
	private float _pitch;

	public override void _Ready()
	{
		_target = GetParent() as Node3D;
		TopLevel = true;

		_pivot = GetNode<Node3D>("PitchPivot");
		_camera = GetNode<Camera3D>("PitchPivot/Camera3D");

		// Take the values from the settings menu.
		MouseSensitivity = Settings.MouseSensitivity;
		ControllerSensitivity = Settings.ControllerSensitivity;
		Distance = Settings.CameraDistance;

		_camera.Position = new Vector3(0f, 0f, Distance);
		_camera.Current = true;

		Input.MouseMode = Input.MouseModeEnum.Captured;

		if (_target != null)
		{
			GlobalPosition = _target.GlobalPosition + TargetOffset;
		}

		ApplyRotation();
	}

	public override void _Process(double delta)
	{
		float dt = (float)delta;

		// Right stick look.
		Vector2 stick = Input.GetVector("camera_left", "camera_right", "camera_up", "camera_down");
		if (stick != Vector2.Zero)
		{
			float invert = Settings.InvertY ? -1f : 1f;
			_yaw -= stick.X * Settings.ControllerSensitivity * dt;
			_pitch -= stick.Y * Settings.ControllerSensitivity * dt * invert;
			ClampPitch();
		}

		// Pick up changes from the settings menu.
		Distance = Settings.CameraDistance;

		// Follow the player.
		if (_target != null)
		{
			GlobalPosition = _target.GlobalPosition + TargetOffset;
		}

		ApplyRotation();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseMotion motion && Input.MouseMode == Input.MouseModeEnum.Captured)
		{
			float invert = Settings.InvertY ? -1f : 1f;
			_yaw -= motion.Relative.X * Settings.MouseSensitivity;
			_pitch -= motion.Relative.Y * Settings.MouseSensitivity * invert;
			ClampPitch();
		}
	}

	// Yaw of the camera in radians. The player can use it for camera-relative movement.
	public float Yaw => _yaw;

	private void ClampPitch()
	{
		_pitch = Mathf.Clamp(_pitch, Mathf.DegToRad(MinPitchDegrees), Mathf.DegToRad(MaxPitchDegrees));
	}

	private void ApplyRotation()
	{
		Rotation = new Vector3(0f, _yaw, 0f);
		_pivot.Rotation = new Vector3(_pitch, 0f, 0f);
		_camera.Position = new Vector3(0f, 0f, Distance);
	}

}
