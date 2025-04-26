using SQLite;
using TireWarehouse.SvcDB;

namespace TireWarehouse.ConectServis
{
    public class ProductRepository
    {
        private readonly SQLiteConnection _db;

        public ProductRepository()
        {
            _db = new SQLiteConnection(DB_Conect.DataBasePath);
            _db.CreateTable<Product>();
        }

        public List<Product> GetAll()
        {
            return _db.Table<Product>().ToList();
        }

        public void AddProduct(Product product)
        {
            product.IsSynced = false;
            _db.Insert(product);
        }

        public List<Product> GetUnsyncedProducts()
        {
            return _db.Table<Product>().Where(p => !p.IsSynced).ToList();
        }

        public void MarkAsSynced(int id)
        {
            var product = _db.Find<Product>(id);
            if (product != null)
            {
                product.IsSynced = true;
                _db.Update(product);
            }
        }

        public void UpdateProduct(Product product)
        {
            _db.Update(product);
        }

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

        public Product? GetById(int id)
        {
            return _db.Find<Product>(id);
        }

        public List<Product> GetProductsBySize(string widthTires, string heightTires, string diametrTires)
        {
            return _db.Table<Product>()
                      .Where(p => p.WidthTires == widthTires && p.HeightTires == heightTires && p.DiametrTires == diametrTires)
                      .ToList();
        }

        public void DeleteAllProducts()
        {
            _db.DeleteAll<Product>();
        }
    }
}
