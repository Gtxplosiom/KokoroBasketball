using Godot;
using System;

public partial class Player : CharacterBody3D
{
	public const float Speed = 5.0f;
	public const float JumpVelocity = 4.5f;

	[Export] public float cameraSensitivity = 0.002f;
    [Export] public float JoySensitivity = 0.1f;
	[Export] public RigidBody3D basketball;

	private Area3D _playerVicinity;

    private float cameraPitch = 0f;

    public override void _Ready()
    {
		_playerVicinity = GetNode<Area3D>("%PlayerVicinity");
		_playerVicinity.BodyEntered += OnBodyEntered;
		_playerVicinity.BodyExited += OnBodyExit;
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion)
		{
			RotateY(-mouseMotion.Relative.X * cameraSensitivity);

			cameraPitch -= mouseMotion.Relative.Y * cameraSensitivity;
			cameraPitch = Mathf.Clamp(cameraPitch, -1.5f, 1.5f);

			var cameraPivot = GetNode<Node3D>("%PlayerCamera");
			cameraPivot.Rotation = new Vector3(cameraPitch, 0, 0);
		}
    }

	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("shoot") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		// Handle joypad camera rotation
		Vector2 lookInput = Input.GetVector("look_left", "look_right", "look_up", "look_down");

        if (lookInput != Vector2.Zero)
        {
            // yaw (player rotation)
            RotateY(-lookInput.X * JoySensitivity);

            // pitch (camera pivot)
            cameraPitch -= lookInput.Y * JoySensitivity;
            cameraPitch = Mathf.Clamp(cameraPitch, -1.5f, 1.5f);

            var cameraPivot = GetNode<Node3D>("CameraPivot");

            Vector3 rot = cameraPivot.Rotation;
            rot.X = cameraPitch;
            cameraPivot.Rotation = rot;
        }

        // Get the input direction and handle the movement/deceleration.
        // As good practice, you should replace UI actions with custom gameplay actions.
        Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_up", "move_down");

		var camera = GetNode<Camera3D>("%PlayerCamera");
		Basis camBasis = camera.GlobalTransform.Basis;
		Vector3 forward = camBasis.Z;
		Vector3 right = camBasis.X;
		Vector3 direction = (right * inputDir.X + forward * inputDir.Y).Normalized();

		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	private void OnBodyEntered(Node3D body)
	{
		GD.Print(body, " in vicinity");
	}

	private void OnBodyExit(Node3D body)
	{
		GD.Print(body, " is now out of reach");
	}
}
