using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using GDArray = Godot.Collections.Array;

public partial class GameCS : Node
{
    public static GameCS Instance { get; private set; }

    public Player Player;
    public GDArray deck = new GDArray();
    public GDArray hand = new GDArray();
    public GDArray passiveActions = new GDArray();
    public readonly float BaseAtkCooldown = 0.5f;
    public readonly int BaseHealth = 50;
    public readonly int BaseAtk = 5;

    public float Notoriety { get; set { field = (value < 0.0f) ? 0.0f : value; } }
    public int Money { get; set { field = (value < 0) ? 0 : value; } }
    public int MaxHealth { get; set { field = (value < 0) ? 0 : value; } } = 50;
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
    } = 50;
    public int Atk { get; set { field = (value < 0) ? 0 : value; } }
    public float AtkCooldown { get; set { field = (value < 0) ? 0 : value; } } = 0.5f;


    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        Instance = this;
        var passive = GD.Load<CardResource>("uid://d1hdj7c0phhqv");
        var active = GD.Load<CardResource>("uid://cibfkthvglfax");
        var firework = GD.Load<CardResource>("uid://kxen5jasll2d");
        var bullRush = GD.Load<CardResource>("uid://csw812i0ufjnr");
        var briars = GD.Load<CardResource>("uid://r3fpqxgdni51");

        AddToDeck(firework);
        MoveToHand(firework);
        AddToDeck(bullRush);
        MoveToHand(bullRush);
        //AddToDeck(briars);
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
        GD.Print($"Added {card.Name} to deck");
        CalculateCardBonuses();
    }
    public static bool RemoveFromDeck(CardResource card)
    {
        bool success = Instance.deck.Remove(card);
        CalculateCardBonuses();
        GD.Print(success ? $"Removed {card.Name} from deck" : $"{card.Name} does not exist in deck");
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
        GD.Print($"Added {card.Name} to hand from deck");
        Instance.EmitSignal(SignalName.CardMovedToHand, card);
        return success;
    }

    public static bool RemoveFromHand(CardResource card)
    {
        // can't remove a card from your hand if it's not there
        if (!Instance.hand.Contains(card)) return false;
        if (card.OnCooldown)
        {
            GD.Print($"{card.Name} is on cooldown, cannot remove from hand");
            return false;
        }

        Instance.deck.Add(card);
        bool success = Instance.hand.Remove(card);
        CalculateCardBonuses();
        GD.Print(success ? $"Removed {card.Name} from hand" : $"{card.Name} does not exist in hand");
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

        // flat bonuses first
        foreach (CardResource card in Instance.deck)
        {
            var dict = card.GetPassives();
            if (dict.ContainsKey("attack")) atk += (int)dict["attack"];
            if (dict.ContainsKey("health")) health += (int)dict["health"];
            if (dict.ContainsKey("atkCooldown")) cooldown += (float)dict["cooldown"];
        }
        // then multipliers
        foreach (CardResource card in Instance.deck)
        {
            var dict = card.GetPassives();
            if (dict.ContainsKey("attackMult")) atk = (int)(atk * (float)dict["attackMult"]);
            if (dict.ContainsKey("healthMult")) health = (int)(health * (float)dict["healthMult"]);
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

        GD.Print($"attack:{Instance.Atk}\nhealth:{Instance.Health}/{Instance.MaxHealth}");
    }

    public static void ResetStats()
    {
        Instance.MaxHealth = Instance.BaseHealth;
        Instance.Health = Instance.MaxHealth;
        Instance.Atk = Instance.BaseAtk;
        Instance.AtkCooldown = Instance.BaseAtkCooldown;
    }
}