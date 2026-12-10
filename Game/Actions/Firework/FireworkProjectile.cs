using Godot;
using System;

public partial class FireworkProjectile : Projectile
{
    private Explosion explosion;
    [Export]
    public int damage;
    private AnimatedSprite2D sprite;
    private Sprite2D explosionSprite;
    // Make an actual explosion effect

    public override void _Ready()
    {
        base._Ready();
        explosion = GetNode<Explosion>("Explosion");
        sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
        explosionSprite = GetNode<Sprite2D>("ExplosionSprite");
        explosion.SetDamage(damage);
    }
    public override void Collide()
    {
        if (CanMove) GetNode<AudioStreamPlayer2D>("ExplosionSound").Play();
        CanMove = false;
        sprite.Visible = false;
        explosionSprite.Visible = true;
        explosion.Explode();
    }
    public override void Damage()
    {
        CanMove = false;
        sprite.Visible = false;
        explosionSprite.Visible = true;
        explosion.Explode();
    }
}
