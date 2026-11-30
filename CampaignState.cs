using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LLMTextGame
{
    public class CampaignState
    {
        public Player? Player { get; set; }
        public Room[]? Rooms { get; set; }
    }

    public class Player
    {
        public string Name { get; set; } = string.Empty;
        public int MaxHp { get; set; }
        public int CurrentHp { get; set; }
        public int Gold { get; set; }
        public int Level { get; set; } = 1;
        public int CurrentXp { get; set; }
        public int XpUntilNextLevel { get; set; }
        public int CurrentRoomX { get; set; }
        public int CurrentRoomY { get; set; }
        public int CurrentRoomZ { get; set; }
    }

    public enum ItemType
    {
        Weapon,
        Shield,
        Armor,
        Potion
    }

    public class Item
    {
        public string Name { get; set; } = string.Empty;
        public ItemType Type { get; set; }
        public string ShortDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Effect { get; set; } = string.Empty;
    }

    public class Chest
    {
        public string Description { get; set; } = string.Empty;
        public Item[]? Items { get; set; }
        public int Gold { get; set; }
    }

    public class Enemy
    {
        public string Name { get; set; } = string.Empty;
        public string Race { get; set; } = string.Empty;
        public int Hp { get; set; }
    }

    public enum RoomConnection
    {
        North,
        East,
        South,
        West,
        Down,
        Up
    }

    public class Room
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public RoomConnection[]? Connections { get; set; }
        public Chest[]? Chests { get; set; }
        public Enemy[]? Enemies { get; set; }
    }
}