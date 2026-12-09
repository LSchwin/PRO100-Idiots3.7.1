using Godot;
using Godot.Collections;
using System.Threading.Tasks;

public partial class Shopkeeper : Interactable
{
	[Export] public Array<string> LinesGreeting { get; set; } = [ "Greetings." ];
	[Export] public Array<string> LinesSpeak { get; set; } = ["Hello."];
    [Export] public Array<string> LinesPurchase { get; set; } = ["Thank you for your patronage."];


    public override void _Ready()
    {
        base._Ready();

		dialogue = GetNode<RichTextLabel>("Dialogue");
    }

	private RichTextLabel dialogue;
	private Tween tween;

	private async Task DoDialogue(string text)
	{
		dialogue.Text = text;
		dialogue.Show();
		if (tween != null) tween.Kill();
		tween = dialogue.CreateTween();
		tween.TweenProperty(dialogue, "visible_characters", dialogue.Text.Length, dialogue.Text.Length * 0.01f).From(0);
		GetNode<Timer>("SpeakCooldown").Start(1.9f);
	}

	public void OnSpeakCooldownTimeout()
	{
        dialogue.Hide();
    }


    public void OnBodyEnteredGreetingArea(Node body)
	{
		if (body is Player) Greet();
	}

	private bool greeted = false;
	public void Greet()
	{
		if (greeted) return;
		greeted = true;
		DoDialogue(LinesGreeting[GD.RandRange(0, LinesGreeting.Count - 1)]);
	}

	public void Speak() => DoDialogue(LinesSpeak[GD.RandRange(0, LinesSpeak.Count-1)]);

	public void PurchasedItem() => DoDialogue(LinesPurchase[GD.RandRange(0, LinesPurchase.Count - 1)]);
}
