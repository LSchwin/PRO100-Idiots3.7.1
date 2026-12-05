using Godot;
using Godot.Collections;
using System;
using System.Linq;

public partial class Entity : CharacterBody2D
{
    private Random rand = new();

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
    public int MaxDrops
    {
        get;
        set
        {
            field = (value < 0) ? 0 : value;
        }
    } = 0;

    [Export]
    public int NumChips
    {
        get;
        set
        {
            field = (value < 0) ? 0 : value;
        }
    } = 0;

    [Export]
    Dictionary<PackedScene, float> drops = [];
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
        DropItems();
        QueueFree();
    }

    protected void DropItems()
    {
        // Chips
        if (NumChips != 0)
        {
            int chipsLeft = NumChips;

            // Add 50 chips
            while (chipsLeft >= 50)
            {
                Node2D drop = (Node2D)GD.Load<PackedScene>("uid://cuvgbnnq7kq8n").Instantiate();
                GetTree().CurrentScene.AddChild(drop);
                drop.GlobalPosition = GlobalPosition;
                ((Pickup)drop)?.Velocity = new(rand.Next(250) - 125, -250);
                chipsLeft -= 50;
            }
            // Add 25 chips
            while (chipsLeft >= 25)
            {
                Node2D drop = (Node2D)GD.Load<PackedScene>("uid://2ttyobaa1ubn").Instantiate();
                GetTree().CurrentScene.AddChild(drop);
                drop.GlobalPosition = GlobalPosition;
                ((Pickup)drop)?.Velocity = new(rand.Next(250) - 125, -250);
                chipsLeft -= 25;
            }
            // Add 5 chips
            while (chipsLeft >= 5)
            {
                Node2D drop = (Node2D)GD.Load<PackedScene>("uid://c4me1a5lsyooq").Instantiate();
                GetTree().CurrentScene.AddChild(drop);
                drop.GlobalPosition = GlobalPosition;
                ((Pickup)drop)?.Velocity = new(rand.Next(250) - 125, -250);
                chipsLeft -= 5;
            }
            // Add 1 chips
            while (chipsLeft >= 1)
            {
                Node2D drop = (Node2D) GD.Load<PackedScene>("uid://c1rkstxtmg15w").Instantiate();
                GetTree().CurrentScene.AddChild(drop);
                drop.GlobalPosition = GlobalPosition;
                ((Pickup)drop)?.Velocity = new(rand.Next(250) - 125, -250);
                chipsLeft -= 1;
            }
        }
        // Item drops
        if (MaxDrops <= 0 || drops.Count <= 0) return;
        int dropped = 0;
        for (int i = 0; i < drops.Count; i++)
        {
            if (rand.NextDouble() < drops.ElementAt(i).Value)
            {
                Node2D drop = (Node2D) drops.ElementAt(i).Key.Instantiate();
                GetTree().CurrentScene.AddChild(drop);
                drop.GlobalPosition = GlobalPosition;
                ((Pickup)drop)?.Velocity = new(rand.Next(250) - 125, -250);
                if (++dropped == MaxDrops) return;
            }
        }
    }

    /// <summary>
    /// Adds an item to the drop pool
    /// </summary>
    /// <param name="item">The item to add to the drop pool</param>
    /// <returns>if the item was added to the drop pool</returns>
    public bool AddItemToDrops(PackedScene item, float chance)
    {
        if (!drops.ContainsKey(item))
        {
            drops.Add(item, chance);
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
