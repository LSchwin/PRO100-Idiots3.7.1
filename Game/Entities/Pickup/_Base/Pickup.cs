using Godot;
using System;

public partial class Pickup : WorldObject
{
    [Export] public int Chips { get; private set; } = 0;
    [Export] public CardResource Card { get; private set; }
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

    // TODO: Implement item given by the pickup

    //private Item item;
    //
    //public Item GetItem()
    //{
    //  return item;
    //}
    //public void SetItem(Item item)
    //{
    //  this.item = item;
    //}

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);

        if (!HasGravity) return;
        Velocity += GetGravity() * new Vector2((float)delta, (float)delta);
        MoveAndSlide();
    }


    public void Interacted()
    {
        GameCS.Instance.Money += Chips;
        if (Card != null)
        {
            GameCS.AddToDeck(Card);
            if (GameCS.Instance.deck.Count < 3)
                GameCS.MoveToHand(Card);
        }

        QueueFree();
    }
}
