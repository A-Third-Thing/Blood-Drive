using Godot;
using System;

public partial class Hat : Node3D
{
    private Interactable _interactable;

    public override void _Ready()
    {
        _interactable = GetNode<Interactable>("Interactable");
    }


    public void _on_interacted(Node3D interactor)
    {
        this.Reparent(interactor);
        this.Position = new Vector3(0.0f, 2.6f, -0.1f);
        _interactable.Disable();
    }
}
