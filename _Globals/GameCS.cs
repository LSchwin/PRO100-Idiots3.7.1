using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using GDArray = Godot.Collections.Array;

public partial class GameCS : Node
{
	public static GameCS Instance { get; private set; }

	public Dictionary<string, CardResource> cards = new Dictionary<string, CardResource>();

	public Player Player;
	public GDArray deck = new GDArray();
	public GDArray hand = new GDArray();
	public GDArray passiveActions = new GDArray();
	public readonly float BaseAtkCooldown = 0.5f;
	public readonly float BaseCardCooldown = 1.0f;
	public readonly int BaseHealth = 40;
	public readonly int BaseAtk = 5;
	public readonly float BaseTakenKnockback = 1.0f;
	public readonly float BaseInflictedKnockback = 1.0f;

	public float Notoriety { get; set { field = (value < 0.0f) ? 0.0f : value; } }
	public int Money { get; set { field = (value < 0) ? 0 : value; } }
	public int MaxHealth { get; set { field = (value < 0) ? 0 : value; } } = 40;
	public int Health
	{
		get;
		set
		{
			field = (value > MaxHealth)
				? MaxHealth
				: (value < 0)
					? 0
					: value;
		}
	} = 40;
	public int Atk { get; set { field = (value < 0) ? 0 : value; } }
	public float AtkCooldown { get; set { field = (value < 0) ? 0 : value; } } = 0.5f;
	public float CardCooldownMod { get; set; } = 1.0f;
	public float TakenKnockbackMult { get; set { field = (value < 0) ? 0 : value; } } = 1.0f;
	public float InflictedKnockbackMult { get; set { field = (value < 0) ? 0 : value; } } = 1.0f;
	public bool TreasureCollected = false;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
		cards = FetchCards();
		var firework = cards["Firework"];
		var bullRush = cards["Bull Rush"];
		var briars = cards["Briars"];
		var encirclingKnives = cards["Encircling Knives"];
		var stonewall = cards["Stonewall"];
		var rapidFire = cards["Rapid Fire"];
		var magicBow = cards["Magic Bow"];

		//AddToDeck(firework);
		//MoveToHand(firework);
		//AddToDeck(bullRush);
		//MoveToHand(bullRush);
		//AddToDeck(magicBow);
		//MoveToHand(magicBow);
		//AddToDeck(briars);
		//AddToDeck(encirclingKnives);
		//AddToDeck(stonewall);
		//AddToDeck(rapidFire);
	}

	public static Dictionary<string, CardResource> FetchCards()
	{
		var dict = new Dictionary<string, CardResource>();
		string activesPath = "res://Game/Cards/Actives/";
		string passivesPath = "res://Game/Cards/Passives/";
		foreach (var file in ResourceLoader.ListDirectory(activesPath))
		{
			var resource = GD.Load<CardResource>(activesPath + file);
			if (resource != null)
			{
				dict.Add(resource.Name, resource);
			}
		}
		foreach (var file in ResourceLoader.ListDirectory(passivesPath))
		{
			var resource = GD.Load<CardResource>(passivesPath + file);
			if (resource != null)
			{
				dict.Add(resource.Name, resource);
			}
		}
		foreach (var card in dict)
		{
			//GD.Print(card);
		}
		return dict;
	}
	public Dictionary<string, CardResource> GetAllCards()
	{
		return cards;
	}

	public static GDArray GetDeck()
	{
		return Instance.deck;
	}
	public static GDArray GetHand()
	{
		return Instance.hand;
	}

	public static bool SwapCard(CardResource handCard, CardResource deckCard)
	{
		bool removedFromDeck = false;
		bool removedFromActive = false;

		if (Instance.deck.Contains(deckCard) && Instance.hand.Contains(handCard))
		{
			removedFromActive = RemoveFromHand(handCard);
			removedFromDeck = RemoveFromDeck(deckCard);
			AddToDeck(handCard);
			MoveToHand(deckCard);
		}
		return removedFromActive && removedFromDeck;
	}

	public static void AddToDeck(CardResource card)
	{
		Instance.deck.Add(card);
		//GD.Print($"Added {card.Name} to deck");
		Instance.Player.UpdatePassiveActions();
		CalculateCardBonuses();
    }
	public static bool RemoveFromDeck(CardResource card)
	{
		bool success = Instance.deck.Remove(card);
		CalculateCardBonuses();
        Instance.Player.UpdatePassiveActions();
        //GD.Print(success ? $"Removed {card.Name} from deck" : $"{card.Name} does not exist in deck");
        return success;
	}

	[Signal]
	public delegate void CardMovedToHandEventHandler(CardResource card);
	public static bool MoveToHand(CardResource card)
	{
		// can't move a card to your hand if it doesn't exist in your deck
		if (!Instance.deck.Contains(card)) return false;

		Instance.hand.Add(card);
		bool success = Instance.deck.Remove(card);
		CalculateCardBonuses();
		//GD.Print($"Added {card.Name} to hand from deck");
		Instance.EmitSignal(SignalName.CardMovedToHand, card);
        Instance.Player.UpdatePassiveActions();
        return success;
	}

	public static bool RemoveFromHand(CardResource card)
	{
		// can't remove a card from your hand if it's not there
		if (!Instance.hand.Contains(card)) return false;
		if (card.OnCooldown)
		{
			//GD.Print($"{card.Name} is on cooldown, cannot remove from hand");
			return false;
		}

		Instance.deck.Add(card);
		bool success = Instance.hand.Remove(card);
		CalculateCardBonuses();
        //GD.Print(success ? $"Removed {card.Name} from hand" : $"{card.Name} does not exist in hand");
        Instance.Player.UpdatePassiveActions();
        return success;
	}

	public static bool RotateFromHand(CardResource card)
	{
		if (Instance.hand.Contains(card)) return RemoveFromHand(card);
		else if (Instance.deck.Contains(card)) return MoveToHand(card);
		return false;
	}

	public static void CalculateCardBonuses()
	{
		// "reset" values
		int health = Instance.BaseHealth;
		int atk = Instance.BaseAtk;
		float cooldown = Instance.BaseAtkCooldown;
		float cardCooldown = Instance.BaseCardCooldown;
		float takenKnockback = Instance.BaseTakenKnockback;
		float inflictedKnockback = Instance.BaseInflictedKnockback;

		// flat bonuses first
		foreach (CardResource card in Instance.deck)
		{
			var dict = card.GetPassives();
			if (dict.ContainsKey("attack")) atk += (int)dict["attack"];
			if (dict.ContainsKey("health")) health += (int)dict["health"];
			if (dict.ContainsKey("atkCooldown")) cooldown += (float)dict["atkCooldown"];
		}
		// then multipliers
		foreach (CardResource card in Instance.deck)
		{
			var dict = card.GetPassives();
			if (dict.ContainsKey("attackMult")) atk = (int) Math.Round(atk * (float)dict["attackMult"]);
			if (dict.ContainsKey("healthMult")) health = (int) Math.Round(health * (float)dict["healthMult"]);
            if (dict.ContainsKey("cardCooldown")) cardCooldown *= (float)dict["cardCooldown"];
            if (dict.ContainsKey("takenKnockback")) takenKnockback *= (float)dict["takenKnockback"];
			if (dict.ContainsKey("inflictedKnockback")) inflictedKnockback *= (float)dict["inflictedKnockback"];
		}

		// then special passive actions (e.g. briars)
		Instance.passiveActions.Clear();
		foreach (CardResource card in Instance.deck)
		{
			if (card.PassiveAction != null)
			{
				Instance.passiveActions.Add(card.PassiveAction);
			}
		}

		if (health > Instance.MaxHealth)
		{
			int boost = health - Instance.MaxHealth;
			Instance.MaxHealth = health;
			Instance.Health += boost;
		}
		else
		{
			int current = Instance.Health;
			Instance.MaxHealth = health;
			// if your max health is reduced below your current health this will damage you
			// otherwise your health should remain the same
			Instance.Health = current;
		}
		Instance.Atk = atk;
		Instance.AtkCooldown = cooldown;
		Instance.CardCooldownMod = cardCooldown;
		Instance.TakenKnockbackMult = takenKnockback;
		Instance.InflictedKnockbackMult = inflictedKnockback;

		//GD.Print($"attack:{Instance.Atk}" +
		//	$"\nhealth:{Instance.Health}/{Instance.MaxHealth}" +
		//	$"\natk cooldown:{Instance.AtkCooldown}" +
		//	$"\nknockback taken:{Instance.TakenKnockbackMult}" +
		//	$"\nknockback dealt:{Instance.InflictedKnockbackMult}" +
		//	$"\ncard cooldown mod:{Instance.CardCooldownMod}");
	}

	public static void ResetStats()
	{
		Instance.MaxHealth = Instance.BaseHealth;
		Instance.Health = Instance.MaxHealth;
		Instance.Atk = Instance.BaseAtk;
		Instance.AtkCooldown = Instance.BaseAtkCooldown;
		Instance.TreasureCollected = false;
		Instance.Money = 0;
		foreach(CardResource card in GetHand())
		{
            Instance.deck.Add(card);
            bool success = Instance.hand.Remove(card);
            CalculateCardBonuses();
            //GD.Print(success ? $"Removed {card.Name} from hand" : $"{card.Name} does not exist in hand");
            Instance.Player.UpdatePassiveActions();
        }
		foreach(CardResource card in GetDeck())
		{
			RemoveFromDeck(card);
		}
	}

	public static float GetCardCooldownMod() => Instance.CardCooldownMod;

}