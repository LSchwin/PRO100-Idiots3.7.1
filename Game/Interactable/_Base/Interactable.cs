using Godot;
using System;

public partial class Interactable : Area2D
{
	private RichTextLabel label;

	[Export] public string Text 
	{ 
		get; 
		set
		{
			field = value;
            GetNode<RichTextLabel>("Label").Text = value;
        } 
	} = "Interact";
	[Export] public bool AutoPickup { get; private set; } = false;


	public override void _Ready()
	{
		label = GetNode<RichTextLabel>("Label");
		label.Text = Text;
		label.Show();
		label.Modulate = new Color(1, 1, 1, 0);
	}

	public override void _Process(double delta)
	{
		if (!AutoPickup)
		{
			float d = (float)delta;
			Color color = label.Modulate;
			if (IsHovered)
                color.A = LerpHelperCS.Lerp(color.A, 1.0f, 8.0f, d);
			else
                color.A = LerpHelperCS.Lerp(color.A, 0.0f, 8.0f, d);
			label.Modulate = color;
		}
		else
		{
			label.Hide();
			foreach (Node2D body in GetOverlappingBodies())
			{ if (body is Player) Interact(); }
		}
	}


    public bool IsHovered { get; private set; }
    [Signal] public delegate void HoveredEventHandler();
    [Signal] public delegate void HoveredSelfEventHandler();
    [Signal] public delegate void UnhoveredEventHandler();
    [Signal] public delegate void UnhoveredSelfEventHandler();

	public virtual void Hover()
	{
		EmitSignal(SignalName.Hovered);
		//EmitSignal(SignalName.HoveredSelf, this);
		IsHovered = true;
	}

	public virtual void Unhover()
	{
        EmitSignal(SignalName.Unhovered);
        //EmitSignal(SignalName.UnhoveredSelf, this);
        IsHovered = false;
	}

    [Signal] public delegate void InteractedEventHandler();
	[Signal] public delegate void InteractedSelfEventHandler(Interactable self);
    public virtual void Interact()
	{
		EmitSignal(SignalName.Interacted);
		//EmitSignal(SignalName.InteractedSelf, this);
	}
}
