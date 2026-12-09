using Godot;
using Node2DArray = Godot.Collections.Array<Godot.Node2D>;
using System;

public partial class DamageArea : Area2D
{
    [Export]
    public float KnockbackForce = 500.0f;
    [Export]
    public float KnockbackDurration = 0.2f;
    [Export]
    public ETeam Team { get; set; } = ETeam.None;
    [Export]
    public Character CharacterOwner;


    [Export]
    public int Damage { 
        get; 
        set
        {
            if (value < 0) field = 0;
            else field = value;
        }
    }

    [Export]
    public int NumPierces { 
        get; 
        set
        {
            if (value < -1) field = -1;
            else field = value;
        }
    }

    public override void _Ready()
    {
        Area2D area = GetNode<Area2D>(".");
    }

    public override void _PhysicsProcess(double delta)
    {
        Node2DArray bodies = GetOverlappingBodies();

        foreach(Node2D body in bodies)
        {
            if (body is TileMapLayer)
            {
                // Collide with enviroment
                EmitSignal(SignalName.Collide);
            }
            Entity entity = body as Entity;
            if (entity is null) continue;
            if (Team == ETeam.None || Team != entity.Team)
            {
                DealDamage(entity);
            }
        }

    }

    private void DealDamage(Entity entity)
    {
        // Damage colliding entity if not on same team
        if(entity is Character)
        {
            EmitSignal(SignalName.Hit);
            DealKnockback((Character)entity);
        }
        NumPierces = (NumPierces <= 0) ? NumPierces : NumPierces - 1;
        if (entity.TakeDamage(Damage))
        {
            entity.Die();
        }
        if (NumPierces == 0)
        {
            QueueFree();
        }
    }

    private void DealKnockback(Character character)
    {
        if (CharacterOwner != null)
        {
            Vector2 knockbackDir = (character.GlobalPosition - CharacterOwner.GlobalPosition).Normalized();
            character.ApplyKnockback(knockbackDir, KnockbackForce, KnockbackDurration);
            //GD.Print(knockbackDir);
        }
    }

    [Signal]
    public delegate void MaxPiercesReachedEventHandler();
    [Signal]
    public delegate void HitEventHandler();
    [Signal]
    public delegate void CollideEventHandler();
}
