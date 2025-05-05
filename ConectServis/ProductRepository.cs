using SQLite;
using System.Text;
using Newtonsoft.Json;
using TireWarehouse.DBTables;
using TireWarehouse.DBTables.DataTransferObject;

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
                    var (cloudUrl, publicId) = await UploadImageToCloudAsync(product.ImageTread);
                    product.ImageTread = cloudUrl;
                }

                // Добавляем продукт в локальную базу
                product.IsSynced = false;
                using var db = new SQLiteConnection(_dbPath);
                db.CreateTable<Product>();
                db.Insert(product);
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
                    var (cloudUrl, publicId) = await UploadImageToCloudAsync(product.ImageTread);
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

        private async Task<(string SecureUrl, string PublicId)> UploadImageToCloudAsync(string imagePath)
        {
            try
            {
                var cloudinaryService = new CloudinaryService();
                var result = await cloudinaryService.UploadImageAsync(imagePath);
                return (result.SecureUrl, result.PublicId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading image: {ex.Message}");
                return (string.Empty, string.Empty);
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
                var firebaseProduct = new ProductFirebaseDto
                {
                    TitleTires = product.TitleTires,
                    ModelTires = product.ModelTires,
                    WidthTires = product.WidthTires,
                    HeightTires = product.HeightTires,
                    DiametrTires = product.DiametrTires,
                    SerialNumber = product.SerialNumber,
                    DOT = product.DOT,
                    Description = product.Description,
                    UserId = product.UserId,
                    CompanyId = product.CompanyId,
                    ImageTread = product.ImageTread
                };

                using var client = new HttpClient();
                string firebaseUrl = "https://tirewarehouse-b5a7e-default-rtdb.europe-west1.firebasedatabase.app/products.json";
                string json = JsonConvert.SerializeObject(firebaseProduct);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(firebaseUrl, content);

                string result = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Firebase response: {result}");

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading product: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteProductFromServerAsync(string serialNumber)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    string baseUrl = "https://tirewarehouse-b5a7e-default-rtdb.europe-west1.firebasedatabase.app/products.json";
                    string query = $"orderBy=\"SerialNumber\"&equalTo=\"{serialNumber}\"";
                    var response = await client.GetAsync($"{baseUrl}?{query}");

                    if (!response.IsSuccessStatusCode) return false;

                    string json = await response.Content.ReadAsStringAsync();
                    if (json == "null") return true;

                    var dict = JsonConvert.DeserializeObject<Dictionary<string, Product>>(json);
                    if (dict == null) return false;

                    foreach (var key in dict.Keys)
                    {
                        var deleteUrl = $"https://tirewarehouse-b5a7e-default-rtdb.europe-west1.firebasedatabase.app/products/{key}.json";
                        var deleteResponse = await client.DeleteAsync(deleteUrl);
                        if (!deleteResponse.IsSuccessStatusCode)
                        {
                            Console.WriteLine($"Failed to delete product {serialNumber} with key {key}.");
                        }
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting product from Firebase: {ex.Message}");
                return false;
            }
        }
        public static async Task DeleteProductImagesFromCloudAsync(Product product)
        {
            if (product.CloudinaryIds == null || product.CloudinaryIds.Count == 0)
                return;

            var cloudinaryService = new CloudinaryService();

            foreach (var (key, publicId) in product.CloudinaryIds)
            {
                if (!string.IsNullOrWhiteSpace(publicId))
                {
                    try
                    {
                        bool success = await cloudinaryService.DeleteImageAsync(publicId);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error deleting image [{key}] from Cloudinary: {ex.Message}");
                    }
                }
            }
        }




    }
}
