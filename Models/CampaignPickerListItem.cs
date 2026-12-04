using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LLMTextGame.Models
{
    public record CampaignPickerListItem(string Name, DateTime Started, int PlayTime, string FileName)
    {
        private string playTimeString { get; init; } = PlayTime > 72 * 60 ? $"{PlayTime / (24*60):0.0} days" : (PlayTime > 120 ? $"{PlayTime / 60:0.0} hours" : $"{PlayTime} minutes");
        public override string ToString()
        {
            return $"{Started:dd MMM yyyy HH:mm} - {Name} - {playTimeString}";
        }
    }
}