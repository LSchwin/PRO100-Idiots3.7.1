using Godot;
using System;

public partial class WorldCameraCS : Node
{
    public static WorldCameraCS Instance { get; private set; }
    public override void _Ready()
    {
        Instance = this;
    }
    private Node Global() => GetNode("/root/WorldCamera");

    public static void SetTarget(Node target = null, float time = 1.0f) => Instance.Global().Call("set_target", target, time);

    public static void AddShake(float amount = 1.5f) => Instance.Global().Call("add_shake", amount);
}
