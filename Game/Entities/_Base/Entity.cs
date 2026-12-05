using Godot;
using System;

public partial class Entity : CharacterBody2D
{
    [Export]
    public ETeam Team { get; set; } = ETeam.None;

    [Export]
    public int Health
    {
        get;
        set
        {
            if (value < 0)
            {
                field = 0;
            }
            else
            {
                field = value;
            }
        }
    }

    [Export]
    public float ITime
    {
        get;
        set { field = (value < 0.0f) ? 0.0f : value; }
    }
    public bool canDamage = true;


    [Export]
    public int NumDrops
    {
        get;
        set
        {
            field = (value < 0) ? 0 : value;
        }
    } = 0;

    [Export]
    Godot.Collections.Array<PackedScene> drops = [];
    public Timer iTimer;

    public override void _Ready()
    {
        if (ITime > 0.0f)
        {
            iTimer = GetNode<Timer>("ITimer");
            iTimer.WaitTime = ITime;
            iTimer.Timeout += () => MakeNotInvincible();
        }
        model = GetNode<CanvasGroup>("Model");
    }

    public override void _Process(double delta)
    {
        MoveAndSlide();
        ProcessMaterial((float)delta);
    }

    /// <returns>True if the entity dies due to taking damage, false otherwise</returns>
    public virtual bool TakeDamage(int damage)
    {
        flash = 1.0f;
        if (canDamage)
        {
            if (ITime > 0.05)
            {
                iTimer.Start();
                canDamage = false;
                GD.Print("now invincible");
            }
            Health -= damage;
            GD.Print($"I need healing!!!!!!!! ({Health})");
        }
        return Health == 0;
    }

    public virtual void MakeNotInvincible()
    {
        canDamage = true;
        GD.Print("i-frames ran out");
    }

    public virtual void Die()
    {
        DropItems(NumDrops);
        QueueFree();
    }

    protected void DropItems(int count)
    {
        if (count <= 0 || drops.Count <= 0) return;
        Random rand = new();
        for (int i = 0; i < count; i++)
        {
            Node2D drop = (Node2D)drops[rand.Next(0, drops.Count)].Instantiate();
            GetTree().CurrentScene.AddChild(drop);
            drop.GlobalPosition = GlobalPosition;
            ((Pickup)drop)?.Velocity = new(rand.Next(250) - 125, -250);
        }
    }

    /// <summary>
    /// Adds an item to the drop pool
    /// </summary>
    /// <param name="item">The item to add to the drop pool</param>
    /// <returns>if the item was added to the drop pool</returns>
    public bool AddItemToDrops(PackedScene item)
    {
        if (!drops.Contains(item))
        {
            drops.Add(item);
            return true;
        }
        else
        {
            return false;
        }
    }


    protected CanvasGroup model;
    protected float flash = 0.0f;
    protected void ProcessMaterial(float delta)
    {
        model.SetInstanceShaderParameter("flash", flash);
        flash = LerpHelperCS.Lerp(flash, 0.0f, 8.0f, delta);
    }
}
