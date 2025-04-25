using TireWarehouse.SvcDB;

namespace TireWarehouse.ConectServis
{
    public class SyncService
    {
        private readonly ProductRepository _repository = new();
        private readonly FirebaseService _firebaseService = new();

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
