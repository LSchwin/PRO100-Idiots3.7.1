using Godot;
using System;

public partial class WorldCameraCS : Node
{
    public static WorldCameraCS Instance { get; private set; }
    public override void _Ready()
    {
        Instance = this;
    }
    private Node Global()
    { return GetNode("/root/WorldCamera"); }

    public static void SetTarget(Node target = null, float time = 1.0f)
    {
        Instance.Global().Call("set_target", target, time);
    }
}
