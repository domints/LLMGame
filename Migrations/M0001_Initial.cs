using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace LLMTextGame.Migrations
{
    public class M0001_Initial : IMigration
    {
        public void Migrate(SqliteConnection connection)
        {
            using var createCampaignTblCmd = connection.CreateCommand();
            createCampaignTblCmd.CommandText = "CREATE TABLE Campaign (Name TEXT, StartDate INTEGER, LastSave INTEGER, MinutesPlayed INTEGER);";
            createCampaignTblCmd.ExecuteNonQuery();
            using var createPlayerTblCmd = connection.CreateCommand();
            createPlayerTblCmd.CommandText = "CREATE TABLE Player (Name TEXT, MaxHp INTEGER, CurrentHp INTEGER, Gold INTEGER, Level INTEGER, CurrentXp INTEGER, XpUntilNextLevel INTEGER, CurrentRoomX INTEGER, CurrentRoomY INTEGER, CurrentRoomZ INTEGER);";
            createPlayerTblCmd.ExecuteNonQuery();
        }
    }
}