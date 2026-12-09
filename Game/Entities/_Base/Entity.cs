using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public partial class Entity : CharacterBody2D
{
    private static Random rand = new();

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
    Godot.Collections.Dictionary<PackedScene, float> drops = [];

    [Export]
    public float DeathFadeOutTime = 0.6f;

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
        AddCollisionExceptions();
    }

    protected virtual async Task AddCollisionExceptions()
    {
        await DelaysCS.Frame();
        await DelaysCS.Frame();
        foreach (string group in GetGroups())
        {
            if (!group.Contains("DoNotCollide")) continue;
            foreach (Node node in GetTree().GetNodesInGroup(group))
            {
                if (node != this)
                    AddCollisionExceptionWith(node);
            }
        }
    }

    public override void _Process(double delta)
    {
        if (Dead) return;

        MoveAndSlide();
        ProcessMaterial((float)delta);
    }

    /// <returns>True if the entity dies due to taking damage, false otherwise</returns>
    public virtual bool TakeDamage(int damage)
    {
        if (Dead)
        {
            return false;
        }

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

    public bool Dead { get; private set; } = false;
    public virtual void Die()
    {
        if (Dead) return;

        Dead = true;
        DropItems();
        Tween tween = CreateTween();
        tween.TweenProperty(model, "modulate:a", 0.0f, DeathFadeOutTime).SetTrans(Tween.TransitionType.Expo);
        tween.Parallel().TweenProperty(model, "instance_shader_parameters/dissolve", 1.0f, DeathFadeOutTime);
        tween.Parallel().TweenProperty(model, "instance_shader_parameters/flash", 0.0f, DeathFadeOutTime * 0.5f);
        foreach (Node child in GetChildren())
            child.ProcessMode = ProcessModeEnum.Disabled;
        tween.TweenCallback(Callable.From(QueueFree));
    }

    protected void DropItems()
    {
        GetNode<AudioStreamPlayer2D>("LootSound").Play();
        // Chips
        if (NumChips != 0) PopChips(CreateChips(NumChips), GlobalPosition);
        // Item drops
        if (MaxDrops <= 0 || drops.Count <= 0) return;
        int dropped = 0;
        for (int i = 0; i < drops.Count; i++)
        {
            if (rand.NextDouble() < drops.ElementAt(i).Value)
            {
                Node2D drop = (Node2D)drops.ElementAt(i).Key.Instantiate();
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

    public static List<Node2D> CreateChips(int value)
    {
        List<Node2D> chips = [];
        while (value >= 50)
        {
            Node2D chip = (Node2D)GD.Load<PackedScene>("uid://cuvgbnnq7kq8n").Instantiate();
            chips.Add(chip);
            value -= 50;
        }
        // Add 25 chips
        while (value >= 25)
        {
            Node2D chip = (Node2D)GD.Load<PackedScene>("uid://2ttyobaa1ubn").Instantiate();
            chips.Add(chip);
            value -= 25;
        }
        // Add 5 chips
        while (value >= 5)
        {
            Node2D chip = (Node2D)GD.Load<PackedScene>("uid://c4me1a5lsyooq").Instantiate();
            chips.Add(chip);
            value -= 5;
        }
        // Add 1 chips
        while (value >= 1)
        {
            Node2D chip = (Node2D)GD.Load<PackedScene>("uid://c1rkstxtmg15w").Instantiate();
            chips.Add(chip);
            value -= 1;
        }
        return chips;
    }

    /// <summary>
    /// Pops and spawns chips from a given list at a given position.
    /// Pass a global position, otherwise things might get quirky. (I think.)
    /// </summary>
    /// <param name="chips">The list of chips (Node2Ds) to pop</param>
    /// <param name="spawnPosition">The (global) position to pop the chips from</param>
    public static void PopChips(List<Node2D> chips, Vector2 spawnPosition = default)
    {
        Node scene = (Engine.GetMainLoop() is SceneTree) ? ((SceneTree)Engine.GetMainLoop()).CurrentScene : null;
        if (scene is null)
        {
            GD.PrintErr("The scene is not real.\nWhat");
            return;
        }

        foreach (Node2D chip in chips)
        {
            ((Pickup)chip)?.Velocity = new(rand.Next(250) - 125, -250);
            chip.GlobalPosition = spawnPosition;
            scene.AddChild(chip);
        }
    }

    /// <summary>
    /// Pops and spawns chips from a given list at a given node.
    /// </summary>
    /// <param name="chips">The list of chips (Node2Ds) to pop</param>
    /// <param name="parent">The parent to put the chips as children of</param>
    public static void PopChips(List<Node2D> chips, Node2D parent)
    {
        foreach (Node2D chip in chips)
        {
            ((Pickup)chip)?.Velocity = new(rand.Next(250) - 125, -250);
            chip.GlobalPosition = parent.GlobalPosition;
            parent.AddChild(chip);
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
