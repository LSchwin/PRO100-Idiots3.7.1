using Godot;
using System;
using System.Threading.Tasks;

// Player exclusive

//TODO: Fix this throwing errors and not actually dealing damage
public partial class BullRushAction : Action
{
    private Player playerOwner;
    private Explosion explosion;
    private Area2D collideDetect;
    private Sprite2D explosionSprite;
    private bool canCollide = true;
    [Export]
    public int ExplosionDamage;
    private bool charging = false;

    public override void _Ready()
    {
        base._Ready();
        explosion = GetNode<Explosion>("Explosion");
        explosion.team = ETeam.Player;
        collideDetect = GetNode<Area2D>("CollideDetect");
        explosionSprite = GetNode<Sprite2D>("BullRushExplosion");
        explosion.SetDamage(ExplosionDamage);
        // Animation
        AnimatedSprite2D sprite = GetNode<AnimatedSprite2D>("Sprite");
        sprite.Modulate = new Color(1, 1, 1, 0);
        Tween tween = CreateTween();
        tween.TweenProperty(sprite, "modulate:a", 0.7f, 0.5f);
        tween.TweenProperty(sprite, "modulate:a", 0.0f, 0.5f);
        Tween tweenRot = CreateTween();
        tweenRot.TweenProperty(sprite, "rotation_degrees", 360, 1.0f);
    }
    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);
        if (entityOwner is Player)
        {
            playerOwner = (Player)entityOwner;
            if (playerOwner.IsOnFloor())
            {
                if (chargingUp)
                {
                    playerOwner.CanMove = false;
                    // Do a cool charge up effect here
                }
            }
            if (charging && !chargingUp)
            {
                collideDetect.Monitoring = true;
                playerOwner.CanMove = true;
                playerOwner.IsDashing = true;
                if (playerOwner.FacingRight)
                {
                    collideDetect.Position = new Vector2(13, 2);
                }
                else
                {
                    collideDetect.Position = new Vector2(-13, 2);
                }
                foreach (Node2D body in collideDetect.GetOverlappingBodies())
                {
                    if (!(body is Player))
                    {
                        Collide();
                    }
                }
            }
        }
    }

    private async Task Collide()
    {
        if (canCollide)
        {
            //GD.Print("collide");
            canCollide = false;
            charging = false;
            explosion.Explode();
            explosionSprite.Visible = true;
            playerOwner.CanMove = false;
            playerOwner.IsDashing = false;
            await DelaysCS.Wait(0.5f);
            playerOwner.CanMove = true;
            Despawn();
        }
    }

    protected override void ChargeUpFinish()
    {
        chargingUp = false;
        charging = true;
        lifespan.Start();
        lifespan.Timeout += Despawn;
    }

    public override void Despawn()
    {
        lifespan.Timeout -= Despawn;
        lifespan.Stop();
        playerOwner.IsDashing = false;
        base.Despawn();
    }
}