using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using LLMTextGame.LLMServices.Models;
using LLMTextGame.Models.CampaignDatabase;
using LLMTextGame.Services;
using Microsoft.Extensions.AI;

namespace LLMTextGame.LLMServices
{
    public interface IRoomSummarizer
    {
        Task<RoomSummaryResult> SummarizeAsync(int roomId);
    }

    public class RoomSummarizer : IRoomSummarizer
    {
        private readonly IChatClient _chatClient;
        private readonly PromptManager _promptManager;
        private readonly ConnectionManager _connections;

        public RoomSummarizer(IChatClient chatClient, PromptManager promptManager, ConnectionManager connections)
        {
            _chatClient = chatClient;
            _promptManager = promptManager;
            _connections = connections;
        }

        public async Task<RoomSummaryResult> SummarizeAsync(int roomId)
        {
            var conn = _connections.Connection;

            var room = conn.QueryFirst<Room>("SELECT * FROM Room WHERE Id = @roomId;", new { roomId });

            var events = conn.Query<StoryEvent>(
                "SELECT * FROM StoryEvent WHERE RoomId = @roomId AND Consumed = 0 ORDER BY GameHour;",
                new { roomId }).ToList();

            if (events.Count == 0 && !string.IsNullOrWhiteSpace(room.CompactedContext))
                return new RoomSummaryResult { Summary = room.CompactedContext };

            var sb = new StringBuilder();
            sb.AppendLine($"Current compacted summary: {(string.IsNullOrWhiteSpace(room.CompactedContext) ? "(none)" : room.CompactedContext)}");
            sb.AppendLine($"Room story context: {room.StoryContext}");
            sb.AppendLine("Events since last summary:");
            foreach (var e in events)
                sb.AppendLine($"- [importance {e.Importance}, hour {e.GameHour}] {e.Content}");

            var messages = new List<ChatMessage>
            {
                new ChatMessage(ChatRole.System, _promptManager.RoomSummarizer),
                new ChatMessage(ChatRole.User, sb.ToString())
            };

            var response = await _chatClient.GetResponseAsync(messages);

            return new RoomSummaryResult
            {
                Summary = response.Text ?? string.Empty,
                ConsumedEventIds = events.Select(e => e.Id).ToList()
            };
        }
    }
}