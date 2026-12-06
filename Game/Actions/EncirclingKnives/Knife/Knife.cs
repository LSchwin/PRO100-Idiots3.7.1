using Godot;
using System;

public partial class Knife : Character
{
    private Sprite2D sprite;
    public override void _Ready()
    {
        base._Ready();
        canTakeKb = false;
        sprite = GetNode<Sprite2D>("Model/Sprite");
    }

    public override bool TakeDamage(int damage)
    {
        flash = 0.5f;
        if (canDamage)
        {
            if (ITime > 0.05)
            {
                iTimer.Start();
                canDamage = false;
                GD.Print("now invincible");
            }
            Health -= 1;
            if (sprite.Frame + 2 < (sprite.Vframes * sprite.Hframes))
            {
                sprite.Frame += 2;
            }
            GD.Print($"I need healing!!!!!!!! ({Health})");
        }
        return Health == 0;
    }

    public void SetTeam(ETeam team)
    {
        GetNode<DamageArea>("DamageArea").Team = team;
        this.Team = team;
        if (Team is ETeam.Enemy)
        {
            SetCollisionLayerValue(2, true);
        }
        else
        {
            SetCollisionLayerValue(1, true);
        }
    }
}
