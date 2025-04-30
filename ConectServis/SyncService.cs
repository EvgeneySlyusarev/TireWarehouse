
namespace TireWarehouse.ConectServis
{
    public class SyncService(ProgressBar progressBar)
    {
        private readonly ProductRepository _repository = new ProductRepository();
        private readonly FirebaseService _firebaseService = new();
        private static readonly HttpClient HttpClient = new();
        private ProgressBar ProgressBar = progressBar;

        public async Task SynchronizeLocalWithRemoteAsync()
        {
            if (!IsConnectedToInternet())
            {
                if (Application.Current?.MainPage != null)
                {
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    Application.Current.MainPage.DisplayAlert("Error", "No internet connection.", "OK"));
                }
                else
                {
                    Console.WriteLine("MainPage is null — UI not initialized yet.");
                }
            }

            var remoteProducts = await _firebaseService.GetAllProductsAsync();
            var localProducts = _repository.GetAll();

            var remoteIds = new HashSet<int>(remoteProducts.Select(p => p.Id));
            int totalSteps = remoteProducts.Count + _repository.GetUnsyncedProducts().Count;
            int completed = 0;

            // Сохраняем с Firebase → в локальную базу (если ещё нет)
            foreach (var remoteProduct in remoteProducts)
            {
                if (!string.IsNullOrEmpty(remoteProduct.SerialNumber) &&
                    !_repository.ExistsBySerialNumber(remoteProduct.SerialNumber))
                {
                   _ = _repository.AddProductAsync(remoteProduct);
                    _repository.MarkAsSynced(remoteProduct.Id);
                }

                completed++;
                UpdateProgressBar(completed, totalSteps);
            }

            // Отправляем локальные несинхронизированные записи → в Firebase
            var unsynced = _repository.GetUnsyncedProducts();
            foreach (var product in unsynced)
            {
                if (!remoteIds.Contains(product.Id))
                {
                    await _firebaseService.SaveProductAsync(product);
                }

                _repository.MarkAsSynced(product.Id);
                completed++;
                UpdateProgressBar(completed, totalSteps);
            }

            // Удаляем синхронизированные локальные записи
            var synced = _repository.GetAll().Where(p => p.IsSynced).ToList();
            foreach (var product in synced)
            {
                _repository.DeleteProduct(product.Id);
            }

            UpdateProgressBar(1, 1); // на 100%
            Console.WriteLine("Synchronization complete.");
        }

        private void UpdateProgressBar(int currentStep, int totalSteps)
        {
            if (ProgressBar == null || totalSteps == 0)
                return;

            double progress = (double)currentStep / totalSteps;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                ProgressBar.Progress = progress;
            });
        }

        private bool IsConnectedToInternet()
        {
            var current = Connectivity.NetworkAccess;
            return current == NetworkAccess.Internet;
        }

        public async Task SyncUnsyncedProductsAsync()
        {
            if (!IsConnectedToInternet())
                return;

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
