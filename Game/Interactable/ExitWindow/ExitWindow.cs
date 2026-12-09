using Godot;
using System;

public partial class ExitWindow : Interactable
{
    [Export]
	public bool Broken = false;

    public override void _Ready()
    {
        base._Ready();
        if (Broken) { GetNode<AnimatedSprite2D>("Window").Play("broken"); }
    }

    public void OnAreaEntered(Area2D area)
    {
        if (Broken) return;
        if (area is DamageArea) 
        {
            Vector2 direction = GlobalPosition.DirectionTo(area.GlobalPosition) * -1;
            Broken = true;
            GetNode<AnimatedSprite2D>("Window").Play("broken");

            Node2D pieces = GetNode<Node2D>("Pieces");
            pieces.Show();
            foreach (Sprite2D piece in pieces.GetChildren())
            {
                Tween tween = CreateTween();
                float time = (float)GD.RandRange(0.3, 0.6);
                tween.TweenProperty(piece, "global_position", piece.GlobalPosition + direction * GD.RandRange(50, 150), time);
                tween.Parallel().TweenProperty(piece, "modulate:a", 0.0f, time);
            }
        }
    }

    public override void Hover()
    {
        if (!Broken || !GameCS.Instance.TreasureCollected) return;

        base.Hover();
    }

    public override void Unhover()
    {
        if (!Broken || !GameCS.Instance.TreasureCollected) return;

        base.Unhover();
    }

    public override void Interact()
    {
        if (!Broken || !GameCS.Instance.TreasureCollected) return;
        GameCS.Instance.TreasureCollected = false;
        ScenesCS.Swap("Start Menu");
        base.Interact();
    }
}
