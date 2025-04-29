using System.Text;
using Newtonsoft.Json;
using TireWarehouse.SvcDB;

namespace TireWarehouse.ConectServis
{
    public class FirebaseService
    {
        private readonly HttpClient _httpClient;
        private readonly string _firebaseUrl = "https://tirewarehouse-b5a7e.firebaseio.com/products";

        public FirebaseService()
        {
            _httpClient = new HttpClient();
        }

        // Сохраняем или обновляем продукт по ID
        public async Task SaveProductAsync(Product product)
        {
            string url = $"{_firebaseUrl}/{product.Id}.json";
            string json = JsonConvert.SerializeObject(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PutAsync(url, content);
            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to upload product ID {product.Id}: {error}");
            }
        }

        // Получаем все продукты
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

        // Удаляем все продукты
        public async Task DeleteAllProductsAsync()
        {
            string url = $"{_firebaseUrl}.json";

            HttpResponseMessage response = await _httpClient.DeleteAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to delete products: {error}");
            }
        }

        // Удалить конкретный продукт по ID
        public async Task DeleteProductByIdAsync(int productId)
        {
            string url = $"{_firebaseUrl}/{productId}.json";

            HttpResponseMessage response = await _httpClient.DeleteAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to delete product {productId}: {error}");
            }
        }

        // Проверка существует ли продукт с данным ID
        public async Task<bool> ProductExistsAsync(int productId)
        {
            string url = $"{_firebaseUrl}/{productId}.json";
            HttpResponseMessage response = await _httpClient.GetAsync(url);
            return response.IsSuccessStatusCode && response.StatusCode != System.Net.HttpStatusCode.NotFound;
        }
    }
}
