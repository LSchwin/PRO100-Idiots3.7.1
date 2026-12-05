using Godot;
using System;
using Direction = Action.Direction;


public partial class SentrySam : Enemy
{
    [Export]
    private int speed = 25;

    private PackedScene rangedScene;

    [Export]
    private int avoidDistance = 175;

    public override void _Ready()
    {
        base._Ready();
        rangedScene = GD.Load<PackedScene>("uid://b7lesglukwnks");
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
                if (GlobalPosition.DistanceTo(target.GlobalPosition) <= avoidDistance)
                {
                    Velocity = (GlobalPosition.DirectionTo(target.GlobalPosition).X >= 0) ? new Vector2(Vector2.Left.X * speed, Velocity.Y) : new Vector2(Vector2.Right.X * speed, Velocity.Y);
                }
                else
                {
                    Velocity = Vector2.Zero;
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
        TransitionToState(EEnemyState.Attack);
        Vector2 targetDir = GlobalPosition.DirectionTo(target.GlobalPosition);
        Direction dir = (targetDir.Normalized().Dot(Vector2.Up) >= 0.5) ? Direction.Up : (targetDir.X < 0) ? Direction.Left : Direction.Right;
        FireworkAction SwingInst = rangedScene.Instantiate<FireworkAction>();
        SwingInst.Team = ETeam.Enemy;
        SwingInst.Scale = new Vector2(1.5f, 1.5f);
        AddChild(SwingInst);
        SwingInst.Attack(dir);
        AttackTimer.Start();
    }
}
