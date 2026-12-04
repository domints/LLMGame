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
        public Guid Id { get; set; }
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
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public RoomConnection[]? Connections { get; set; }
        public Chest[]? Chests { get; set; }
        public Enemy[]? Enemies { get; set; }
    }
}