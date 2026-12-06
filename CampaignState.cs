using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LLMTextGame.Models.CampaignDatabase;

namespace LLMTextGame
{
    public class CampaignState
    {
        public Player? Player { get; set; }
        public Room[]? Rooms { get; set; }
        public List<InventoryEntry> Inventory { get; set; } = new();
    }

    public class InventoryEntry
    {
        public int ItemId { get; set; }
        public int Quantity { get; set; }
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
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ItemType Type { get; set; }
        public string ShortDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Effect { get; set; } = string.Empty;
    }

    public class Chest
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public Item[]? Items { get; set; }
        public int Gold { get; set; }
        public int Opened { get; set; }
    }

    public class Enemy
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Race { get; set; } = string.Empty;
        public int Hp { get; set; }
    }

    [Flags]
    public enum RoomConnection
    {
        North = 1,
        East = 2,
        South = 4,
        West = 8,
        Down = 16,
        Up = 32
    }

    public class Room
    {
        public int Id { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public RoomConnection Connections { get; set; }
        public Chest[]? Chests { get; set; }
        public Enemy[]? Enemies { get; set; }
        public Item[]? Items { get; set; }
        public string StoryContext { get; set; } = string.Empty;
        public string CompactedContext { get; set; } = string.Empty;
        public int Searched { get; set; }
    }
}