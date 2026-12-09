using Godot;
using System;
using System.Threading.Tasks;

public partial class MagicBow : ProjectileAction
{
    private AnimatedSprite2D bowSprite;
    private int currentAnim = 0;
    private Direction direcFacing;
    public override void _Ready()
    {
        base._Ready();
        bowSprite = GetNode<AnimatedSprite2D>("BowSprite");
    }

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (!bowSprite.IsPlaying() && currentAnim == 1)
        {
            Fire(direcFacing);
        }
    }

    public override void Attack(Direction direc)
    {
        if (!chargingUp)
        {
            ChargeBow(direc);
        }
    }

    private void ChargeBow(Direction direc)
    {
        chargingUp = true;
        chargeUp.Start();
        if (direc == Direction.Left)
        {
            bowSprite.FlipH = true;
            bowSprite.Position = new(-40,0);
            direcFacing = Direction.Left;
        }
        else
        {
            bowSprite.Position = new(40, 0);
            direcFacing = Direction.Right;
        }
        bowSprite.Play("BowCharge");
        currentAnim = 1;
    }

    private void Fire(Direction direc)
    {
        Spawn(direc);
        chargingUp = false;
        bowSprite.Play("BowFire");
        currentAnim = 2;
    }
}
