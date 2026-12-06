using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace LLMTextGame.Services
{
    public class ConnectionManager
    {
        private SqliteConnection? _connection;

        public bool IsOpen => _connection != null;

        public string? CurrentPath => _connection?.DataSource;

        public void Open(string path)
        {
            Close();

            _connection = new SqliteConnection($"Data Source={path}");
            _connection.Open();
        }

        public void Close()
        {
            if (_connection == null)
                return;

            _connection.Close();
            _connection.Dispose();
            _connection = null;
        }

        public SqliteConnection Connection =>
            _connection ?? throw new InvalidOperationException("No campaign database is open.");
    }
}