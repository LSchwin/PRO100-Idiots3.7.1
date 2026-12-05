using Godot;
using System;
using Direction = Action.Direction;

public partial class Artillerist : Enemy
{
    private int speed = 200;

    private int graceRange = 25;
    private int targetDistance = 200;

    private Sprite2D LeftTarget;
    private Sprite2D RightTarget;

    private PackedScene rangedScene;

    public override void _Ready()
    {
        base._Ready();
        LeftTarget = GetNode<Sprite2D>("Model/LeftTarget");
        RightTarget = GetNode<Sprite2D>("Model/RightTarget");
        rangedScene = GD.Load<PackedScene>("uid://sara4ouoatq5");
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
                Velocity = new Vector2(0, Velocity.Y);
                break;
            case EEnemyState.Chase:
                if (target is null) break;
                Vector2 leftTarget = new Vector2(target.GlobalPosition.X - targetDistance, GlobalPosition.Y);
                LeftTarget.GlobalPosition = leftTarget;
                Vector2 rightTarget = new Vector2(target.GlobalPosition.X + targetDistance, GlobalPosition.Y);
                RightTarget.GlobalPosition = rightTarget;
                float leftDistance = GlobalPosition.DistanceTo(leftTarget);
                float rightDistance = GlobalPosition.DistanceTo(rightTarget);
                if (leftDistance <= graceRange || rightDistance <= graceRange)
                {
                    Velocity = new Vector2(0, Velocity.Y);
                    break;
                }
                if (leftDistance < rightDistance)
                {
                    if (GlobalPosition.DirectionTo(leftTarget).X < 0)
                    {
                        Velocity = new Vector2(-speed, Velocity.Y);
                    }
                    else
                    {
                        Velocity = new Vector2(speed, Velocity.Y);
                    }
                }
                else
                {
                    if (GlobalPosition.DirectionTo(rightTarget).X < 0)
                    {
                        Velocity = new Vector2(-speed, Velocity.Y);
                    }
                    else
                    {
                        Velocity = new Vector2(speed, Velocity.Y);
                    }
                }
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
        Vector2 targetDir = GlobalPosition.DirectionTo(target.GlobalPosition);
        Direction dir = (targetDir.Normalized().Dot(Vector2.Up) >= 0.5) ? Direction.Up : (targetDir.X < 0) ? Direction.Left : Direction.Right;
        ThrowingCard rangedInst = rangedScene.Instantiate<ThrowingCard>();
        rangedInst.Team = ETeam.Enemy;
        AddChild(rangedInst);
        rangedInst.Attack(dir);
        AttackTimer.Start();
    }
}
