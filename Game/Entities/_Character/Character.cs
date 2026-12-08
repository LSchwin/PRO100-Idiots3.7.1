using Godot;
using System;
using System.Threading.Tasks;

public abstract partial class Character : Entity
{
    public Vector2 Knockback;
    public bool IsTakingKb = false;
    protected bool canTakeKb = true;

    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (IsTakingKb)
        {
            Velocity = Knockback;
        }
    }
    public virtual async Task ApplyKnockback(Vector2 direc, float force, float duration)
    {
        if (canTakeKb)
        {
            if (!IsTakingKb)
            {
                Knockback = direc * force;
                Velocity = new Vector2(Knockback.X, Velocity.Y);
                IsTakingKb = true;
                await DelaysCS.Wait(duration);
                IsTakingKb = false;
            }
        }
    }
}
