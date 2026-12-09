using Godot;
using System;
using System.Threading.Tasks;

public abstract partial class Character : Entity
{
    public Vector2 Knockback;
    [Export]
    protected float knockbackMultiplier = 1.0f;
    [Export]
    protected float knockbackLerpSpeed = 16.0f;

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        Velocity += Knockback;
        if (Knockback.Length() >= 2.0f)
            Knockback = LerpHelperCS.Lerp(Knockback, Vector2.Zero, knockbackLerpSpeed, (float)delta);
        else 
            Knockback = Vector2.Zero;
    }
    public virtual async Task ApplyKnockback(Vector2 direc, float force)
    {
        Knockback = direc * force * 0.4f * knockbackMultiplier;
    }
}
