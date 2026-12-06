using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace LLMTextGame.Migrations
{
    public class M0003_CompactedContext : IMigration
    {
        private static readonly string[] Statements =
        {
            "ALTER TABLE Room ADD COLUMN CompactedContext TEXT NOT NULL DEFAULT '';"
        };

        public void Migrate(SqliteConnection connection)
        {
            foreach (var statement in Statements)
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = statement;
                cmd.ExecuteNonQuery();
            }
        }
    }
}