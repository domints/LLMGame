using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace LLMTextGame.Migrations
{
    public class M0002_WorldMemory : IMigration
    {
        private static readonly string[] Statements =
        {
            "ALTER TABLE Campaign ADD COLUMN StoryContext TEXT NOT NULL DEFAULT '';",
            "ALTER TABLE Campaign ADD COLUMN CurrentHour INTEGER NOT NULL DEFAULT 0;",
            "ALTER TABLE Room ADD COLUMN StoryContext TEXT NOT NULL DEFAULT '';",
            "ALTER TABLE Room ADD COLUMN Searched INTEGER NOT NULL DEFAULT 0;",
            "ALTER TABLE Player ADD COLUMN LastProperRestHour INTEGER NOT NULL DEFAULT 0;",
            "ALTER TABLE Chest ADD COLUMN Opened INTEGER NOT NULL DEFAULT 0;",
            "CREATE TABLE StoryEvent (Id INTEGER PRIMARY KEY, RoomId INTEGER, GameHour INTEGER NOT NULL, Content TEXT NOT NULL, Importance INTEGER NOT NULL DEFAULT 3, Consumed INTEGER NOT NULL DEFAULT 0);",
            "CREATE INDEX idx_storyevent_room ON StoryEvent (RoomId);",
            "CREATE TABLE RoomItem (RoomId INTEGER, ItemId INTEGER);",
            "CREATE INDEX idx_roomitem_room ON RoomItem (RoomId);",
            "CREATE INDEX idx_roomitem_item ON RoomItem (ItemId);",
            "CREATE TABLE Inventory (ItemId INTEGER NOT NULL, Quantity INTEGER NOT NULL DEFAULT 1);",
            "CREATE INDEX idx_inventory_item ON Inventory (ItemId);"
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