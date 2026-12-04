using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LLMTextGame
{
    public class AppState
    {
        public CampaignState? Campaign { get; set; }

        public Type? NextWindow { get; set; }
    }
}