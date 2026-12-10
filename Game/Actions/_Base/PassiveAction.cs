using Godot;
using System;

public partial class PassiveAction : Node2D
{
    [Export]
    public Entity entityOwner = null;
    [Export]
    public Player playerOwner;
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

    public virtual void SetOwner(Entity owner)
    {
        if (owner is Player)
        {
            playerOwner = (Player)owner;
            //playerOwner.GetHit += StartAction;
            Team = ETeam.Player;
        }
        else
        {
            entityOwner = owner;
        }
    }
    public virtual void Despawn()
    {
        QueueFree();
    }
}
