using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace LLMTextGame.Migrations
{
    public class M0001_Initial : IMigration
    {
        private static readonly string[] Statements =
        {
            "CREATE TABLE Campaign (Name TEXT, StartDate INTEGER, LastSave INTEGER, MinutesPlayed INTEGER);",
            "CREATE TABLE Player (Name TEXT, MaxHp INTEGER, CurrentHp INTEGER, Gold INTEGER, Level INTEGER, CurrentXp INTEGER, XpUntilNextLevel INTEGER, CurrentRoomX INTEGER, CurrentRoomY INTEGER, CurrentRoomZ INTEGER);",
            "CREATE TABLE Room (Id INTEGER PRIMARY KEY, X INTEGER, Y INTEGER, Z INTEGER, Title TEXT, Description TEXT, Connections INTEGER);",
            "CREATE TABLE Chest (Id INTEGER PRIMARY KEY, RoomId INTEGER, Description TEXT, Gold INTEGER);",
            "CREATE TABLE Item (Id INTEGER PRIMARY KEY, Name TEXT, Type INTEGER, ShortDescription TEXT, Description TEXT, Effect TEXT);",
            "CREATE TABLE ChestItem (ChestId INTEGER, ItemId INTEGER);",
            "CREATE TABLE Enemy (Id INTEGER PRIMARY KEY, RoomId INTEGER, Name TEXT, Race TEXT, Hp INTEGER);",
            "CREATE UNIQUE INDEX idx_room_coords ON Room (X, Y, Z);",
            "CREATE INDEX idx_chest_room ON Chest (RoomId);",
            "CREATE INDEX idx_enemy_room ON Enemy (RoomId);",
            "CREATE INDEX idx_chestitem_chest ON ChestItem (ChestId);",
            "CREATE INDEX idx_chestitem_item ON ChestItem (ItemId);"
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