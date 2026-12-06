using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LLMTextGame.LLMServices.Models
{
    public class RoomSummaryResult
    {
        public required string Summary { get; set; }
        public List<int> ConsumedEventIds { get; set; } = new();
    }
}