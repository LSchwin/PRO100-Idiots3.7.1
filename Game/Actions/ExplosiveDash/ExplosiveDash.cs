using Godot;
using System;

public partial class ExplosiveDash : PassiveAction
{
    [Export]
    public int ExplosionDamage = 5;
    private PackedScene explosionScene;
    private PackedScene explosionSprite;

    public override void SetOwner(Entity owner)
    {
        base.SetOwner(owner);
        if (owner is Player)
        {
            explosionScene = GD.Load<PackedScene>("uid://vvqotoj4crx");
            explosionSprite = GD.Load<PackedScene>("uid://chtovilix43h6");
            playerOwner.DashGhostSpawn += StartAction;
        }
    }

    public override void StartAction()
    {
        base.StartAction();
        Explosion explosionInst = explosionScene.Instantiate<Explosion>();
        Sprite2D spriteInst = explosionSprite.Instantiate<Sprite2D>();
        explosionInst.team = ETeam.Player;
        explosionInst.Lifespan = 0.5f;
        explosionInst.ExplosionSize = 30;
        explosionInst.GlobalPosition = GlobalPosition;
        spriteInst.GlobalPosition = GlobalPosition;
        explosionInst.TopLevel = true;
        AddChild(explosionInst);
        explosionInst.AddChild(spriteInst);
        explosionInst.SetDamage(ExplosionDamage);
        explosionInst.Explode();
    }

    public override void Despawn()
    {
        playerOwner.DashGhostSpawn -= StartAction;
        base.Despawn();
    }
}
