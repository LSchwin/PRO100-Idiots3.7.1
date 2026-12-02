using Godot;
using System;

public partial class KnifeSwing : Action
{
    Area2D Damage;

    public override void _Ready()
    {
        base._Ready();
        var anim = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        anim.Play();
    }


    public override void Attack(Direction direction)
    {
        base.Attack(direction);
        SetPosition(direction, 16);
    }
}
