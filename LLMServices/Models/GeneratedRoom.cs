using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LLMTextGame.LLMServices.Models
{
    public class GeneratedRoom
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required string StoryContext { get; set; }
        public required List<string> Connections { get; set; }

        public List<GeneratedItem>? Items { get; set; }
        public List<GeneratedEnemy>? Enemies { get; set; }
    }
}