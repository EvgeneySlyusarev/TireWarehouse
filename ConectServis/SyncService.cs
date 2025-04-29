using TireWarehouse.SvcDB;

namespace TireWarehouse.ConectServis
{
    public class SyncService
    {
        private readonly ProductRepository _repository;
        private readonly FirebaseService _firebaseService = new();
        private static readonly HttpClient HttpClient = new HttpClient();
        private ProgressBar ProgressBar;

        public SyncService(ProgressBar progressBar)
        {
            ProgressBar = progressBar;
            _repository = new ProductRepository();
        }

        private List<Product> GetUnsyncedProducts()
        {
            return _repository.GetUnsyncedProducts();
        }

        private void MarkAsSynced(int productId)
        {
            _repository.MarkAsSynced(productId);
        }

        public async Task SynchronizeLocalWithRemoteAsync()
        {
            // Получаем все данные из Firebase
            var remoteProducts = await _firebaseService.GetAllProductsAsync();

            // Получаем все локальные записи
            var localProducts = _repository.GetAll();

            // Создаём словарь по ID из удалённой базы
            var remoteIds = new HashSet<int>(remoteProducts.Select(p => p.Id));

            // Добавляем в локальную базу только те записи, которых ещё нет
            foreach (var remoteProduct in remoteProducts)
            {
                if (!string.IsNullOrEmpty(remoteProduct.SerialNumber) && !_repository.ExistsBySerialNumber(remoteProduct.SerialNumber))
                {
                    _repository.AddProduct(remoteProduct);
                    _repository.MarkAsSynced(remoteProduct.Id);
                }
            }

            // Отправляем в Firebase те локальные записи, которых там нет
            var unsynced = _repository.GetUnsyncedProducts();
            foreach (var product in unsynced)
            {
                if (!remoteIds.Contains(product.Id))
                {
                    await _firebaseService.SaveProductAsync(product);
                }

                _repository.MarkAsSynced(product.Id);
            }

            // Очищаем локальную базу от синхронизированных записей
            var synced = _repository.GetAll().Where(p => p.IsSynced).ToList();
            foreach (var product in synced)
            {
                _repository.DeleteProduct(product.Id);
            }

            Console.WriteLine("Synchronization complete.");
        }


        public async Task SyncUnsyncedProductsAsync()
        {
            var products = _repository.GetUnsyncedProducts();

            foreach (var product in products)
            {
                try
                {
                    await _firebaseService.SaveProductAsync(product);
                    _repository.MarkAsSynced(product.Id);
                    Console.WriteLine($"Synced product ID {product.Id}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error syncing product {product.Id}: {ex.Message}");
                }
            }
        }
    }
}
