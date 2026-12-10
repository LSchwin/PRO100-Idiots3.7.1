using Godot;
using System;
using System.Threading.Tasks;

public partial class Enemy : Character
{
    protected Area2D SightArea;
    protected CollisionShape2D SightAreaShape;
    protected RayCast2D SightCast;

    protected Area2D WallBounceArea;

    private RichTextLabel stateText;
    private RichTextLabel hpText;
    private RichTextLabel velocityText;

    protected Timer IdleTimer;

    protected Timer AttackTimer;
    protected Timer AttackWindup;

    protected AnimatedSprite2D Sprite;

    [Export]
    protected Godot.Collections.Array<PackedScene> Actions = [];

    [Export]
    protected Node2D target = null;
    [Export]
    public int EnemyScore { get; set; }

    public EEnemyState State { get; set; } = EEnemyState.Idle;

    [Export]
    public bool IsSwarmable { get; set; } = false;

    [Export]
    public int BaseSpawnWeight { get; set; } = 0;

    [Export]
    public int SpawnWeight { get; set; } = 0;

    [Export]
    public bool StopWhenAttacking { get; set; }

    public override void _Ready()
    {
        stateText = GetNode<RichTextLabel>("StateText");
        hpText = GetNode<RichTextLabel>("HPText");
        velocityText = GetNode<RichTextLabel>("VelocityText");
        SightArea = GetNode<Area2D>("SightArea");
        SightAreaShape = SightArea.GetNode<CollisionShape2D>("CollisionShape2D");
        SightCast = GetNode<RayCast2D>("SightCast");
        Sprite = GetNode<AnimatedSprite2D>("Model/AnimatedSprite2D");
        if (SightAreaShape is not null)
        {
            SightCast.TargetPosition = new Vector2(((CircleShape2D)SightAreaShape.Shape).Radius, 0);
        }
        WallBounceArea = GetNode<Area2D>("WBA");
        IdleTimer = GetNode<Timer>("IdleTimer");
        AttackTimer = GetNode<Timer>("AttackTimer");
        AttackWindup = GetNode<Timer>("AttackWindup");
        SightArea.BodyEntered += (body) => SightAreaBodyEntered(body);
        SightArea.BodyExited += (body) => SightAreaBodyExited(body);
        IdleTimer.Timeout += IdleTimerTimedOut;
        AttackWindup.Timeout += AttackAfterWindup;

        base._Ready();
    }

    public override void _Process(double delta)
    {
        if (Dead) return;

        base._Process(delta);
    }
    public override void _PhysicsProcess(double delta)
    {
        if (Dead) return;

        base._PhysicsProcess(delta);
        stateText.Text = "State: " + State;
        hpText.Text = "HP: " + Health;
        velocityText.Text = $"Velocity: ({Velocity.X}, {Velocity.Y})";
        ProcessMovement(delta);
        ProcessAtk();
        ProcessAnims();
        ProcessSight();
    }

    private void ProcessSight()
    {
        foreach (Node2D body in SightArea.GetOverlappingBodies())
        {
            if (body is Player)
            {
                SightCast.LookAt(body.GlobalPosition);
                if (SightCast.IsColliding() && SightCast.GetCollider() is Player)
                {
                    target = body;
                    if (!(StopWhenAttacking && State == EEnemyState.Attack)) TransitionToState(EEnemyState.Chase);
                    return;
                }
                else
                {
                    if (State == EEnemyState.Chase)
                    {
                        if (!(StopWhenAttacking && State == EEnemyState.Attack)) TransitionToState(EEnemyState.Wander);
                        IdleTimer.Start();
                    }
                }
            }
        }
        target = null;
    }

    protected virtual void ProcessMovement(double delta)
    {
        if (Knockback.Length() >= 20.0f)
            State = EEnemyState.Knockback;
        
        switch (State)
        {
            case EEnemyState.Idle:
                break;
            case EEnemyState.Wander:
                break;
            case EEnemyState.Chase:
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

    protected virtual void ProcessAtk()
    {

    }

    protected virtual void ProcessAnims()
    {

    }


    protected virtual void SightAreaBodyEntered(Node2D body)
    {
        if (body is Player) IdleTimer.Stop();
    }

    protected virtual void SightAreaBodyExited(Node2D body)
    {
        if (body is Player && State != EEnemyState.Idle)
        {
            if (!body.IsInsideTree()) return;

            TransitionToState(EEnemyState.Wander);
            IdleTimer.Start();
        }
    }

    protected virtual void IdleTimerTimedOut()
    {
        TransitionToState(EEnemyState.Idle);
    }

    protected void TransitionToState(EEnemyState state)
    {
        if (state == State) return;
        //GD.Print($"{Name} successfully transitioned to state {state}!");
        State = state;
    }

    protected virtual void AttackAfterWindup()
    {

    }

    protected void ProcessWallBounce(Node2D body)
    {
        if (body == this || body is Entity) return;
        //GD.Print(body.Name);
        //GD.Print($"Before : {Velocity}");
        Velocity *= new Vector2(-1, 1);
        //GD.Print($"After : {Velocity}");
    }

    public override bool TakeDamage(int damage)
    {
        GetNode<AudioStreamPlayer2D>("HurtSound").Play();
        return base.TakeDamage(damage);
    }

    public override void Die()
    {
        base.Die();
    }

}
