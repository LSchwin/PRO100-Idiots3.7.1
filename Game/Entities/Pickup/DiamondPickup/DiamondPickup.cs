using Godot;
using System;

public partial class DiamondPickup : Pickup
{
    public override void Interacted()
    {
        CanvasLayer deckLayer = GD.Load<PackedScene>("uid://bpr258jbccsna").Instantiate<CanvasLayer>();
        GetTree().CurrentScene.AddChild(deckLayer);
        deckLayer.Call("open", true);
        GameCS.Instance.TreasureCollected = true;
        
        Die();
    }
}
