using Godot;
using System;

public partial class PlayerCharacter : CharacterBody3D
{
	[Export] public Movement MoveCalc {get;set;}
	[Export] public CameraControl CamCtrl {get;set;}
	[Export] public AnimationPlayer AnimPlayer {get;set;}

	private Node3D _pivot;
	private Node3D _currentVehicle = null;
	private Vector3 _lastVehiclePos = Vector3.Zero;
	private Vector3 _vehicleVelocity = Vector3.Zero;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
		_pivot = GetNode<Node3D>("Pivot");

		if (CamCtrl != null && CamCtrl.CameraPivot == null)
		{
			CamCtrl.CameraPivot = GetNode<Node3D>("CameraPivot");
		} // TODO: Else report error

		AnimPlayer.Play("idle");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		if (MoveCalc == null) return; // TODO: Report error

		float dt = (float)delta;
		Vector3 currentVelo = Velocity;

		// Vertical
		if (!IsOnFloor()) currentVelo.Y -= MoveCalc.FallAccel * dt;
		if (Input.IsActionPressed("player_move_jump")) {
			if (IsOnFloor())
			{
				// Jump
				currentVelo.Y = MoveCalc.JumpImpulse;
			}
		}

		// Horizontal
		Vector3 inputDir = MoveCalc.CalcMoveDir();
		Vector3 inputVelo = inputDir * MoveCalc.BaseSpeed;

		float accel = IsOnFloor() ? MoveCalc.GroundAccel : MoveCalc.AirAccel;

		currentVelo.X = Mathf.MoveToward(currentVelo.X, inputVelo.X, accel * dt);
		currentVelo.Z = Mathf.MoveToward(currentVelo.Z, inputVelo.Z, accel * dt);

		// Animation
		if (inputDir != Vector3.Zero)
		{
			_pivot.LookAt(GlobalPosition + inputDir, Vector3.Up);
			AnimPlayer.Play("walk");
		}
		else
		{
			AnimPlayer.Play("idle");
		}

		Velocity = currentVelo;
		MoveAndSlide();
	}

    public override void _UnhandledInput(InputEvent @event)
    {
        CamCtrl.RotateCamera(@event);
    }

	public void EnterVehicle(Node3D vehicle)
	{
		
	}
	
}
