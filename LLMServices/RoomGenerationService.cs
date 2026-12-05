using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LLMTextGame.LLMServices.Models;
using Microsoft.Extensions.AI;

namespace LLMTextGame.LLMServices
{
    public interface IRoomGenerationService
    {
        Task<Room> GenerateRoom(int x, int y, int z);
    }

    public class RoomGenerationService : IRoomGenerationService
    {
        private readonly IChatClient _chatClient;
        private readonly PromptManager _promptManager;
        public RoomGenerationService(IChatClient chatClient, PromptManager promptManager)
        {
            _promptManager = promptManager;
            _chatClient = chatClient;
        }

        public async Task<Room> GenerateRoom(int x, int y, int z)
        {
            var messages = new List<ChatMessage>
            {
                new ChatMessage(ChatRole.System, _promptManager.RoomGenerator),
                new ChatMessage(ChatRole.User, $"You need to include at least one connection")
            };

            var options = new ChatOptions
            {
                ResponseFormat = ChatResponseFormat.ForJsonSchema<GeneratedRoom>()
            };

            var response = await _chatClient.GetResponseAsync(messages, options);


            return new Room();
        }
    }
}