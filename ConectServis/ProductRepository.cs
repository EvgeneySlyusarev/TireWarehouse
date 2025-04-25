using SQLite;
using TireWarehouse.SvcDB;

namespace TireWarehouse.ConectServis
{
    public class ProductRepository
    {
        private readonly SQLiteConnection _db;

        public ProductRepository()
        {
            // Используем путь из централизованного DB_Conect
            _db = new SQLiteConnection(DB_Conect.DataBasePath);
            _db.CreateTable<Product>();
        }

        // Получение всех продуктов
        public List<Product> GetAll()
        {
            return _db.Table<Product>().ToList();
        }

        // Добавление нового продукта
        public void AddProduct(Product product)
        {
            product.IsSynced = false; // При добавлении считаем, что он ещё не синхронизирован
            _db.Insert(product);
        }

        // Получение только не синхронизированных продуктов
        public List<Product> GetUnsyncedProducts()
        {
            return _db.Table<Product>().Where(p => !p.IsSynced).ToList();
        }

        // Пометка как синхронизированный
        public void MarkAsSynced(int id)
        {
            var product = _db.Find<Product>(id);
            if (product != null)
            {
                product.IsSynced = true;
                _db.Update(product);
            }
        }

        // Обновление существующего продукта
        public void UpdateProduct(Product product)
        {
            _db.Update(product);
        }

        // Удаление продукта
        public void DeleteProduct(int id)
        {
            var product = _db.Find<Product>(id);
            if (product != null)
            {
                _db.Delete(product);
            }
        }

        public bool ExistsBySerialNumber(string serialNumber)
        {
            return _db.Table<Product>().Any(p => p.SerialNumber == serialNumber);
        }

        // Получение по ID
        public Product? GetById(int id)
        {
            return _db.Find<Product>(id);
        }
    }
}
