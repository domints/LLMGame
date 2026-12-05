using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LLMTextGame.LLMServices.Models
{
    public class CampaignInitData
    {
        public required string StoryContext { get; set; }
        public required List<GeneratedItem> InitialItems { get; set; }
    }
}