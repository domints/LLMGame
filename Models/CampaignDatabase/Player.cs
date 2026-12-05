using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LLMTextGame.Models.CampaignDatabase
{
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
        public int LastProperRestHour { get; set; }
    }
}