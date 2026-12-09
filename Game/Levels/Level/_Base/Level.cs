using Godot;
using Godot.Collections;
using Godot.NativeInterop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Room;
using BranchRoomTypeArray = Godot.Collections.Array<Godot.Collections.Array<Room.RoomType>>;
using Connection = Room.Connection;
using PackedSceneArray = Godot.Collections.Array<Godot.PackedScene>;
using RoomDictionary = Godot.Collections.Dictionary<Room.RoomType, Godot.Collections.Array<Godot.PackedScene>>;
using RoomType = Room.RoomType;
using RoomTypeArray = Godot.Collections.Array<Room.RoomType>;


public partial class Level : Node2D
{
    public class Branch
    {
        public List<Room> rooms = new List<Room>();
        public int branchEnemyScore = 0;
        public int branchLootScore = 0;
    }

    /// <summary>
    /// This is the order the rooms appear on the main branch.
    /// </summary>
    [Export]
    public RoomTypeArray mainBranchRoomOrder = new RoomTypeArray();

    /// <summary>
    /// This is the order the rooms appear on the main branch.
    /// </summary>
    [Export]
    public BranchRoomTypeArray branchRoomOrders = new BranchRoomTypeArray();

    /// <summary>
    /// This is the types of enemies that can appear in the level.
    /// </summary>
    [Export]
    public PackedSceneArray spawnableEnemies = new PackedSceneArray();

    /// <summary>
    /// This is the types of roomcs that can appear in the level.
    /// </summary>
    [Export]
    public RoomDictionary AvailableRooms = new RoomDictionary()
    {
        {RoomType.Normal,   new PackedSceneArray() },
        {RoomType.Treasure, new PackedSceneArray() },
        {RoomType.Start,    new PackedSceneArray() }, //get rid of this line?
        {RoomType.Exit,     new PackedSceneArray() },
        {RoomType.Shop,     new PackedSceneArray() },
        {RoomType.Side,     new PackedSceneArray() }
    };

    [Export]
    int numBranches = 0;

    [Export]
    int CardLootCost = 1;

    [Export]
    int HealLootCost = 1;

    [Export]
    int ChipLootCost = 1;

    [Export]
    int CardChance = 1;

    [Export]
    int HealChance = 1;

    [Export]
    int ChipChance = 1;

    public List<Branch> allBranches = new List<Branch>(); 
    List<Room> allRooms = new List<Room>();

    public int levelEnemyScore { get; set; }
    public int levelLootScore { get; set; }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
        GD.Randomize();

        var room1 = GetNode<Room>("Room1");
        allRooms.Add(room1);
        Branch mainBranch = new Branch();
        mainBranch.rooms.Add(room1);
        allBranches.Add(mainBranch);

        //ColorRect cr = new ColorRect();
        //room1.AddChild(cr);
        //cr.Size = room1.rect.Size;
        //cr.GlobalPosition = room1.GlobalPosition;
        //var color = new Color(0, 0.5f, 0f, 0.25f);
        //color.H += mainBranch.rooms.Count * 0.02f;
        //cr.Color = color;
        //cr.ZIndex = -5;

        Generate(mainBranch.rooms);
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void Generate(List<Room> mainBranchList)
	{
        GenerateMainBranch(mainBranchList);
        GenerateSideBranches();
        DeleteAllOpenConnections();
        ConfigureRoomScores();
        SpawnEnemies();
        SpawnLoot();
        //GD.Print($"{allRooms.Count}");
    }

    public bool GenerateBranch(Room startingRoom, RoomTypeArray orderOfRooms, List<Room> roomList)
    {
        int iteration = 0;

        ConnectDirection directionGoing = default;
        int directionCount = 0;
        int directionCountAttempts = 0;

        foreach (var roomType in orderOfRooms)
        {
            GD.PrintRich($"[color=PINK] RoomType:{roomType}");
            bool roomChosenSuccesfully = false;
            do
            {
                Room oldRoom = default;
                if (iteration == 0) oldRoom = startingRoom;
                else oldRoom = roomList.ElementAt(roomList.Count - 1);

                var prevRoomConnectionList = GetPreviousRoomConnections(oldRoom);

                ShuffleRoomListWithHorizontalWeight(ref prevRoomConnectionList);
                foreach (var list in prevRoomConnectionList)
                {
                    if (iteration == 0 && list.Count > 0) directionGoing = list.First().direction;
                    if (directionCount > 3)
                    {
                        if (directionCountAttempts > 20)
                        {
                            directionCount = 0;
                            directionCountAttempts = 0;
                            break;
                        }
                        directionCountAttempts++;
                        continue;
                    }
                        
                    ConnectDirection direction = default;
                    if (list.Count > 0)
                    {
                        direction = list.First().direction;
                    }
                    else { continue; }
                    oldRoom.goingTo = direction;
                    

                    foreach (var oldRoomConnection in list)
                    {
                        if (!oldRoomConnection.open)
                        {
                            // choose random room 
                            var roomArray = AvailableRooms[roomType];
                            int randomNumber = GD.RandRange(0, roomArray.Count - 1);
                            var chosenRoom = roomArray.ElementAt(randomNumber);

                            Room createdRoom = chosenRoom.Instantiate<Room>();
                            AddChild(createdRoom);
                            roomList.Add(createdRoom);

                            List<Connection> newRoomConnections = default;
                            switch (oldRoom.goingTo)
                            {
                                case ConnectDirection.Left:
                                    newRoomConnections = createdRoom.GetAvailableConnections(createdRoom.connectionsRight);
                                    break;
                                case ConnectDirection.Right:
                                    newRoomConnections = createdRoom.GetAvailableConnections(createdRoom.connectionsLeft);
                                    break;
                                case ConnectDirection.Up:
                                    newRoomConnections = createdRoom.GetAvailableConnections(createdRoom.connectionsDown);
                                    break;
                                case ConnectDirection.Down:
                                    newRoomConnections = createdRoom.GetAvailableConnections(createdRoom.connectionsUp);
                                    break;
                            }

                            newRoomConnections.Shuffle();
                            foreach (var connection in newRoomConnections)
                            {
                                if (AttemptConnectRooms(oldRoom, oldRoomConnection, createdRoom, connection))
                                {
                                    oldRoomConnection.connectedRoom = createdRoom;
                                    connection.connectedRoom = oldRoom;
                                    roomChosenSuccesfully = true;
                                    allRooms.Add(oldRoom);

                                    if (iteration != 0 && directionGoing == oldRoomConnection.direction) directionCount++;
                                    if (directionGoing != oldRoomConnection.direction)
                                    {
                                        directionGoing = oldRoomConnection.direction;
                                        directionCount = 0;
                                    }

                                    //ColorRect cr = new ColorRect();
                                    //createdRoom.AddChild(cr);
                                    //cr.Size = createdRoom.rect.Size;
                                    //cr.GlobalPosition = createdRoom.GlobalPosition;
                                    //var color = new Color(0, 0.5f, 0f, 0.25f);
                                    //color.H += roomList.Count * 0.02f;
                                    //cr.Color = color;
                                    //cr.ZIndex = -5;

                                    break;
                                }
                            }

                            if (!roomChosenSuccesfully)
                            {
                                roomList.Remove(createdRoom);
                                createdRoom.QueueFree();
                            }
                        }
                        if (roomChosenSuccesfully) { break; }
                    }
                    if (roomChosenSuccesfully) { break; }
                }

                if (roomChosenSuccesfully) 
                {
                    break;
                }
                else
                {
                    var previousRoom = roomList.Last();

                    if (previousRoom != startingRoom)
                    {
                        directionGoing = default;
                        directionCount = 0;

                        roomList.Remove(previousRoom);
                        allRooms.Remove(previousRoom);
                        previousRoom.QueueFree();
                    }
                    else { return false; }
                }
            } while (roomChosenSuccesfully == false);
            iteration++;
        }
        return true;
    }

    public List<List<Connection>> GetPreviousRoomConnections(Room oldRoom)
    {
        List<List<Connection>> returnList = new List<List<Connection>>();

        switch (oldRoom.connectionDirection)
        {
            case AvailableConnectionDirection.HorizontalOnly:
                returnList.Add(oldRoom.connectionsLeft);
                returnList.Add(oldRoom.connectionsRight);
                break;
            case AvailableConnectionDirection.VerticalOnly:
                returnList.Add(oldRoom.connectionsUp);
                returnList.Add(oldRoom.connectionsDown);
                break;
            case AvailableConnectionDirection.All:
                returnList.Add(oldRoom.connectionsUp);
                returnList.Add(oldRoom.connectionsDown);
                returnList.Add(oldRoom.connectionsLeft);
                returnList.Add(oldRoom.connectionsRight);
                break;
            case AvailableConnectionDirection.LeftDown:
                returnList.Add(oldRoom.connectionsLeft);
                returnList.Add(oldRoom.connectionsDown);
                break;
            case AvailableConnectionDirection.RightDown:
                returnList.Add(oldRoom.connectionsDown);
                returnList.Add(oldRoom.connectionsRight);
                break;
            case AvailableConnectionDirection.UpRight:
                returnList.Add(oldRoom.connectionsRight);
                returnList.Add(oldRoom.connectionsUp);
                break;
            case AvailableConnectionDirection.UpLeft:
                returnList.Add(oldRoom.connectionsUp);
                returnList.Add(oldRoom.connectionsLeft);
                break;
            case AvailableConnectionDirection.NoLeft:
                returnList.Add(oldRoom.connectionsUp);
                returnList.Add(oldRoom.connectionsDown);
                returnList.Add(oldRoom.connectionsRight);
                break;
            case AvailableConnectionDirection.NoRight:
                returnList.Add(oldRoom.connectionsUp);
                returnList.Add(oldRoom.connectionsDown);
                returnList.Add(oldRoom.connectionsLeft);
                break;
            case AvailableConnectionDirection.NoUp:
                returnList.Add(oldRoom.connectionsRight);
                returnList.Add(oldRoom.connectionsDown);
                returnList.Add(oldRoom.connectionsLeft);
                break;
            case AvailableConnectionDirection.NoDown:
                returnList.Add(oldRoom.connectionsRight);
                returnList.Add(oldRoom.connectionsDown);
                returnList.Add(oldRoom.connectionsLeft);
                break;
            default:
                GD.PushError("AvailableConnectionDirection CANNOT be NULL");
                break;
        }

        return returnList;
    }

    // return true if the room has been placed and is not colliding with other rooms, false if no
    private bool AttemptConnectRooms(Room oldRoom, Connection oldRoomConnection, Room newRoom, Connection newRoomConnection)
    {
        Vector2 offset = new Vector2();
        switch (oldRoomConnection.direction)
        {
            case ConnectDirection.Left:
                offset.X = -32;
                break;
            case ConnectDirection.Right:
                offset.X = 32;
                break;
            case ConnectDirection.Up:
                offset.Y = -32;
                break;
            case ConnectDirection.Down:
                offset.Y = 32;
                break;
            default:
                break;
        }

        newRoom.Position += oldRoomConnection.coordinatesWorld + oldRoom.Position - newRoomConnection.coordinatesWorld + offset;
        newRoom.rect.Position = (Vector2I)newRoom.Position;

        if (CheckRoomCollisions(newRoom))
        {
            oldRoomConnection.open = true;
            newRoomConnection.open = true;
            return true;
        }
        else
        {
            newRoom.Position = new Vector2(0, 0);
            newRoom.rect.Position = new Vector2I(0, 0);
            return false;
        }
    }

    private bool CheckRoomCollisions(Room newRoom)
    {

        foreach (var room in allRooms)
        {
            if (room == newRoom || !Room.IsInstanceValid(room)) continue;
            if (newRoom.rect.Intersects(room.rect))
            {
                GD.Print("new:" + newRoom.rect + " old:" + room.rect);
                GD.PrintRich("[color=RED]FAILED");
                return false;
            }
        }

        foreach (var branch in allBranches)
        {
            foreach (var room in branch.rooms)
            {
                if (room == newRoom || !Room.IsInstanceValid(room)) continue;
                if (newRoom.rect.Intersects(room.rect))
                {
                    GD.Print("new:" + newRoom.rect + " old:" + room.rect);
                    GD.PrintRich("[color=RED]FAILED");
                    return false;
                }
            }
        }
        
        return true;
    }

    // shuffles the List of connection lists with more weight for horizontal stuff
    public void ShuffleRoomListWithHorizontalWeight(ref List<List<Connection>> connectionList)
    {
        for(int i = 0; i < 20; ++i)
        {
            connectionList.Shuffle();
                
            //GD.Print($"shuffle result: {connectionList.First().First().direction}");

            if ((connectionList.First().First().direction == Room.ConnectDirection.Up) ||
                (connectionList.First().First().direction == Room.ConnectDirection.Down)) { break; }
        }
    }

    private void GenerateMainBranch(List<Room> roomList)
    {
        GenerateBranch(roomList.First(), mainBranchRoomOrder, roomList);
    }

    private void GenerateSideBranches()
    {
        GD.PrintRich("[color=BLUE]BRANCH CREATED");
        var copyBranchRoomOrders = branchRoomOrders;
        for (int i = 0; i < numBranches; i++)
        {
            bool iterating = true;
            do
            {
                int randomNumber = GD.RandRange(0, allBranches.First().rooms.Count - 1); //gets the count of rooms in the main branch then selects a random index
                var chosenRoom = allBranches.First().rooms.ElementAt(randomNumber); //selects a random room in the main branch
                if (chosenRoom == allRooms.First()) continue;

                var randomBranchOrderNumber = GD.RandRange(0, copyBranchRoomOrders.Count - 1); //selects an available branch

                //GD.PrintRich($"[color=PURPLE] randomBranchOrderNumber: {randomBranchOrderNumber}   size:{copyBranchRoomOrders.Count}");
                var branchOrder = copyBranchRoomOrders.ElementAt(randomBranchOrderNumber);
                //GD.PrintRich($"[color=YELLOW]{branchOrder}");

                Branch branch = new Branch();
                branch.rooms.Add(chosenRoom);

                if (GenerateBranch(chosenRoom, branchOrder, branch.rooms))
                {
                    allBranches.Add(branch);
                    //GD.PrintRich("[color=GREEN]BRANCH CREATED");
                    copyBranchRoomOrders.Remove(branchOrder);
                    break;
                }
                else 
                {
                    //GD.PrintRich("[color=RED]GENERATED LEFT");
                    continue; 
                }
            } while(iterating);
        }
    }

	private void SpawnEnemies()
	{
        GD.Print("SpawnEnemies Gettin Called");

        foreach (var branch in allBranches)
        {
            do
            {
                for (int i = branch.rooms.Count - 1; i > 0; i--)
                {
                    int randomNum = GD.RandRange(1, 3);
                    if (randomNum == 3) continue;
                    SpawnEnemy(branch.rooms.ElementAt(i), branch);
                    if (branch.branchEnemyScore < 0) break;
                }
            } while (branch.branchEnemyScore > 0);
        }

        GD.Print("Fin");
	}

    private void SpawnEnemy(Room chosenRoom, Branch branch)
    {
        GD.Print("SpawnEnemy Gettin Called");
        var enemySpawnerLayer = chosenRoom.GetNode<Node2D>("Enemies");
        var enemySpawners = enemySpawnerLayer.GetChildren();
        //List<Node2D> spawners = new List<Node2D>(enemySpawners);
        enemySpawners.Shuffle();
        foreach (var spawner in enemySpawners)
        {
            if (spawner.GetChildren().Count != 0) continue;
            var randomEnemy = GetRandomEnemy();
            if (branch.branchEnemyScore - randomEnemy.EnemyScore >= 0)
            {
                spawner.AddChild(randomEnemy);
                branch.branchEnemyScore -= randomEnemy.EnemyScore;
                return;
            }
        }
    }

    private Enemy GetRandomEnemy()
    {
        int randomNumber = GD.RandRange(0, spawnableEnemies.Count - 1);
        var chosenEnemy = spawnableEnemies.ElementAt(randomNumber);
        return chosenEnemy.Instantiate<Enemy>();
    }

    private void ConfigureRoomScores()
    {
        SetBranchEnemyScores();
        SetBranchLootScores();
    }

    private void SetBranchEnemyScores()
    {
        foreach(var branch in allBranches)
        {
            int tempScore = 0;
            foreach(var room in branch.rooms)
            {
                if (Room.IsInstanceValid(room))
                {
                    if (room.enemyNode.GetChildCount() > 0) tempScore += 1;
                }
            }
            branch.branchEnemyScore = tempScore;
        }
    }

    private void SetBranchLootScores()
    {
        foreach (var branch in allBranches)
        {
            int tempScore = 0;
            foreach (var room in branch.rooms)
            {
                if (Room.IsInstanceValid(room))
                {
                    if (room.lootNode.GetChildCount() > 0) tempScore += 2;
                }
            }
            branch.branchLootScore = tempScore;
        }
    }

    private void SpawnLoot()
    {
        foreach (var branch in allBranches)
        {
            GD.Print("Start Branch");
            int branchAttempts = 0;

            do
            {
                for (int i = branch.rooms.Count - 1; i > 0; i--)
                {
                    var pickupType = GetRandomPickupType();
                    if (pickupType == Pickup.Type.Misc) continue;
                    var spawner = GetRandomLootSpawner(branch.rooms.ElementAt(i));
                    if (spawner != null)
                    {
                        PlacePickup(pickupType, spawner, branch);
                    }
                    if (branch.branchLootScore < 0) break;
                }
                branchAttempts++;
                if (branchAttempts == 100) break;
            } while (branch.branchLootScore > 0);
        }

        GD.Print("Fin With Loot");
    }

    private void PlacePickup(Pickup.Type pickupType, Node2D spawner, Branch branch)
    {
        switch (pickupType)
        {
            case Pickup.Type.Card:
                var cardType = GetRandomCardType();
                var listAllCards = GameCS.Instance.GetAllCards().Values.ToList();
                var allSpecifiedCards = listAllCards.Where(c => c.Type == cardType);
                var randomNum = GD.RandRange(0, allSpecifiedCards.Count() - 1);
                if (randomNum != -1 && (allSpecifiedCards.Count() != 0))
                {
                    var chosenCard = allSpecifiedCards.ElementAt(randomNum);
                    var cardPickupScene = GD.Load<PackedScene>("uid://cmr7obaxcatw4");
                    var cardPickup = cardPickupScene.Instantiate<Pickup>();
                    cardPickup.Card = chosenCard;
                    cardPickup.PickupType = pickupType;
                    spawner.AddChild(cardPickup);
                    branch.branchLootScore -= CardLootCost;
                }
                break;

            case Pickup.Type.Healing:
                var healScene = GD.Load<PackedScene>("uid://b0eji0dga2jjx");
                var healItem = healScene.Instantiate<Pickup>();
                SetRandomHealValue(healItem);
                spawner.AddChild(healItem);
                branch.branchLootScore -= HealLootCost;
                break;

            case Pickup.Type.Chip:
                var randChipValue = GD.RandRange(1, 25);
                Entity.PopChips(Entity.CreateChips(randChipValue), spawner);
                branch.branchLootScore -= ChipLootCost;
                break;
        }
    }

    private void SetRandomHealValue(Pickup healItem)
    {
        var randNum = GD.RandRange(1, 100);
        if (randNum <= 2)
        {
            healItem.HealthChange = 99999;
        }
        else
        {
            healItem.HealthChange = GameCS.Instance.MaxHealth / 5;
        }
    }

    private CardResource.CardType GetRandomCardType()
    {
        int randomNum = GD.RandRange(1, 100);
        if (randomNum <= 20)
        {
            return CardResource.CardType.DoubleSided;
        }
        else if (randomNum <= 50)
        {
            return CardResource.CardType.Passive;
        }
        else
        {
            return CardResource.CardType.Active;
        }
    }

    private Node2D GetRandomLootSpawner(Room room)
    {
        var lootSpawnerLayer = room.GetNode<Node2D>("Loot");
        var lootSpawners = lootSpawnerLayer.GetChildren();

        lootSpawners.Shuffle();
        foreach (var spawner in lootSpawners)
        {
            if (spawner.GetChildren().Count != 0) continue;
            return (Node2D)spawner;
        }

        return null;
    }

    private Pickup.Type GetRandomPickupType()
    {
        int randomNum = GD.RandRange(1, 100);
        if (randomNum <= CardChance)
        {
            return Pickup.Type.Card;
        }
        else if (randomNum <= HealChance)
        {
            return Pickup.Type.Healing;
        }
        else if (randomNum <= ChipChance)
        {
            return Pickup.Type.Chip;
        }
        else
        {
            return Pickup.Type.Misc;
        }
    }

    private void EraseConnection(Room room, Connection connection, Vector2I tileCoordinates)
    {
        room.decorLayer.EraseCell(connection.coordinatesLocal - tileCoordinates);
        room.decorLayer.EraseCell(connection.coordinatesLocal + tileCoordinates);
        room.decorLayer.EraseCell(connection.coordinatesLocal);
        room.connectionLayer.EraseCell(connection.coordinatesLocal);
        if (tileCoordinates.X == 0)
        {
            room.decorLayer.SetCell(connection.coordinatesLocal, 0, new Vector2I(4, 0));
        }
        else
        {
            room.decorLayer.SetCell(connection.coordinatesLocal, 0, new Vector2I(1, 1));
        }
    }

    /// <summary>
    /// This deletes all 'open' Connections in 'allUsedRooms'.
    /// </summary>
    private async Task DeleteAllOpenConnections()
    {
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        //int test = 0;
        GD.Print($"allUsedRooms.Count = {allBranches.Count}");
        foreach(var roomList in allBranches)
        {
            GD.Print($"roomList.Count = {roomList.rooms.Count}");
            foreach (var room in roomList.rooms)
            {
                //GD.Print($"DELETED CONNECTIONS IN ROOM{test}");
                //test++;
                foreach (var list in room.allConnections)
                {
                    foreach (var connection in list)
                    {
                        if (!Room.IsInstanceValid(connection.connectedRoom) && connection.open)
                        {
                            connection.open = false;
                        }

                        if (connection.open)
                        {
                            switch (connection.direction)
                            {
                                case Room.ConnectDirection.Left:
                                    EraseConnection(room, connection, new Vector2I(0, 1));
                                    break;

                                case Room.ConnectDirection.Right:
                                    EraseConnection(room, connection, new Vector2I(0, 1));
                                    break;

                                case Room.ConnectDirection.Up:
                                    EraseConnection(room, connection, new Vector2I(1, 0));
                                    break;

                                case Room.ConnectDirection.Down:
                                    EraseConnection(room, connection, new Vector2I(1, 0));
                                    break;
                            }
                        }
                    }
                }
            }
        }
    }


}
