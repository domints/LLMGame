using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LLMTextGame.LLMServices
{
    public class PromptManager
    {
        private Dictionary<string, string> _prompts = new Dictionary<string, string>();

        public string RoomGenerator => _prompts.GetValueOrDefault("room_generator", string.Empty);
        public string CampaignInitializer => _prompts.GetValueOrDefault("campaign_init", string.Empty);
        public string RoomSummarizer => _prompts.GetValueOrDefault("room_summarizer", string.Empty);

        public PromptManager()
        {
            string basePath = Path.Combine(AppContext.BaseDirectory, "Prompts");
            var promptFiles = Directory.EnumerateFiles(basePath, "*.txt");
            foreach (var file in promptFiles)
            {
                var promptName = Path.GetFileNameWithoutExtension(file);
                var promptText = File.ReadAllText(file);
                _prompts.Add(promptName, promptText);
            }
        }
    }
}