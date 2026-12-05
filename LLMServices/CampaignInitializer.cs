using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using LLMTextGame.LLMServices.Models;
using Microsoft.Extensions.AI;

namespace LLMTextGame.LLMServices
{
    interface ICampaignInitializer
    {
        Task<CampaignInitData> GenerateCampaign(string campaignName, string playerName);
    }

    public class CampaignInitializer : ICampaignInitializer
    {
        private readonly IChatClient _chatClient;
        private readonly PromptManager _promptManager;

        public CampaignInitializer(IChatClient chatClient, PromptManager promptManager)
        {
            _chatClient = chatClient;
            _promptManager = promptManager;
        }

        public async Task<CampaignInitData> GenerateCampaign(string campaignName, string playerName)
        {
            var messages = new List<ChatMessage>
            {
                new ChatMessage(ChatRole.System, _promptManager.CampaignInitializer),
                new ChatMessage(ChatRole.User, $"Campaign name is: {campaignName}. Player name is {playerName}.")
            };

            var options = new ChatOptions
            {
                ResponseFormat = ChatResponseFormat.ForJsonSchema<CampaignInitData>()
            };

            var response = await _chatClient.GetResponseAsync(messages, options);

            var campaignData = response.Text.Deserialize<CampaignInitData>();
            if (campaignData == null)
                throw new InvalidDataException();
            return campaignData;
        }
    }
}