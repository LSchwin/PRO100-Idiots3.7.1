using Godot;
using System;
using System.Linq;

public partial class CardPurchase0 : Pickup
{
	[Export]
	public int Cost { get; set; }
    [Signal]
    public delegate void PurchasedEventHandler();


    public override void _Ready()
    {
        var cards = GameCS.Instance.GetAllCards().Values.ToList<CardResource>();
        Card = cards[GD.RandRange(0, cards.Count-1)];
        base._Ready();
    }

    public override void Interacted()
    {
        if (GameCS.Instance.Money >= Cost)
        {
            GameCS.Instance.Money -= Cost;
            EmitSignal(SignalName.Purchased);
            base.Interacted();
        }
    }

    public override void InteractableHovered()
    {
        if (Card != null)
            GetNode<Interactable>("Interactable").Text = $"Purchase {Card.Name} - ${Cost}";
    }
}
