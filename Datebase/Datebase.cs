using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;

namespace Start.Datebase
{
    public static class Database
    {
        public static SQLiteConnection GetConnection()
        {
            string dbPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\start.db"));
            return new SQLiteConnection($"Data Source={dbPath};Version=3;");
        }
    }
}