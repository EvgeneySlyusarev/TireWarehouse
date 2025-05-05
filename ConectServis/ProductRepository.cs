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
                var localProduct = GetById(productId);

                if (localProduct == null)
                {
                    Console.WriteLine($"Product with ID {productId} not found in the local database.");
                    return;
                }

                bool productExistsOnServer = await CheckProductExistsOnServerAsync(localProduct.SerialNumber);

                if (productExistsOnServer)
                {
                    MarkAsSynced(localProduct.Id);
                    Console.WriteLine($"Product with serial number {localProduct.SerialNumber} is already synced.");
                }
                else
                {
                    bool success = await UploadProductToServerAsync(localProduct);

                    if (success)
                    {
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

        private async Task<string> UploadImageToCloudAsync(string imagePath)
        {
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

        private async Task<bool> CheckProductExistsOnServerAsync(string serialNumber)
        {
            using (var client = new HttpClient())
            {
                string firebaseUrl = "https://tirewarehouse-b5a7e-default-rtdb.europe-west1.firebasedatabase.app/products.json";
                string query = $"orderBy=\"SerialNumber\"&equalTo=\"{serialNumber}\"";

                var response = await client.GetAsync($"{firebaseUrl}?{query}");
                if (!response.IsSuccessStatusCode)
                    return false;

                string result = await response.Content.ReadAsStringAsync();
                return result != "null" && result.Length > 2;
            }
        }

        private async Task<bool> UploadProductToServerAsync(Product product)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    string firebaseUrl = "https://tirewarehouse-b5a7e-default-rtdb.europe-west1.firebasedatabase.app/products.json";
                    string json = JsonConvert.SerializeObject(product);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(firebaseUrl, content);
                    return response.IsSuccessStatusCode;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading product: {ex.Message}");
                return false;
            }
        }


    }
}
