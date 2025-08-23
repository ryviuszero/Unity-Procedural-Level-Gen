using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level
{
    int width;
    int height;

    List<Room> rooms;
    List<Hallway> hallways;

    public Level(int width, int height)
    {
        this.width = width;
        this.height = height;

        rooms = new List<Room>();
        hallways = new List<Hallway>();
    }
}
