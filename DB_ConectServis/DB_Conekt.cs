using SQLite;
using TireWarehouse;


namespace DB_ConectServis
{
    public class DB_Conekt
    {
        public DB_Conekt()
        {
            bool databaseExists = File.Exists(GetDatabasePath());
            if (!databaseExists)
            {
                using var db = GetConnection();
                _ = db.CreateTable<Product>();
            }
        }

        public static string GetDatabasePath()
        {
            string databaseName = "DatabaseTires.db3";
            string databasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), databaseName);
            return databasePath;
        }

        public static SQLiteConnection GetConnection()
        {
            string databasePath = GetDatabasePath();
            var connection = new SQLiteConnection(databasePath);
            return connection;
        }
    }
}

