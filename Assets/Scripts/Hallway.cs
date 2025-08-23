using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class Hallway
{
    Vector2Int startPosition;
    Vector2Int endPosition;

    Room startRoom;
    Room endRoom;

    public Room StartRoom
    {
        get { return startRoom; }
        set { startRoom = value; }
    }

    public Room EndRoom
    {
        get { return endRoom; }
        set { endRoom = value; }
    }

    public Vector2Int StartPositionAbsolute
    {
        get { return startRoom.Area.position + startPosition; }
    }

    public Vector2Int EndPositionAbsolute
    {
        get { return endRoom.Area.position + endPosition; }
    }

    public Hallway(Vector2Int startPosition, Room startRoom = null)
    {
        this.startPosition = startPosition;
        this.startRoom = startRoom;
    }

}
