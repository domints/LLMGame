using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using LLMTextGame.LLMServices.Models;
using LLMTextGame.Services;

namespace LLMTextGame.LLMServices
{
    public interface IRoomSummaryPersister
    {
        void Apply(int roomId, RoomSummaryResult result);
    }

    public class RoomSummaryPersister : IRoomSummaryPersister
    {
        private readonly ConnectionManager _connections;

        public RoomSummaryPersister(ConnectionManager connections)
        {
            _connections = connections;
        }

        public void Apply(int roomId, RoomSummaryResult result)
        {
            var conn = _connections.Connection;
            using var transaction = conn.BeginTransaction();

            conn.Execute("UPDATE Room SET CompactedContext = @summary WHERE Id = @roomId;",
                new { summary = result.Summary, roomId }, transaction);

            if (result.ConsumedEventIds.Count > 0)
                conn.Execute("UPDATE StoryEvent SET Consumed = 1 WHERE Id IN @ids;",
                    new { ids = result.ConsumedEventIds }, transaction);

            transaction.Commit();
        }
    }
}