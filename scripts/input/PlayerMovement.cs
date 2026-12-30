using Godot;
using System;

[GlobalClass]
public partial class PlayerMovement : Movement
{
    [Export] public CameraControl CamCtrl {get;set;}

    /// <summary>
    ///     Calculates the player's horizontal movement direction based on inputs.
    /// </summary>
    /// <returns>
    ///     A Vector3 representing the player's intended movement direction.
    /// </returns>
    public override Vector3 CalcMoveDir()
    {
        Vector3 moveDir = Vector3.Zero;

        if (Input.IsActionPressed("player_move_forward"))   moveDir.Z -= 1.0f;
        if (Input.IsActionPressed("player_move_back"))      moveDir.Z += 1.0f;
        if (Input.IsActionPressed("player_move_left"))      moveDir.X -= 1.0f;
        if (Input.IsActionPressed("player_move_right"))     moveDir.X += 1.0f;

        if (moveDir != Vector3.Zero) 
        {
            if (CamCtrl != null) moveDir = CamCtrl.GetFaceDirectionFlat() * moveDir;
            
            moveDir = moveDir.Normalized();
        }

        return moveDir;
    }

}
