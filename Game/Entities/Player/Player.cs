using Godot;
using System.Threading.Tasks;
using Direction = Action.Direction;

[GlobalClass]
public partial class Player : Character
{
	[Export]
	public float Speed = 12000.0f;
	[Export]
	public float JumpHeight = 48000.0f;
	[Export]
	public float Gravity = 2400.0f;
	[Export]
	public float DashMultiplier = 4.5f;
	[Export]
	public int AmntOfWallJumps = 3;
	[Export]
	public float DashTime = 0.2f;
	[Export]
	public float DashCooldown = 0.3f;
	[Export]
	public int AmntOfDashGhosts = 4;
	private int currWallJumps;

	private AnimatedSprite2D sprite;
	private Area2D hurtbox;
	private Area2D wallDetect;
	private RichTextLabel stateText;
	private RichTextLabel hpText;
	private Timer jumpBufferTimer;
	private Timer coyoteTimeTimer;
	private Timer jumpCooldownTimer;
	private Timer wallJumpTimer;
	private Timer wallJumpStopTimer;
	private RayCast2D interactor;
	private CanvasLayer deckLayer = null;

    private PackedScene knifeSwingScene;
	private PackedScene throwingCardScene;

	public bool FacingRight = true;

	private bool canDash = true;
	public bool CanMove = true;
	private bool canJump = true;
	private bool willJump = false;
	private bool canAttack = true;
	private bool canThrow = true;
	public bool IsDashing = false;
	private bool isSprinting = false;
	private bool isJumping = false;
	private bool isWallJumping = false;
	private bool isMoving = false;
	private bool isAtking = false;
	private bool jumpOffCooldown = true;
	private float direction;
	private float sprintDir;
	private int currentCard = 1;
	private bool inUI = false;

	States CurrState = States.Idle;

	enum States
	{
		Idle,
		Walk,
		Sprint,
		Dash,
		Jump,
		Fall,
		WallCling,
		WallJump,
		Knockback,
	}

	public override void _Ready()
	{
		sprite = GetNode<AnimatedSprite2D>("Model/AnimatedSprite");
		hurtbox = GetNode<Area2D>("Hurtbox");
		stateText = GetNode<RichTextLabel>("StateText");
		hpText = GetNode<RichTextLabel>("HPText");
		jumpBufferTimer = GetNode<Timer>("JumpTimers/JumpBuffer");
		coyoteTimeTimer = GetNode<Timer>("JumpTimers/CoyoteTime");
		jumpCooldownTimer = GetNode<Timer>("JumpTimers/JumpCooldown");
		wallJumpTimer = GetNode<Timer>("JumpTimers/WallJumpCooldown");
		wallJumpStopTimer = GetNode<Timer>("JumpTimers/WallJumpStop");
		wallDetect = GetNode<Area2D>("WallDetect");
		interactor = GetNode<RayCast2D>("Interactor");

		coyoteTimeTimer.Timeout += () => canJump = false;
        jumpBufferTimer.Timeout += () => willJump = false;
		jumpCooldownTimer.Timeout += () => jumpOffCooldown = true;
		wallJumpTimer.Timeout += () => wallDetect.Monitoring = true;
		wallJumpStopTimer.Timeout += () => isWallJumping = false;
		currWallJumps = AmntOfWallJumps;
		GetNode<CanvasLayer>("PlayerLayer").Show();

		InstanceBaseAttacks();
		UpdatePassiveActions();
		WorldCameraCS.SetTarget(this);
		GameCS.Instance.Player = this;
		base._Ready();
    }

    public override void _Process(double delta)
    {
        if (Dead) 
		{ 
			ScenesCS.Swap("Main Menu");
			GameCS.ResetStats();
        };

        base._Process(delta);

		if (IsInstanceValid(deckLayer) || SelectorCS.IsActive())
			inUI = true;
		else
			inUI = false;
    }

	public override void _PhysicsProcess(double delta)
	{
        if (Dead) return;

        base._PhysicsProcess(delta);
        ProcessMovement(delta);
		ProcessAtk(delta);
		ProcessAnims(delta);
		ProcessInteracting();

		if (Input.IsActionJustPressed("toggle_card_menu"))
		{
			ToggleDeck();
		}

    }

	private void InstanceBaseAttacks()
	{
        knifeSwingScene = GD.Load<PackedScene>("uid://mksol6otni8d");
		throwingCardScene = GD.Load<PackedScene>("uid://sara4ouoatq5");
	}


	private void ProcessMovement(double delta)
	{
		float d = (float)delta;

        Vector2 NewVelocity = Velocity;
        if (!CanMove)
		{
			NewVelocity.X = 0;
			Velocity = NewVelocity;
			CurrState = States.Idle;
			isMoving = false;
            return;
        }

		if (!inUI)
			direction = Mathf.Ceil(Input.GetAxis("left", "right"));
		else
			direction = 0.0f;
		if(direction != 0)
			sprintDir = direction;

        if (isSprinting && !IsDashing)
			CurrState = States.Sprint;
		
		else if (IsDashing)
			CurrState = States.Dash;
		else
		{
            if(direction == 0)
				CurrState = States.Idle;
			else
				CurrState = States.Walk;
        }
        if ((Input.IsActionJustPressed("dash") && canDash) && !inUI)
            Dash();

        if ((Input.IsActionJustReleased("dash") && isSprinting) || inUI)
            isSprinting = false;

		if (direction > 0.0f)
		{
			FacingRight = true;
			wallDetect.Position = new Vector2(12.5f, 2);
			sprite.FlipH = true;
		}
		else if (direction < 0.0f)
		{
            FacingRight = false;
            wallDetect.Position = new Vector2(-12.5f, 2);
            sprite.FlipH = false;
		}

		if (!IsOnFloor() && !IsDashing && !isSprinting)
		{
			if(Velocity.Y < 0)
			{
                CurrState = States.Jump;
			}
			else
			{
				CurrState = States.Fall;
			}
		}

        NewVelocity = ProcessJump(delta, NewVelocity);
        NewVelocity = ProcessWallCling(delta, NewVelocity);

        if (Knockback.Length() >= 20.0f)
			CurrState = States.Knockback;

        switch (CurrState)
		{
			case States.Dash:
				{
                    if (FacingRight)
						NewVelocity.X = Speed * DashMultiplier * d;
                    else
                        NewVelocity.X = -Speed * DashMultiplier * d;
                    NewVelocity.Y = 0;
					break;
                }
			case States.Sprint:
                NewVelocity.X = Speed * sprintDir * 2 * d;
				break;
            case States.Walk:
			case States.Fall:
			case States.Jump:
                NewVelocity.X = direction * Speed * d;
				break;
			case States.Idle:
                NewVelocity.X = 0;
				break;
			case States.WallCling:
				NewVelocity.Y = NewVelocity.Y / 1.25f;
				break;
			case States.WallJump:
			case States.Knockback:
                break;

            default:
					break;
		}

        
        stateText.Text = "State: " + CurrState;
		hpText.Text = "HP: " + GameCS.Instance.Health;

		
		SetVel(NewVelocity);

        if (Velocity.Length() > 0.05)
			isMoving = true;
		else
			isMoving = false;
	}

	private Vector2 ProcessJump(double delta, Vector2 NewVelocity)
	{
		float d = (float)delta;

		if (!IsOnFloor() && !IsDashing)
		{
			NewVelocity.Y += Gravity * d;
		}

		if (inUI) return NewVelocity;

		// Coyote time
		if (!canJump && IsOnFloor())
		{
			canJump = true;
			if (!coyoteTimeTimer.IsStopped())
			{
				coyoteTimeTimer.Stop();
			}
		}

		if (!IsOnFloor() && canJump && coyoteTimeTimer.IsStopped())
		{
			coyoteTimeTimer.Start();
		}

		// Normal jump
		if (Input.IsActionJustPressed("jump") && jumpOffCooldown && CurrState != States.Dash && (IsOnFloor() || canJump)) 
		{
			isJumping = true;
			NewVelocity.Y = 0;
            NewVelocity.Y -= JumpHeight * d;
			canJump = false;
            jumpCooldownTimer.Start();
        }
		
		// Jump buffer
        if (Input.IsActionJustPressed("jump") && CurrState != States.Dash && !IsOnFloor())
        {
            willJump = true;
			jumpBufferTimer.Start();
			jumpCooldownTimer.Start();
        }

		if (willJump && IsOnFloor())
		{
			NewVelocity.Y -= JumpHeight * d;
		}

        if (IsOnFloor())
        {
            willJump = false;
			isJumping = false;
            jumpBufferTimer.Stop();
        }

		// Variable jump height
		if (Input.IsActionJustReleased("jump") && NewVelocity.Y < 0)
		{
			while(NewVelocity.Y < 0)
			{
				NewVelocity.Y += Gravity * d;
			}
		}
        return NewVelocity;
    }

	private Vector2 ProcessWallCling(double delta, Vector2 NewVelocity)
	{
        float d = (float)delta;

        if (wallDetect.Monitoring)
		{
			foreach (Node2D body in wallDetect.GetOverlappingBodies())
			{
				if (body is TileMapLayer && (CurrState == States.Fall || (Velocity.Y > 0 && CurrState == States.Sprint)))
				{
					CurrState = States.WallCling;
				}
			}
		}
		
        if (CurrState == States.WallCling && Input.IsActionJustPressed("jump") && currWallJumps > 0)
        {
			currWallJumps -= 1;
            wallDetect.SetDeferred("monitoring", false);
			wallJumpTimer.Start();
			isWallJumping = true;
			wallJumpStopTimer.Start();
            NewVelocity.Y = 0;
            NewVelocity.Y -= JumpHeight * d;
			if (FacingRight)
			{
                NewVelocity.X = -250;
			}
			else
			{
                NewVelocity.X = 250;
            }
        }
		if (isWallJumping)
		{
			CurrState = States.WallJump;
		}

		if(CurrState == States.WallCling &&  (
			(Input.IsActionPressed("left") && FacingRight) || (Input.IsActionPressed("right") && !FacingRight)))
		{
			isWallJumping = false;
			CurrState = States.Fall;
		}

		if (IsOnFloor())
		{
			currWallJumps = AmntOfWallJumps;
		}


        return NewVelocity;
	}

	public bool IsMoving() { return isMoving; }


    [Signal]
    public delegate void CardSelectedEventHandler(CardResource card);
    private async Task ProcessAtk(double delta)
	{
		if (inUI) return;

        Direction AtkDir = GetPlayerDirection();

        if (Input.IsActionJustPressed("knife_attack") && canAttack)
		{
			await KnifeAttack(AtkDir);
        }

		if (Input.IsActionJustPressed("throw_card_attack") && canThrow)
		{
            await ThrowingCardAttack(AtkDir);
		}

		if (Input.IsActionJustPressed("swap_active_card_right")) 
		{ 
			currentCard += 1; 
			if (currentCard > 3) currentCard = 1;
			if (currentCard < 0) currentCard = 3;
			EmitSignal(SignalName.CardSelected, currentCard);
		}
		else if (Input.IsActionJustPressed("swap_active_card_left"))
        {
            currentCard -= 1;
            if (currentCard > 3) currentCard = 1;
            if (currentCard < 1) currentCard = 3;
			EmitSignal(SignalName.CardSelected, currentCard);
        }
        if (Input.IsActionJustPressed("use_active_card")) 
		{ 
			await SpecialAttack(currentCard); 
		}
	}

	

	private void ProcessAnims(double delta)
	{
		if (!isAtking)
		{
			switch (CurrState)
			{
				case States.Dash:
					{
						sprite.Animation = "walk";
						sprite.SpeedScale = 1.5f;
						break;
					}
				case States.Sprint:
					sprite.Animation = "walk";
					sprite.SpeedScale = 1.5f;
					break;
				case States.Walk:
					sprite.Animation = "walk";
					sprite.SpeedScale = 1;
					break;
				case States.Idle:
					sprite.Animation = "idle";
					sprite.SpeedScale = 1;
					break;
				case States.WallCling:
					sprite.Animation = "wall_cling";
					sprite.SpeedScale = 1;
					break;
				case States.WallJump:
					sprite.Animation = "idle";
					sprite.SpeedScale = 1;
					break;
				default:
					break;
			}
		}
    }

	private void SetVel(Vector2 vel)
	{
		Velocity = vel;
	}

	[Signal]
	public delegate void CardUsedEventHandler(CardResource card);
    /// <summary>
    /// hi
    /// </summary>
    /// <param name="slot">a number between 1 and 3 corresponding to the slot the card is in</param>
    private async Task SpecialAttack(int slot)
	{
		if (GameCS.Instance.hand.Count < slot) return;
		CardResource card = (CardResource) GameCS.Instance.hand[slot - 1];
		if (card.GetAction() == null) return;

		if (!card.OnCooldown)
		{
			Direction atkDir = GetPlayerDirection();
			card.OnCooldown = true;
			Action atkInst = card.GetAction().Instantiate<Action>();
		
            atkInst.SetActionOwner((Player)this);
			atkInst.Team = ETeam.Player;
			AddChild(atkInst);

            if (FindChild("DamageArea") != null)
            {
                atkInst.GetNode<DamageArea>("DamageArea").KnockbackForce *= GameCS.Instance.InflictedKnockbackMult;
            }
            atkInst.Attack(atkDir);

			EmitSignal(SignalName.CardUsed, card);
			await DelaysCS.Wait(card.BaseCooldown * GameCS.Instance.CardCooldownMod);
			card.OnCooldown = false;
		}
    }

	private async Task KnifeAttack(Direction direction)
	{
        canAttack = false;
		isAtking = true;
		sprite.Animation = "melee_attack";
        KnifeSwing SwingInst = knifeSwingScene.Instantiate<KnifeSwing>();

		SwingInst.Team = ETeam.Player;
		SwingInst.entityOwner = this;
		AddChild(SwingInst);
		SwingInst.HitAction += () => HitKnockback(direction);
		

        SwingInst.GetNode<DamageArea>("DamageArea").KnockbackForce *= GameCS.Instance.InflictedKnockbackMult;
        //GD.Print(SwingInst.GetNode<DamageArea>("DamageArea").KnockbackForce + " knockback");
        SwingInst.Attack(direction);
        GetNode<AudioStreamPlayer2D>("SlashSound").Play();

        await DelaysCS.Wait(GameCS.Instance.AtkCooldown);
		isAtking = false;
        canAttack = true;
    }

	private void HitKnockback(Direction direc)
	{
		switch (direc)
		{
			case Direction.Down:
                Velocity = new(Velocity.X, -650);
                break;
			case Direction.Right:
                ApplyKnockback(new(-1, 0), 400.0f);
                break;
			case Direction.Left:
                ApplyKnockback(new(1, 0), 400.0f);
                break;
        }
	}

	private async Task ThrowingCardAttack(Direction direction)
	{
        canThrow = false;
        ThrowingCard throwingCardInst = throwingCardScene.Instantiate<ThrowingCard>();

        throwingCardInst.Team = ETeam.Player;
		throwingCardInst.entityOwner = this;
        AddChild(throwingCardInst);

        if (FindChild("DamageArea") != null)
        {
            throwingCardInst.GetNode<DamageArea>("DamageArea").KnockbackForce *= GameCS.Instance.InflictedKnockbackMult;
        }
        throwingCardInst.Attack(direction);

        await DelaysCS.Wait(GameCS.Instance.AtkCooldown);
        canThrow = true;    
	}

	private async Task Dash()
	{
		hurtbox.SetDeferred("monitoring", false);
		canDash = false;
        GetNode<AudioStreamPlayer2D>("DashSound").Play();
        IsDashing = true;
		SpawnDashGhosts();
        await DelaysCS.Wait(DashTime);
        IsDashing = false;
        if (Input.IsActionPressed("dash"))
		{
            isSprinting = true;
        }
        hurtbox.SetDeferred("monitoring", true);
        await DelaysCS.Wait(DashCooldown);
		canDash = true;
    }

	private async Task SpawnDashGhosts()
	{
		for(int i = 0; i < AmntOfDashGhosts; i++)
		{
			await DelaysCS.Wait(DashTime / AmntOfDashGhosts);
			InstanceGhost();
		}
	}

	[Signal]
	public delegate void DashGhostSpawnEventHandler();
	private void InstanceGhost()
	{
		PackedScene scene = GD.Load<PackedScene>("uid://cpu6bpre70y1m");
        var inst = scene.Instantiate<Ghost>();
		inst.FlipH = sprite.FlipH;
		AddSibling(inst);
		inst.Position = Position;
		EmitSignal(SignalName.DashGhostSpawn);
	}

	private Direction GetPlayerDirection(bool atkWhileGrounded = false)
	{

        if ((atkWhileGrounded || !IsOnFloor()) && Input.IsActionPressed("down"))
        {
            return Direction.Down;
        }
        else if (Input.IsActionPressed("up"))
        {
            return Direction.Up;
        }
        else if (!FacingRight)
        {
            return Direction.Left;
        }
        else
        {
            return Direction.Right;
        }
    }

	[Signal]
	public delegate void GetHitEventHandler();
	public override bool TakeDamage(int damage)
    {
        if (Dead) return false;

        if (canDamage)
        {
            if (ITime > 0.05)
            {
                iTimer.Start();
                canDamage = false;
                //GD.Print("now invincible");
            }
            GetNode<AudioStreamPlayer2D>("HurtSound").Play();
            GameCS.Instance.Health -= damage;
            //GD.Print($"ow ({GameCS.Instance.Health})");
			EmitSignal(SignalName.GetHit);
			WorldCameraCS.AddShake();
			flash = 1.0f;
		}
        return GameCS.Instance.Health == 0;
    }


    public override void _Notification(int what)
    {
        if (what == NotificationPredelete)
		{
			GameCS.Instance.Player = null;
		}
    }

	public void UpdatePassiveActions()
	{
		foreach(Node2D action in GetNode<Node2D>("PassiveActions").GetChildren())
		{
			if(action is PassiveAction)
			{
				PassiveAction pAction = (PassiveAction)action;
				pAction.Despawn();
			}
		}

		foreach(PackedScene action in GameCS.Instance.passiveActions)
		{
			PassiveAction actionInst = (PassiveAction)action.Instantiate();
			actionInst.SetOwner((Player)this);
            GetNode<Node2D>("PassiveActions").AddChild(actionInst);
			
		}
	}


	public Interactable? HoveredInteractable = null;
	private void ProcessInteracting()
	{
        if (FacingRight)
			interactor.TargetPosition = new Vector2(25, 0);
		else
            interactor.TargetPosition = new Vector2(-25, 0);

        var collider = interactor.GetCollider();
		if (collider == null || collider is not Interactable) 
		{
			if (HoveredInteractable != null)
			{
				HoveredInteractable.Unhover();
				HoveredInteractable = null;
			}
			return;
		}

		Interactable interactable = (Interactable)collider;
        if (interactable.AutoPickup) { return; }
        if (interactable != HoveredInteractable)
		{
			HoveredInteractable = interactable;
			HoveredInteractable.Hover();
		}

		if (Input.IsActionJustPressed("interact") && HoveredInteractable != null)
		{
			HoveredInteractable.Interact();
			HoveredInteractable = null;
		}
    }

	public void ToggleDeck()
	{
		if (!IsInstanceValid(deckLayer) && !SelectorCS.IsActive())
		{
            PackedScene MenuScene = GD.Load<PackedScene>("uid://bpr258jbccsna");
			deckLayer = MenuScene.Instantiate<CanvasLayer>();
			AddChild(deckLayer);
			deckLayer.Call("open");
        }
		else if (IsInstanceValid(deckLayer))
		{
			deckLayer.Call("close");
		}
	}

	public override async Task ApplyKnockback(Vector2 direc, float force)
	{
		await base.ApplyKnockback(direc, force * GameCS.Instance.TakenKnockbackMult);
	}
}
