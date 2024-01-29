using SQLite;

namespace TireWarehouse.DB_ConectServis
{
    public class DB_Conekt
    {
        public static string GetDatabasePath()
        {
            string databaseName = "DatabaseTires.db3";
            string databasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), databaseName);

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




