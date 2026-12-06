using Godot;
using System;

public partial class ExplosiveDash : PassiveAction
{
    [Export]
    public int ExplosionDamage = 5;
    private PackedScene explosionScene;
    public override void SetOwner(Entity owner)
    {
        base.SetOwner(owner);
        if (owner is Player)
        {
            explosionScene = GD.Load<PackedScene>("uid://vvqotoj4crx");
            playerOwner.DashGhostSpawn += StartAction;
        }
    }

    public override void StartAction()
    {
        base.StartAction();
        Explosion explosionInst = explosionScene.Instantiate<Explosion>();
        explosionInst.team = ETeam.Player;
        explosionInst.Lifespan = 0.5f;
        explosionInst.ExplosionSize = 30;
        explosionInst.GlobalPosition = GlobalPosition;
        explosionInst.TopLevel = true;
        AddChild(explosionInst);
        explosionInst.SetDamage(ExplosionDamage);
        explosionInst.Explode();
    }
}
