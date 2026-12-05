using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LLMTextGame.LLMServices.Models
{
    public class GeneratedItem
    {
        public required string Name { get; set; }
        public required string Type { get; set; }
        public required string Description { get; set; }
        public required string ShortDescription { get; set; }
        public required string Effects { get; set; }
    }
}