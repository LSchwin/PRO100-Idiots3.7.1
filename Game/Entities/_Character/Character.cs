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
    public async Task ApplyKnockback(Vector2 direc, float force, float duration)
    {
        if (canTakeKb)
        {
            if (!IsTakingKb)
            {
                Velocity = new Vector2(0, 0);
                Knockback = direc * force;
                IsTakingKb = true;
                await DelaysCS.Wait(duration);
                IsTakingKb = false;
            }
        }
    }
}
