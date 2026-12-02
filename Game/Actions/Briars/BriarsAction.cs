using Godot;
using System;

public partial class BriarsAction : PassiveAction
{
    private Explosion explosion;
    [Export]
    private int damage;
    private bool isActioning;

    public override void _Ready()
    {
        explosion = GetNode<Explosion>("Explosion");
        explosion.SetDamage(damage);
    }

    public override void SetOwner(Entity owner)
    {
        base.SetOwner(owner);
        if(owner is Player)
        {
            playerOwner.GetHit += StartAction;
        }
    }

    public override async void StartAction()
    {
        if (!isActioning)
        {
            isActioning = true;
            explosion.team = Team;
            explosion.Explode();
            base.StartAction();
            await DelaysCS.Wait(0.2f);
            explosion.UnExplode();
            isActioning = false;
        }
    }

    public override void EndAction()
    {
        base.EndAction();
        playerOwner.GetHit -= StartAction;
    }
}
