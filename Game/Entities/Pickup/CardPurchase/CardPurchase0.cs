using Godot;
using System;

public partial class CardPurchase0 : Pickup
{
	[Export]
	public int Cost { get; set; }


    public override void Interacted()
    {
        if (GameCS.Instance.Money >= Cost)
        {
            GameCS.Instance.Money -= Cost;
            base.Interacted();
        }
    }

    public override void InteractableHovered()
    {
        if (Card != null)
            GetNode<Interactable>("Interactable").Text = $"Purchase {Card.Name} - ${Cost}";
    }
}
