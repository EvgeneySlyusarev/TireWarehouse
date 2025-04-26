using System.Text;
using Newtonsoft.Json;
using TireWarehouse.SvcDB;
using System.Text.Json; // Для GetAllProductsAsync
using System.Net.Http.Json;

namespace TireWarehouse.ConectServis
{
    public class FirebaseService
    {
        private readonly HttpClient _httpClient;
        private readonly string _firebaseUrl = "https://tirewarehouse-b5a7e.firebaseio.com";

        public FirebaseService()
        {
            _httpClient = new HttpClient();
        }

        // Сохраняем продукт
        public async Task SaveProductAsync(Product product)
        {
            await EnsureProductsFolderExistsAsync();

            string json = JsonConvert.SerializeObject(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            string url = $"{_firebaseUrl}/products/{product.Id}.json";

            HttpResponseMessage response = await _httpClient.PutAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to upload: {error}");
            }
        }

        // Получаем все продукты
        public async Task<List<Product>> GetAllProductsAsync()
        {
            string url = $"{_firebaseUrl}/products.json";

            HttpResponseMessage response = await _httpClient.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                // Если папка отсутствует, вернём пустой список
                return new List<Product>();
            }

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to load products: {error}");
            }

            string json = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrEmpty(json) || json == "null")
                return new List<Product>();

            var productsDictionary = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, Product>>(json);

            return productsDictionary?.Values.ToList() ?? new List<Product>();
        }

        // Удаляем все продукты
        public async Task DeleteAllProductsAsync()
        {
            string url = $"{_firebaseUrl}/products.json";

            HttpResponseMessage response = await _httpClient.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to delete products: {error}");
            }
        }

        // Проверить существует ли папка "products"
        private async Task<bool> ProductsFolderExistsAsync()
        {
            string url = $"{_firebaseUrl}/products.json";

            HttpResponseMessage response = await _httpClient.GetAsync(url);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return false;

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to check products folder: {error}");
            }

            return true;
        }

        // Создать папку "products" если её нет
        private async Task EnsureProductsFolderExistsAsync()
        {
            bool exists = await ProductsFolderExistsAsync();

            if (!exists)
            {
                // Просто создаём пустой объект products
                string url = $"{_firebaseUrl}/products.json";
                var content = new StringContent("{}", Encoding.UTF8, "application/json");
                HttpResponseMessage response = await _httpClient.PutAsync(url, content);

                if (!response.IsSuccessStatusCode)
                {
                    string error = await response.Content.ReadAsStringAsync();
                    throw new Exception($"Failed to create products folder: {error}");
                }
            }
        }
    }
}
