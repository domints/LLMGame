using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace LLMTextGame.Migrations
{
    public interface IMigration
    {
        public void Migrate(SqliteConnection connection);
    }
}