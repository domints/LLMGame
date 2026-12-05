using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LLMTextGame.Models.CampaignDatabase
{
    public class StoryEvent
    {
        public int Id { get; set; }
        public int? RoomId { get; set; }
        public int GameHour { get; set; }
        public string Content { get; set; } = string.Empty;
        public int Importance { get; set; } = 3;
        public int Consumed { get; set; }
    }
}