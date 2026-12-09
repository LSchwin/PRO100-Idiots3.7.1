using Godot;
using System;
using Direction = Action.Direction;

public partial class NifeNeal : Enemy
{
    [Export]
    private int chaseSpeed = 200;
    private PackedScene knifeSwingScene;

    public override void _Ready()
    {
        base._Ready();
        knifeSwingScene = GD.Load<PackedScene>("uid://mksol6otni8d");
        Velocity = Vector2.Right * chaseSpeed;
    }

    protected override void ProcessMovement(double delta)
    {
        if (IsTakingKb)
        {
            State = EEnemyState.Knockback;
        }
        switch (State)
        {
            case EEnemyState.Idle:
            case EEnemyState.Wander:
                foreach (Node2D body in WallBumpArea.GetOverlappingBodies())
                {
                    if (body is TileMapLayer)
                    {
                        Velocity *= new Vector2(-1, 1);
                        break;
                    }
                }
                break;
            case EEnemyState.Chase:
                if (target is null) break;
                Velocity = (new Vector2(GlobalPosition.DirectionTo(target.GlobalPosition).X * chaseSpeed, Velocity.Y));
                break;
            case EEnemyState.Attack:
                break;
            case EEnemyState.Knockback:
                break;
            case EEnemyState.Death:
                break;
        }
        Velocity += new Vector2(0.0f, 2400.0f) * new Vector2((float)delta, (float)delta);
    }

    protected override void ProcessAtk()
    {
        if (target is null) return;
        if (!AttackWindup.IsStopped()) return;
        if (AttackTimer.TimeLeft == 0)
        {
            if (State == EEnemyState.Chase)
            {
                TransitionToState(EEnemyState.Attack);
                if (AttackWindup.WaitTime >= 0.05f)
                {
                    AttackWindup.Start();
                    Velocity = new Vector2(0.0f, Velocity.Y);
                    GD.Print("Windup started");
                    return;
                }
                else
                {
                    AttackAfterWindup();
                }
            }
        }
    }
    protected override void AttackAfterWindup()
    {
        if (target is null) return;
        Sprite.Play("attack");
        TransitionToState(EEnemyState.Attack);
        Vector2 targetDir = GlobalPosition.DirectionTo(target.GlobalPosition);
        Direction dir = (targetDir.Normalized().Dot(Vector2.Up) >= 0.5) ? Direction.Up : (targetDir.X < 0) ? Direction.Left : Direction.Right;
        KnifeSwing SwingInst = knifeSwingScene.Instantiate<KnifeSwing>();
        SwingInst.Team = ETeam.Enemy;
        AddChild(SwingInst);
        SwingInst.Attack(dir);
        AttackTimer.Start();
    }

    protected override void ProcessAnims()
    {
        base.ProcessAnims();
        if (Sprite.Animation == "attack") return;
        if (Velocity.X != 0)
        {
            if (Velocity.X < 0)
                Sprite.FlipH = true;
            else if (Velocity.X > 0)
                Sprite.FlipH = false;
            Sprite.Play("move");
        }
        else
        {
            Sprite.Play("default");
        }
    }

    public void OnSpriteAnimationFinished()
    {
        if (Sprite.Animation == "attack")
            Sprite.Play("move");
    }
}
