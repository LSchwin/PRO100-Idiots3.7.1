using Godot;
using System;
using System.Threading.Tasks;

public partial class Pickup : WorldObject
{
    public enum Type { Misc, Chip, Card, Healing }
    [Export] public Type PickupType = Type.Misc;
    [Export] public int Chips { get; private set; } = 0;
    [Export] public CardResource Card { get; set; }
    [Export] public int HealthChange { get; set; } = 0;
    [Export] public bool HasGravity { get; private set; } = true;
    [Export]
    public int LootScore
    {
        get;
        set
        {
            if (value < 0) field = 0;
            else field = value;
        }
    }

    public override void _Ready()
    {
        Random rng = new Random();
        GetNode<Interactable>("Interactable").Hovered += InteractableHovered;
        GetNode<Interactable>("Interactable").Unhovered += InteractableUnhovered;
        GetNode<Interactable>("Interactable").Interacted += Interacted;

        //if (rng.Next(0, 2) == 0)
        //{
        //    GetNode<AudioStreamPlayer2D>("ChipSound").Play();
        //}
        //else
        //{
        //    GetNode<AudioStreamPlayer2D>("ChipSound2").Play();
        //}

        base._Ready();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Dead) return;

        base._PhysicsProcess(delta);

        if (!HasGravity) return;
        Velocity += new Vector2(0.0f, 2400.0f) * new Vector2((float)delta, (float)delta);
        if (IsOnFloor()) Velocity = Vector2.Zero;
    }


    public virtual void Interacted()
    {
        if (Dead) return;

        GameCS.Instance.Money += Chips;
        GameCS.Instance.Health += HealthChange;
        if (Card != null)
        {
            GameCS.AddToDeck(Card);
            if (GameCS.Instance.deck.Count < 3 && !GameCS.GetHand().Contains(Card) && Card.Action != null)
            {
                GameCS.MoveToHand(Card);
            }
            GameCS.Instance.Player.UpdatePassiveActions();
        }

        Die();
    }

    public virtual void InteractableHovered()
    {
        if (Card != null)
            GetNode<Interactable>("Interactable").Text = $"Pick up {Card.Name}";
    }

    public virtual void InteractableUnhovered()
    {

    }
}
