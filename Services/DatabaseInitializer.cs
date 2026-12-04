using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LLMTextGame.Migrations;
using Microsoft.Data.Sqlite;

namespace LLMTextGame.Services
{
    public static class DatabaseInitializer
    {
        public static void NewDatabase(string path)
        {
            var type = typeof(IMigration);
            var migrationTypes = typeof(IMigration).Assembly.GetTypes().Where(p => type.IsAssignableFrom(p) && p != type);
            using var connection = new SqliteConnection($"Data Source={path}");
            connection.Open();
            var migrationTableCmd = connection.CreateCommand();
            migrationTableCmd.CommandText = "CREATE TABLE IF NOT EXISTS _Migrations (name TEXT, timestamp INTEGER);";
            migrationTableCmd.ExecuteNonQuery();

            ApplyMigrations(migrationTypes.OrderBy(t => t.Name), connection);

            connection.Close();
        }

        private static void InsertMigrationEntry(string name, SqliteConnection connection)
        {
            var migrationEntryCmd = connection.CreateCommand();
            migrationEntryCmd.CommandText = "INSERT INTO _Migrations VALUES ($name, $timestamp);";
            migrationEntryCmd.Parameters.AddWithValue("$name", name).DbType = System.Data.DbType.String;
            migrationEntryCmd.Parameters.AddWithValue("$timestamp", DateTimeOffset.UtcNow.ToUnixTimeSeconds()).DbType = System.Data.DbType.Int64;
            migrationEntryCmd.ExecuteNonQuery();
        }

        public static void EnsureUpdated(string path)
        {
            var type = typeof(IMigration);
            var migrationTypes = typeof(IMigration).Assembly.GetTypes().Where(p => type.IsAssignableFrom(p) && p != type).ToDictionary(mt => mt.Name);
            using var connection = new SqliteConnection($"Data Source={path}");
            connection.Open();

            var createMigrationTableCmd = connection.CreateCommand();
            createMigrationTableCmd.CommandText = "CREATE TABLE IF NOT EXISTS _Migrations (name TEXT, timestamp INTEGER);";
            createMigrationTableCmd.ExecuteNonQuery();

            var listMigrationsCmd = connection.CreateCommand();
            listMigrationsCmd.CommandText = "SELECT name FROM _Migrations;";
            using var reader = listMigrationsCmd.ExecuteReader();
            while (reader.Read())
            {
                var appliedName = reader.GetString(0);
                if (migrationTypes.ContainsKey(appliedName))
                    migrationTypes.Remove(appliedName);
            }

            ApplyMigrations(migrationTypes.Values.OrderBy(t => t.Name), connection);

            connection.Close();
        }

        private static void ApplyMigrations(IEnumerable<Type> migrations, SqliteConnection connection)
        {
            foreach (var mt in migrations)
            {
                var migration = Activator.CreateInstance(mt) as IMigration;
                if (migration == null)
                    throw new Exception("Something's very wrong.");

                migration.Migrate(connection);
                InsertMigrationEntry(mt.Name, connection);
            }
        }
    }
}