using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LLMTextGame.Models.CampaignDatabase
{
    public class Campaign
    {
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime LastSave { get; set; }
        public int MinutesPlayed { get; set; }
    }
}