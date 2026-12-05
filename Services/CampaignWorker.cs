using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using LLMTextGame.Models.CampaignDatabase;
using Microsoft.Data.Sqlite;

namespace LLMTextGame.Services
{
    public static class CampaignWorker
    {
        public static string NewCampaign(string campaignName, string playerName)
        {
            Directory.CreateDirectory(Consts.SaveDir);

            var fileName = campaignName.ToFileName();
            var savePath = Path.Join(Consts.SaveDir, $"{fileName}.db");

            DatabaseInitializer.NewDatabase(savePath);

            using var connection = new SqliteConnection($"Data Source={savePath}");
            connection.Open();

            var campaign = new Campaign
            {
                Name = campaignName,
                StartDate = DateTime.Now,
                LastSave = DateTime.Now
            };

            connection.Execute("INSERT INTO Campaign (Name, StartDate, LastSave, MinutesPlayed) VALUES (@Name, @StartDate, @LastSave, @MinutesPlayed);", campaign);

            var player = new Player
            {
                Name = playerName,
                MaxHp = 10,
                CurrentHp = 10,
                XpUntilNextLevel = 20
            };

            connection.Execute("INSERT INTO Player (Name, MaxHp, CurrentHp, Gold, Level, CurrentXp, XpUntilNextLevel, CurrentRoomX, CurrentRoomY, CurrentRoomZ) VALUES (@Name, @MaxHp, @CurrentHp, @Gold, @Level, @CurrentXp, @XpUntilNextLevel, @CurrentRoomX, @CurrentRoomY, @CurrentRoomZ);", player);

            connection.Close();
            return savePath;
        }
    }
}