using Godot;
using System;
using System.Linq;

public partial class EncirclingKnivesAction : PassiveAction
{
    [Export]
    public float Distance = 50.0f;
    [Export]
    public float SpeedMult = 3.0f;
    //Only works with 6 knives for some reason
    [Export]
    public float RespawnTime = 0.5f;
    public int AmntOfKnives = 6;
    private Node2D knives;
    private float theta = 0.0f;
    private Timer respawnTimer;
    private bool respawning;
    
    public override void _Ready()
    {
        knives = GetNode<Node2D>("Knives");
        respawnTimer = GetNode<Timer>("RespawnTimer");
        respawnTimer.Timeout += () => SpawnKnives();
        SpawnKnives();
    }
    public override void _PhysicsProcess(double delta)
    {
        theta -= (float)delta * SpeedMult;
        for(int i = 0; i < AmntOfKnives; i++)
        {
            if (knives.GetChildCount() > i && knives.GetChild(i) != null)
            {
                Knife currKnife = (Knife)knives.GetChild(i);
                currKnife.GlobalPosition = GlobalPosition;
                float knifeOffset = i;
                currKnife.GlobalPosition += new Vector2((float)Math.Cos(theta + (knifeOffset)), (float)Math.Sin(theta + knifeOffset)) * Distance;
                currKnife.Rotation = new Vector2((float)Math.Cos(theta + (knifeOffset)), (float)Math.Sin(theta + knifeOffset)).Angle();
            }
        }
        if(knives.GetChildCount() == 0 && !respawning)
        {
            respawning = true;
            respawnTimer.Start(RespawnTime);
        }
    }

    private void SpawnKnives()
    {
        for (int i = 0; i < AmntOfKnives; i++)
        {
            PackedScene knifeScene = GD.Load<PackedScene>("uid://cla88i1fmo6dl");
            Knife knifeInst = knifeScene.Instantiate<Knife>();
            knifeInst.SetTeam(this.Team);
            knives.AddChild(knifeInst);
        }
        respawning = false;
    }
}
