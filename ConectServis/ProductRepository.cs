using SQLite;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using TireWarehouse.ConectServis.DBTables;

namespace TireWarehouse.ConectServis
{
    public class ProductRepository
    {
        private readonly string _dbPath;

        public ProductRepository()
        {
            _dbPath = DB_Conect.DataBasePath;
        }

        public List<Product> GetAll()
        {
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                return db.Table<Product>().ToList();
            }
        }

        public async Task AddProductAsync(Product product)
        {
            try
            {
                if (!string.IsNullOrEmpty(product.ImageTread))
                {
                    string cloudUrl = await UploadImageToCloudAsync(product.ImageTread);
                    product.ImageTread = cloudUrl;
                }

                // Добавляем продукт в локальную базу
                product.IsSynced = false;
                using (var db = new SQLiteConnection(_dbPath))
                {
                    db.CreateTable<Product>();
                    db.Insert(product);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding product: {ex.Message}");
            }
        }

        public List<Product> GetUnsyncedProducts()
        {
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                return db.Table<Product>().Where(p => !p.IsSynced).ToList();
            }
        }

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

        public async Task UpdateProductAsync(Product product)
        {
            try
            {
                if (!string.IsNullOrEmpty(product.ImageTread))
                {
                    string cloudUrl = await UploadImageToCloudAsync(product.ImageTread);
                    product.ImageTread = cloudUrl;
                }

                using (var db = new SQLiteConnection(_dbPath))
                {
                    db.CreateTable<Product>();
                    db.Update(product);
                }

                MarkAsSynced(product.Id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating product: {ex.Message}");
            }
        }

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

        public bool ExistsBySerialNumber(string serialNumber)
        {
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                return db.Table<Product>().Any(p => p.SerialNumber == serialNumber);
            }
        }

        public Product? GetById(int id)
        {
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                return db.Find<Product>(id);
            }
        }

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

        public void DeleteAllProducts()
        {
            using (var db = new SQLiteConnection(_dbPath))
            {
                db.CreateTable<Product>();
                db.DeleteAll<Product>();
            }
        }

        public async Task SyncProductWithServer(int productId)
        {
            try
            {
                // 1. Получаем локальный продукт по ID
                var localProduct = GetById(productId);

                if (localProduct == null)
                {
                    Console.WriteLine($"Product with ID {productId} not found in the local database.");
                    return;
                }

                // 2. Проверяем наличие этого продукта на сервере (по серийному номеру)
                bool productExistsOnServer = await CheckProductExistsOnServerAsync(localProduct.SerialNumber);

                if (productExistsOnServer)
                {
                    // 3. Продукт найден на сервере, помечаем его как синхронизированный
                    MarkAsSynced(localProduct.Id);
                    Console.WriteLine($"Product with serial number {localProduct.SerialNumber} is already synced.");
                }
                else
                {
                    // 4. Продукт не найден на сервере, добавляем его в удаленную базу
                    bool success = await UploadProductToServerAsync(localProduct);

                    if (success)
                    {
                        // Если продукт успешно добавлен на сервер, помечаем его как синхронизированный
                        MarkAsSynced(localProduct.Id);
                        Console.WriteLine($"Successfully added product with serial number {localProduct.SerialNumber} to the server.");
                    }
                    else
                    {
                        Console.WriteLine($"Failed to add product with serial number {localProduct.SerialNumber} to the server.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during product sync: {ex.Message}");
            }
        }

        private async Task<bool> CheckProductExistsOnServerAsync(string serialNumber)
        {
            // Здесь нужно сделать запрос к серверу для проверки существования продукта по серийному номеру
            // Например, можно выполнить HTTP GET запрос, который возвращает true или false в зависимости от наличия продукта на сервере
            return await Task.FromResult(false);  // Просто для примера, всегда возвращаем false
        }

        private async Task<bool> UploadProductToServerAsync(Product product)
        {
            // Загружаем продукт на сервер
            // Здесь можно реализовать логику для отправки данных о продукте на сервер (например, через POST запрос)
            return await Task.FromResult(true);  // Просто для примера, всегда возвращаем true
        }

        // Загрузка изображения в облако
        private async Task<string> UploadImageToCloudAsync(string imagePath)
        {
            // Здесь ты можешь использовать Cloudinary или другую службу
            try
            {
                var cloudinaryService = new CloudinaryService();
                string cloudUrl = await cloudinaryService.UploadImageAsync(imagePath);
                return cloudUrl;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading image: {ex.Message}");
                return string.Empty;
            }
        }
    }
}
