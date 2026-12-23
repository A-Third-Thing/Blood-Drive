using Godot;
using System;

public partial class PlayerCharacter : CharacterBody3D
{
	[Export] public Movement moveCalc {get;set;}
	[Export] public CameraControl camCtrl {get;set;}

	private Node3D _pivot;
	private Vector3 _targetVelocity = Vector3.Zero;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
		_pivot = GetNode<Node3D>("Pivot");

		if (camCtrl != null && camCtrl.CameraPivot == null)
		{
			camCtrl.CameraPivot = GetNode<Node3D>("CameraPivot");
		} // TODO: Else report error
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		if (moveCalc == null) return; // TODO: Report error

		float dt = (float)delta;
		Vector3 moveDir = moveCalc.CalcMoveDir();

		if (Input.IsActionPressed("player_move_jump")) {
			if (IsOnFloor())
			{
				// Jump
				_targetVelocity.Y = moveCalc.JumpImpulse;
			}
		}

		if (moveDir != Vector3.Zero)
		{
			moveDir = moveDir.Rotated(Vector3.Up, Rotation.Y).Normalized();
			_pivot.LookAt(GlobalPosition + moveDir, Vector3.Up);
		}

		_targetVelocity.X = moveDir.X * moveCalc.BaseSpeed;
		_targetVelocity.Z = moveDir.Z * moveCalc.BaseSpeed;
		if (!IsOnFloor()) _targetVelocity.Y -= moveCalc.FallAccel * dt;

		Velocity = _targetVelocity;
		MoveAndSlide();
	}

    public override void _UnhandledInput(InputEvent @event)
    {
        camCtrl.RotateCamera(@event);
    }


}
