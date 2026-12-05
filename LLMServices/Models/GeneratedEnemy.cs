using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LLMTextGame.LLMServices.Models
{
    public class GeneratedEnemy
    {
        public required string Name { get; set; }
        public required string Race { get; set; }
        public int Hp { get; set; }
    }
}