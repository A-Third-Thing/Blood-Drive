using Godot;
using System;

[GlobalClass]
/// <summary>
/// A class for movement variables and calculations.
/// </summary>
public abstract partial class Movement : Node
{
    [Export] public float JumpImpulse {get;set;} = 20.0f;
    [ExportGroup("Speed")]
    [Export] public float BaseSpeed {get;set;}   = 14.0f;
    [Export] public float MaxSpeed {get;set;}    = 28.0f; 

    [ExportGroup("Acceleration")]
    [Export] public float GroundAccel {get;set;} = 50.0f;
    [Export] public float AirAccel {get;set;} = 10.0f;
    [Export] public float FallAccel {get;set;}   = 75.0f;

    public abstract Vector3 CalcMoveDir();
}
