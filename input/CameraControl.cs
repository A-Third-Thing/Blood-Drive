using Godot;
using System;

[GlobalClass]
/// <summary>
/// A class for camera variables and calculations.
/// </summary>
public partial class CameraControl : Node
{
    [Export] public float RotationSpeed {get;set;}      = 12.0f;
    [Export] public float MouseSensitivity {get;set;}   = 0.005f; 
    [Export] public float MinPitch {get;set;}           = -0.9f;
    [Export] public float MaxPitch {get;set;}           = 0.8f;
    [Export] public Node3D CameraPivot;

    public void RotateCamera(InputEvent @event)
    {
        if (CameraPivot == null) return; // TODO: Report error

        if (@event is InputEventMouseMotion mouseMotion)
        {
            Vector3 cameraRotation = CameraPivot.Rotation;
            cameraRotation.X = Mathf.Clamp(
                cameraRotation.X - mouseMotion.Relative.Y * MouseSensitivity,
                MinPitch,
                MaxPitch
            );
            cameraRotation.Y = cameraRotation.Y - mouseMotion.Relative.X * MouseSensitivity;
            CameraPivot.Rotation = cameraRotation;
        }
    }
}
