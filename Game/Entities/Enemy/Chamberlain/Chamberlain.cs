using Godot;
using System;
using Direction = Action.Direction;

public partial class Chamberlain : Enemy
{
    [Export]
    private int idleSpeed = 60;

    [Export]
    private int chaseSpeed = 100;
    private PackedScene meleeScene;


    public override void _Ready()
    {
        base._Ready();
        meleeScene = GD.Load<PackedScene>("uid://mksol6otni8d");
        Velocity = Vector2.Right * idleSpeed;
    }

    protected override void ProcessMovement(double delta)
    {
        if (Knockback.Length() >= 20.0f)
            State = EEnemyState.Knockback;
        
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
            case EEnemyState.Death:
                break;
            case EEnemyState.Knockback:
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
        Vector2 targetDir = GlobalPosition.DirectionTo(target.GlobalPosition);
        Direction dir = (targetDir.Normalized().Dot(Vector2.Up) >= 0.5) ? Direction.Up : (targetDir.X < 0) ? Direction.Left : Direction.Right;
        KnifeSwing meleeInst = meleeScene.Instantiate<KnifeSwing>();
        meleeInst.Team = ETeam.Enemy;
        meleeInst.entityOwner = this;
        meleeInst.Scale = new Vector2(1.2f, 1.2f);
        AddChild(meleeInst);
        meleeInst.Attack(dir);
        AttackTimer.Start();
        TransitionToState(EEnemyState.Chase);
    }
}
