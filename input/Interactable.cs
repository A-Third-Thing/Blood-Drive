using Godot;
using System;
using System.ComponentModel;

public partial class Interactable : Area3D
{
    [Signal] public delegate void InteractedEventHandler(Node3D interactor);
    [Export] public String PromptText {get;set;} = "Interact";
    [Export] public bool IsEnabled {get; internal set;} = true;
    // the key used to interact with this, in case we do multiple keybindings
    [Export] String Keybind {get;set;} = "player_interact";

    public Label3D PromptLabel {get;set;}

    public override void _Ready()
    {
        PromptLabel = GetNode<Label3D>("PromptLabel");
        PromptLabel.Text = PromptText;
        PromptLabel.Visible = false;
    }
    
    /// <summary>
    /// Executed when the object is interacted with.
    /// </summary>
    public void Interact(Node3D interactor)
    {
        if (!IsEnabled) return;
        EmitSignal(SignalName.Interacted, interactor);
    }

    public void Enable()
    {
        if (IsEnabled) return;
        IsEnabled = true;
        PromptLabel.Visible = true;
    }

    public void Disable()
    {
        if (!IsEnabled) return;
        IsEnabled = false;
        PromptLabel.Visible = false;
    }
}
