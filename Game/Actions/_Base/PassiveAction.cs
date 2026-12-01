using Godot;
using System;

public partial class PassiveAction : Node2D
{
    [Export]
    public Entity entityOwner = null;
    [Export]
    public ETeam Team { get; set; }
    [Signal]
    public delegate void ActionStartedEventHandler();
    [Signal]
    public delegate void ActionEndedEventHandler();

    public virtual void StartAction()
    {
        EmitSignal(SignalName.ActionStarted);
    }

    public virtual void EndAction()
    {
        EmitSignal(SignalName.ActionEnded);
    }
}
