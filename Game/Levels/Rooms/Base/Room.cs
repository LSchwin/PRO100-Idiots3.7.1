using Godot;
using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using static Room;

public partial class Room : Node2D
{
	public enum ConnectDirection
	{
		Left = 0, 
		Right, 
		Up, 
		Down
	}

    public enum RoomType
    {
        Normal = 0,
		Treasure = 1,
		Start = 2,
		Exit = 3,
		Shop = 4,
		Side = 5
    }

	public enum AvailableConnectionDirection 
	{
		HorizontalOnly,
		VerticalOnly,
		All,
		LeftDown,
		RightDown,
		UpRight,
		UpLeft,
		NoLeft,
		NoRight,
		NoUp,
		NoDown,
	}

    public class Connection
	{
		public Connection() {}
		public ConnectDirection direction;
        public Vector2I coordinatesLocal;
        public Godot.Vector2 coordinatesWorld;
		public bool open = false;
		public Room connectedRoom;
	}

	public static Vector2I connectTileStartLeft = new Vector2I(0, 0);
	public static Vector2I connectTileStartRight = new Vector2I(1, 0);
	public static Vector2I connectTileStartUp = new Vector2I(2, 0);
	public static Vector2I connectTileStartDown = new Vector2I(2, 1);

	[Export]
	public RoomType roomType;

	[Export]
    public AvailableConnectionDirection connectionDirection;

	[Export]
    public ConnectDirection goingTo;

    public ConnectDirection comingFrom;
	public Rect2I rect;
	public TileMapLayer connectionLayer;
	public TileMapLayer decorLayer;


    public List<List<Connection>> allConnections = new List<List<Connection>>();
    public List<Connection> connectionsLeft = new List<Connection>();
	public List<Connection> connectionsRight = new List<Connection>();
	public List<Connection> connectionsUp = new List<Connection>();
	public List<Connection> connectionsDown = new List<Connection>();

	public Node enemyNode;
	public Node lootNode;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
		connectionLayer = GetNode<TileMapLayer>("ConnectionTileMapLayer");
		decorLayer = GetNode<TileMapLayer>("TileMapLayer");

		connectionLayer.Hide();

		enemyNode = GetNode("Enemies");
		lootNode = GetNode("Loot");

        rect = decorLayer.GetUsedRect();
		rect.Size *= 32;

		SetConnections();

	}



	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public int GetEnemyScore()
	{
		int roomEnemyScore = 0;
		var enemies = GetNode<Node2D>("Enemies");

		var enemyArray = enemies.GetChildren();
		foreach (var enemy in enemyArray)
		{
			if (enemy is not Enemy) continue;
			roomEnemyScore += ((Enemy)enemy).EnemyScore;
		}

		return roomEnemyScore;
	}

	public int GetLootScore()
	{
		int roomLootScore = 0;
		var lootNode = GetNode<Node2D>("Loot");

		var lootArray = lootNode.GetChildren();
		foreach (var loot in lootArray)
		{
            if (loot is not Pickup) continue;
			roomLootScore += ((Pickup)loot).LootScore;
        }

        return roomLootScore;
	}

	private void SetConnections()
	{
		AddConnections(ref connectionsLeft, connectTileStartLeft, ConnectDirection.Left);
		AddConnections(ref connectionsRight, connectTileStartRight, ConnectDirection.Right);
		AddConnections(ref connectionsUp, connectTileStartUp, ConnectDirection.Up);
		AddConnections(ref connectionsDown, connectTileStartDown, ConnectDirection.Down);

		allConnections.Add(connectionsLeft);
		allConnections.Add(connectionsRight);
		allConnections.Add(connectionsDown);
		allConnections.Add(connectionsUp);
    }

    private void AddConnections(ref List<Connection> connections, Vector2I id, ConnectDirection direction)
	{
        Godot.Collections.Array<Vector2I> connectionCoordinates = connectionLayer.GetUsedCellsById(0, id);
        foreach (Vector2I coordinate in connectionCoordinates)
        {
            Connection connection = new Connection();
            connection.coordinatesLocal = coordinate;
			connection.coordinatesWorld = coordinate * 32;
			connection.direction = direction;
            connection.open = false;

            connections.Add(connection);
        }
    }



	public List<Connection> GetAvailableConnections()
	{
		List<Connection> avaiableConnections = new List<Connection>();

		foreach(var list in allConnections)
		{
			foreach(var connection in list)
			{
				if (!connection.open) avaiableConnections.Add(connection);
            }
		}

		return avaiableConnections;
    }

    public List<Connection> GetAvailableConnections(List<Connection> connections)
    {
        List<Connection> avaiableConnections = new List<Connection>();

        foreach (var connection in connections)
        {
            if (!connection.open) avaiableConnections.Add(connection);
        }

        return avaiableConnections;
    }


}
