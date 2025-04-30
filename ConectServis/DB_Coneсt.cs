using SQLite;
using TireWarehouse.ConectServis.DBTables;

namespace TireWarehouse.ConectServis
{
    public static class DB_Conect
    {
        private static string databaseName = "DatabaseTires.db3";
        private static string databasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), databaseName);

        public static string DataBasePath
        {
            get { return databasePath; }
            set { databasePath = value; }
        }
        public static string DataBaseName
        {
            get { return databaseName; }
            set { databaseName = value; }
        }

        public static string GetDatabasePath()
        {
            PerformDatabaseInitialization(databasePath, () =>
            {
                CreateTableIfNotExists<Product>(databasePath);
                CreateTableIfNotExists<User>(databasePath);
            });

            return databasePath;
        }

        private static void CreateTableIfNotExists<T>(string databasePath) where T : new()
        {
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(databasePath))
                {
                    connection.CreateTable<T>();
                    Console.WriteLine($"Table '{typeof(T).Name}' created successfully.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating table: {ex.Message}");
            }
        }

        private static void PerformDatabaseInitialization(string databasePath, Action initializationAction)
        {
            try
            {
                if (!File.Exists(databasePath))
                {
                    using (SQLiteConnection connection = new SQLiteConnection(databasePath))
                    {
                        initializationAction?.Invoke();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating database or table: {ex.Message}");
            }
        }
    }
}




