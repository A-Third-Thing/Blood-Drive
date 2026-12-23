using Godot;
using System;
using System.ComponentModel;
using System.Numerics;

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
            Godot.Vector3 cameraRotation = CameraPivot.Rotation;
            cameraRotation.X = Mathf.Clamp(
                cameraRotation.X - mouseMotion.Relative.Y * MouseSensitivity,
                MinPitch,
                MaxPitch
            );
            cameraRotation.Y = cameraRotation.Y - mouseMotion.Relative.X * MouseSensitivity;
            CameraPivot.Rotation = cameraRotation;
        }
    }

    public Basis GetFacingDirection()
    {
        return CameraPivot.GlobalBasis;
    }

    /// <summary>
    /// Gets the direction the camera is facing, but only along the XZ planes.
    /// </summary>
    /// Useful for adjusting movement inputs.
    /// <returns></returns>
    public Basis GetFaceDirectionFlat()
    {
        Basis orientation = GetFacingDirection();

        // Remove Y-components of XZ axes
        orientation.X = new Godot.Vector3(orientation.X.X, 0f, orientation.X.Z).Normalized();
        orientation.Y = Godot.Vector3.Up;
        orientation.Z = new Godot.Vector3(orientation.Z.X, 0f, orientation.Z.Z).Normalized();

        return orientation;
    }
}
