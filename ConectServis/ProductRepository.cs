using SQLite;
using TireWarehouse.SvcDB;
using System.Linq;

namespace TireWarehouse.ConectServis
{
    public class ProductRepository
    {
        private readonly string _dbPath;

        public ProductRepository()
        {
            _dbPath = DB_Conect.DataBasePath;
        }

        // Метод для получения всех товаров
        public List<Product> GetAll()
        {
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                return db.Table<Product>().ToList();
            }
        }

        // Метод для добавления товара в базу
        public void AddProduct(Product product)
        {
            product.IsSynced = false;
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                db.Insert(product);
            }
        }

        // Метод для получения несинхронизированных товаров
        public List<Product> GetUnsyncedProducts()
        {
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                return db.Table<Product>().Where(p => !p.IsSynced).ToList();
            }
        }

        // Метод для пометки товара как синхронизированного
        public void MarkAsSynced(int id)
        {
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                var product = db.Find<Product>(id);
                if (product != null)
                {
                    product.IsSynced = true;
                    db.Update(product);
                }
            }
        }

        // Метод для обновления товара в базе
        public void UpdateProduct(Product product)
        {
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                db.Update(product);
            }
        }

        // Метод для удаления товара по ID
        public void DeleteProduct(int id)
        {
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                var product = db.Find<Product>(id);
                if (product != null)
                {
                    db.Delete(product);
                }
            }
        }

        // Проверка, существует ли товар с данным серийным номером
        public bool ExistsBySerialNumber(string serialNumber)
        {
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                return db.Table<Product>().Any(p => p.SerialNumber == serialNumber);
            }
        }

        // Получение товара по ID
        public Product? GetById(int id)
        {
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                return db.Find<Product>(id);
            }
        }

        // Получение товаров по размеру
        public List<Product> GetProductsBySize(string widthTires, string heightTires, string diametrTires)
        {
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                return db.Table<Product>()
                         .Where(p => p.WidthTires == widthTires && p.HeightTires == heightTires && p.DiametrTires == diametrTires)
                         .ToList();
            }
        }

        // Удаление всех товаров
        public void DeleteAllProducts()
        {
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                db.DeleteAll<Product>();
            }
        }
    }
}
