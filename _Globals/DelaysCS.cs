using Godot;



public partial class DelaysCS : Node
{
	public static DelaysCS Instance { get; private set; }
	public override void _Ready()
	{
		Instance = this;
	}
    private Node Global() => GetNode("/root/Delays"); // The reference to the GDScript global


    /// <summary>
    /// Used to await an amount in seconds.
    /// </summary>
    /// <param name="time">The time in seconds to await.</param>
    public static Signal Wait(float time)
	{
		return (Signal)Instance.Global().Call("wait", time);
	}

	/// <summary>
	/// Used to await an amount in seconds, irrespective of the Engine's time scale.
	/// </summary>
	/// <param name="time">The time in seconds to await.</param>
	public static Signal Pause(float time)
	{
		return (Signal)Instance.Global().Call("pause", time);
	}


	public static SignalAwaiter Frame()
	{
        return Instance.ToSignal(Instance.GetTree(), SceneTree.SignalName.ProcessFrame);
    }
}
