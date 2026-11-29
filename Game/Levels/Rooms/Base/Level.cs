using Godot;
using Godot.Collections;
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

    /// <summary>
    /// This is the order the rooms appear on the main branch.
    /// </summary>
    [Export]
    public RoomTypeArray roomOrder = new RoomTypeArray();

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

    public List<Room> allUsedRooms = new List<Room>(); //make export so we can just set the startroom from the gate 

    public int enemyScore { get; set; }
    public int lootScore { get; set; }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
        var room1 = GetNode<Room>("Room1");
        room1.goingTo = Room.ConnectDirection.Right;
        allUsedRooms.Add(room1);
        Generate();
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void Generate()
	{
        GenerateMainBranch();
        DeleteAllOpenConnections();
    }

    public void GenerateMainBranch()
    {
        foreach (var room in roomOrder)
        {
            bool roomChosenSuccesfully = false;
            do
            {
                Room oldRoom = allUsedRooms.ElementAt(allUsedRooms.Count - 1);
                var prevRoomConnectionList = GetPreviousRoomConnections(oldRoom);

                //GD.Print();
                //GD.Print($"old room: {oldRoom.SceneFilePath}");
                //
                //GD.Print($"list size: {prevRoomConnectionList.Count}");

                ShuffleRoomListWithHorizontalWeight(ref prevRoomConnectionList);
                foreach (var list in prevRoomConnectionList)
                {
                    ConnectDirection direction = default;
                    if (list.Count > 0)
                    {
                        direction = list.First().direction;
                    }
                    else { continue; }
                    
                    // set oldRoom.goingTo with a switch

                    oldRoom.goingTo = direction;
                    
                    //oldRoom.goingTo = ConnectDirection.Right; //TESTING
                    //GD.Print($"attempting to go: {oldRoom.goingTo}");
                    //GD.Print($"attempting to go: {oldRoom.connectionsRight.First().coordinatesWorld}");

                    foreach (var oldRoomConnection in list)
                    {
                        if (!oldRoomConnection.open)
                        {
                            // choose random room 
                            var roomArray = AvailableRooms[room];

                            int randomNumber = GD.RandRange(0, roomArray.Count - 1); ;
                            //GD.Print(randomNumber); //for testing if the randomValue is in range

                            var chosenRoom = roomArray.ElementAt(randomNumber);

                            Room createdRoom = chosenRoom.Instantiate<Room>();
                            AddChild(createdRoom);
                            allUsedRooms.Add(createdRoom);

                            GD.Print($"created room attempt: {createdRoom.SceneFilePath}");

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
                                    roomChosenSuccesfully = true;
                                    break;
                                }
                            }

                            if (!roomChosenSuccesfully)
                            {
                                allUsedRooms.Remove(createdRoom);
                                createdRoom.QueueFree();
                            }
                        }
                        if (roomChosenSuccesfully) { break; }
                    }
                    if (roomChosenSuccesfully) { break; }
                }

                if (roomChosenSuccesfully) 
                {
                    GD.Print("Room created");
                    GD.Print();
                    break;
                }
                else
                {
                    var previousRoom = allUsedRooms.Last();
                    allUsedRooms.Remove(previousRoom);
                    previousRoom.QueueFree();
                }
            } while (roomChosenSuccesfully == false);
        }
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

        //GD.Print("old room connection direction" + oldRoomConnection.direction);
        //GD.Print("old room connection coordinatesWorld" + oldRoomConnection.coordinatesWorld);
        //GD.Print("old room position" + oldRoom.Position);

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
        foreach(var room in allUsedRooms)
        {
            if (room == newRoom) continue;
            if (newRoom.rect.Intersects(room.rect))
            {
                GD.Print("new:" + newRoom.rect + " old:" + room.rect);
                GD.PrintRich("[color=RED]FAILED");
                return false;
            }
        }

        return true;
    }

    // shuffles the List of connection lists with more weight for horizontal stuff
    public void ShuffleRoomListWithHorizontalWeight(ref List<List<Connection>> connectionList)
    {
        for(int i = 0; i < 2; ++i)
        {
            connectionList.Shuffle();
                
            GD.Print($"shuffle result: {connectionList.First().First().direction}");

            if ((connectionList.First().First().direction == Room.ConnectDirection.Left) ||
                (connectionList.First().First().direction == Room.ConnectDirection.Right)) { break; }
        }
    }

    public void GenerateSideBranches()
    {

    }

    public void Populate()
    {

    }

	private void SpawnEnemies()
	{

	}

    private void SpawnLoot()
    {

    }

    private void EraseConnection(Room room, Connection connection, Vector2I tileCoordinates)
    {
        GD.Print("HEREEEREERERE" + room.decorLayer.GetCellTileData(connection.coordinatesLocal));
        room.decorLayer.EraseCell(connection.coordinatesLocal - tileCoordinates);
        room.decorLayer.EraseCell(connection.coordinatesLocal + tileCoordinates);
        room.decorLayer.EraseCell(connection.coordinatesLocal);
        room.connectionLayer.EraseCell(connection.coordinatesLocal);
    }

    // TODO: finish this
    /// <summary>
    /// This deletes all 'open' Connections in 'allUsedRooms'.
    /// </summary>
    private void DeleteAllOpenConnections()
    {
        foreach(var room in allUsedRooms)
        {
            foreach (var list in room.allConnections)
            {
                foreach (var connection in list)
                {
                    //if (connection.open) //delete connection method that figures out which connection it is
                    GD.Print(connection.open);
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
