using Godot;
using System;

public partial class PlayerCharacter : CharacterBody3D
{
	[Export] public Movement MoveCalc {get;set;}
	[Export] public CameraControl CamCtrl {get;set;}
	[Export] public AnimationPlayer AnimPlayer {get;set;}

	private Node3D _pivot;
	private Vector3 _targetVelocity = Vector3.Zero;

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
		Vector3 moveDir = MoveCalc.CalcMoveDir();

		if (Input.IsActionPressed("player_move_jump")) {
			if (IsOnFloor())
			{
				// Jump
				_targetVelocity.Y = MoveCalc.JumpImpulse;
			}
		}

		if (moveDir != Vector3.Zero)
		{
			_pivot.LookAt(GlobalPosition + moveDir, Vector3.Up);
			AnimPlayer.Play("walk");
		}
		else
		{
			AnimPlayer.Play("idle");
		}

		_targetVelocity.X = moveDir.X * MoveCalc.BaseSpeed;
		_targetVelocity.Z = moveDir.Z * MoveCalc.BaseSpeed;
		if (!IsOnFloor()) _targetVelocity.Y -= MoveCalc.FallAccel * dt;

		Velocity = _targetVelocity;
		MoveAndSlide();
	}

    public override void _UnhandledInput(InputEvent @event)
    {
        CamCtrl.RotateCamera(@event);
    }


}
