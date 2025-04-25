using System.Text;
using Newtonsoft.Json;
using TireWarehouse.SvcDB;

namespace TireWarehouse.ConectServis
{
    public class FirebaseService
    {
        private readonly HttpClient _httpClient;
        // URL проекта из google-services.json
        private readonly string _firebaseUrl = "https://tirewarehouse-b5a7e.firebaseio.com";

        public FirebaseService()
        {
            _httpClient = new HttpClient();
        }

        public async Task SaveProductAsync(Product product)
        {
            // Сериализация объекта Product в JSON
            string json = JsonConvert.SerializeObject(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Путь в Firebase: products/<product.Id>.json
            string url = $"{_firebaseUrl}/products/{product.Id}.json";

            // Отправка PUT-запроса (создание/обновление записи)
            HttpResponseMessage response = await _httpClient.PutAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to upload: {error}");
            }
        }
    }
}
