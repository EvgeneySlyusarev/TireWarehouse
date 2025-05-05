using System.Text;
using Newtonsoft.Json;
using TireWarehouse.DBTables;

namespace TireWarehouse.ConectServis
{
    public class FirebaseService
    {
        private readonly HttpClient _httpClient;
        private readonly string _firebaseUrl = "https://tirewarehouse-b5a7e-default-rtdb.europe-west1.firebasedatabase.app/products";


        public FirebaseService()
        {
            _httpClient = new HttpClient();
        }

        public async Task SaveProductAsync(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.SerialNumber))
                throw new ArgumentException("SerialNumber is required to save product.");

            string url = $"{_firebaseUrl}/{product.SerialNumber}.json";
            string json = JsonConvert.SerializeObject(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PutAsync(url, content);
            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to upload product {product.SerialNumber}: {error}");
            }
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            string url = $"{_firebaseUrl}.json";
            HttpResponseMessage response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to load products: {error}");
            }

            string json = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(json) || json == "null")
                return new List<Product>();

            var productsDict = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, Product>>(json);
            return productsDict?.Values.ToList() ?? new List<Product>();
        }

        public async Task DeleteAllProductsAsync()
        {
            string url = $"{_firebaseUrl}.json";
            HttpResponseMessage response = await _httpClient.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to delete all products: {error}");
            }
        }

        public async Task DeleteProductBySerialNumberAsync(string serialNumber)
        {
            if (string.IsNullOrWhiteSpace(serialNumber))
                throw new ArgumentException("SerialNumber is required to delete product.");

            string url = $"{_firebaseUrl}/{serialNumber}.json";
            HttpResponseMessage response = await _httpClient.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to delete product {serialNumber}: {error}");
            }
        }

        // Проверяем существует ли продукт с таким SerialNumber
        public async Task<bool> ProductExistsAsync(string serialNumber)
        {
            if (string.IsNullOrWhiteSpace(serialNumber))
                return false;

            string url = $"{_firebaseUrl}/{serialNumber}.json";
            HttpResponseMessage response = await _httpClient.GetAsync(url);
            return response.IsSuccessStatusCode && response.StatusCode != System.Net.HttpStatusCode.NotFound;
        }

        public static async Task DeleteProductAsync(string firebaseKey)
        {
            if (string.IsNullOrWhiteSpace(firebaseKey)) return;

            var firebaseUrl = $"https://tirewarehouse-b5a7e-default-rtdb.europe-west1.firebasedatabase.app/products/{firebaseKey}.json";
            using var client = new HttpClient();
            var response = await client.DeleteAsync(firebaseUrl);
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Firebase delete failed: {response.ReasonPhrase}");
        }

    }
}
