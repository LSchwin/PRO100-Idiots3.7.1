using Godot;
using Direction = Action.Direction;
public partial class CharlieTest : Enemy
{
    [Export]
    private int chaseSpeed = 75;
    [Export]
    private int wanderSpeed = 25;

    private PackedScene knifeSwingScene;

    public override void _Ready()
    {
        base._Ready();
        knifeSwingScene = GD.Load<PackedScene>("uid://mksol6otni8d");
    }

    protected override void ProcessMovement()
    {
        switch (State)
        {
            case EEnemyState.Idle:
                Velocity = Vector2.Zero;
                break;
            case EEnemyState.Wander:
                Velocity = Velocity.Normalized() * wanderSpeed;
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
                Velocity = (new Vector2(GlobalPosition.DirectionTo(target.GlobalPosition).X, 0.0f)) * chaseSpeed;
                break;
            case EEnemyState.Attack:
                Velocity = Vector2.Zero;
                break;
            case EEnemyState.Death:
                break;
        }
        MoveAndSlide();
    }

    protected override void ProcessAtk()
    {
        if (target is null) return;
        if (AttackTimer.TimeLeft == 0)
        {
            if (GlobalPosition.DistanceTo(target.GlobalPosition) < 100)
            {
                TransitionToState(EEnemyState.Attack);
                Vector2 targetDir = GlobalPosition.DirectionTo(target.GlobalPosition);
                Direction dir = (targetDir.Normalized().Dot(Vector2.Up) >= 0.5) ? Direction.Up : (targetDir.X < 0) ? Direction.Left : Direction.Right;
                KnifeSwing SwingInst = knifeSwingScene.Instantiate<KnifeSwing>();
                SwingInst.Team = ETeam.Enemy;
                SwingInst.Scale = new Vector2(1.5f, 1.5f);
                AddChild(SwingInst);
                SwingInst.Attack(dir);
                AttackTimer.Start();
            }
        }
    }

    protected override void SightAreaBodyEntered(Node2D body)
    {
        base.SightAreaBodyEntered(body);
    }

    protected override void SightAreaBodyExited(Node2D body)
    {
        if (body is Player && State != EEnemyState.Idle)
        {
            TransitionToState(EEnemyState.Wander);
            IdleTimer.Start();
        }
    }
}
