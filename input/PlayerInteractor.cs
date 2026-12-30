using Godot;
using System;

public partial class PlayerInteractor : ShapeCast3D
{
    private Label3D _promptLabel = null;
    private Interactable _currentTarget = null;

    public override void _PhysicsProcess(double delta)
    {
        Interactable targetInteractable = null;
        float closestObjDistance = float.MaxValue;

        // Constantly find the closest target
        if (this.IsColliding()) {
            for (int i = 0; i < this.GetCollisionCount(); i++)
            {
                if (this.GetCollider(i) is Interactable interactable &&
                    interactable.IsEnabled)
                {
                    float objDistance = 
                        this.GlobalPosition.DistanceSquaredTo(interactable.GlobalPosition);
                    
                    if (objDistance < closestObjDistance)
                    {
                        closestObjDistance = objDistance;
                        targetInteractable = interactable;
                    }
                }
            }
        }
        // If the target is no longer in range, update target and prompt
        else {
            if (_currentTarget != null)
            {
                _currentTarget = null;
                if (_promptLabel != null)
                {
                    _promptLabel.Visible = false;
                    _promptLabel = null;
                }
            }
        }

        // If the target is replaced, update target and prompt
        if (targetInteractable != _currentTarget)
        {
            _currentTarget = targetInteractable;
            _promptLabel = targetInteractable.PromptLabel;
            UpdatePrompt();
        }
    }

    private void UpdatePrompt()
    {
        if (_promptLabel == null) return;

        if (_currentTarget != null)
        {
            _promptLabel.Text = $"{_currentTarget.PromptText}";
            _promptLabel.Visible = true;
        }
        else
        {
            _promptLabel.Visible = false;
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("player_interact") && _currentTarget != null)
        {
            _currentTarget.Interact(GetOwner<Node3D>());
            GetViewport().SetInputAsHandled();
        }
    }

}
