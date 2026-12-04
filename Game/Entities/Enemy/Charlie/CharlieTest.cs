using Godot;
public partial class CharlieTest : Enemy
{
    protected override void ProcessMovement(double delta)
    {
        Velocity += new Vector2(0.0f, 2400.0f) * new Vector2((float)delta, (float)delta);
    }
}
