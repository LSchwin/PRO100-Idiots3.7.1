using Godot;
using System;
using System.Threading.Tasks;

public partial class DiamondPickup : Pickup
{
    public override void Interacted()
    {
        if (GameCS.GetHand().Count <= 0 && GameCS.GetDeck().Count <= 0)
        {
            DisplayLabel();
            return;
        }

        CanvasLayer deckLayer = GD.Load<PackedScene>("uid://bpr258jbccsna").Instantiate<CanvasLayer>();
        GetTree().CurrentScene.AddChild(deckLayer);
        deckLayer.Call("open", true);
        GameCS.Instance.TreasureCollected = true;
        
        Die();
    }

    private async Task DisplayLabel()
    {
        GetNode<RichTextLabel>("NeedLabel").Show();
        await DelaysCS.Wait(1.5f);
        GetNode<RichTextLabel>("NeedLabel").Hide();
    }
}
