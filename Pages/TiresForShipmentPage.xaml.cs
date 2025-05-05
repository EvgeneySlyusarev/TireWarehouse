using SQLite;
using System.Collections.ObjectModel;
using System.Diagnostics;
using TireWarehouse.ConectServis;
using TireWarehouse.DBTables;

namespace TireWarehouse.Pages
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class TiresForShipment : ContentPage
    {
        public static TiresForShipment? Instance { get => _instance; }

        public ObservableCollection<Product> selectedProducts = new ObservableCollection<Product>();

        public TiresForShipment()
        {
            Debug.Assert(_instance == null);
            _instance = this;
            InitializeComponent();
            ShipmentListView.ItemsSource = selectedProducts;
            ShipmentListView.HasUnevenRows = true;
            BindingContext = this;
        }
        private void DellSelectedItemFromShipment(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is Product product)
            {
                FindUsedTires.Instance?._products.Add(product);
                _ = selectedProducts.Remove(product);

            }
        }
        private async void ShipmentSelectedItemsFromDB_Clicked(object sender, EventArgs e)
        {
            try
            {
                var db = new SQLiteAsyncConnection(DB_Conect.GetDatabasePath());
                var firebaseService = new FirebaseService(); // Создай этот сервис, если ещё нет
                var cloudinaryService = new CloudinaryService();

                foreach (Product product in selectedProducts)
                {
                    // 1. Удалить из Firebase
                    if (!string.IsNullOrWhiteSpace(product.FirebaseKey))
                    {
                        try
                        {
                            await FirebaseService.DeleteProductAsync(product.FirebaseKey);
                            Console.WriteLine($"Deleted from Firebase: {product.FirebaseKey}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error deleting from Firebase: {ex.Message}");
                        }
                    }

                    // 2. Удалить изображения из Cloudinary
                    if (product.CloudinaryIds is { Count: > 0 })
                    {
                        foreach (var (key, publicId) in product.CloudinaryIds)
                        {
                            if (!string.IsNullOrWhiteSpace(publicId))
                            {
                                try
                                {
                                    bool deleted = await cloudinaryService.DeleteImageAsync(publicId);
                                    Console.WriteLine($"Deleted Cloudinary [{key}] = {deleted}");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Error deleting Cloudinary [{key}]: {ex.Message}");
                                }
                            }
                        }
                    }

                    // 3. Удалить локальные изображения (если есть)
                    var imagePaths = new[]
                    {
                product.ImageTread,
                product.ImageSide,
                product.ImageDOT,
                product.ImageSerialNumber,
                product.ImageRepair1,
                product.ImageRepair2,
                product.ImageRepair3
            };

                    foreach (var path in imagePaths)
                    {
                        if (!string.IsNullOrWhiteSpace(path))
                        {
                            await DeletingFilesFromMemoryProgramyAsync(path);
                        }
                    }

                    // 4. Удалить из SQLite
                    await db.DeleteAsync(product);
                }

                selectedProducts.Clear();
                await DisplayAlert("Notification", "Shipped and deleted!", "OK");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during shipment deletion: {ex.Message}");
                await DisplayAlert("Error", "Something went wrong during shipment deletion.", "OK");
            }
        }

        private async Task DeletingFilesFromMemoryProgramyAsync(string filePathToDelete)
        {
            // Проверка и запрос разрешения на чтение из внешнего хранилища
            if (await Permissions.CheckStatusAsync<Permissions.StorageRead>() == PermissionStatus.Granted)
            {
                var status = await Permissions.RequestAsync<Permissions.StorageRead>();
                if (status != PermissionStatus.Granted)
                {
                    await DisplayAlert("No permission", "This action requires permission to read from external storage.", "OK");
                    return;
                }
            }

            // Проверка и запрос разрешения на запись во внешнее хранилище
            if (await Permissions.CheckStatusAsync<Permissions.StorageWrite>() == PermissionStatus.Granted)
            {
                var status = await Permissions.RequestAsync<Permissions.StorageWrite>();
                if (status != PermissionStatus.Granted)
                {
                    await DisplayAlert("No permission", "This action requires permission to read from external storage.", "OK");
                    return;
                }
            }
            if (File.Exists(filePathToDelete))
            {
                try
                {
                    File.Delete(filePathToDelete);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error deleting file: {e.Message}");
                }
            }
            else
            {
                Console.WriteLine("File does not exist!");
            }
        }

        private static TiresForShipment? _instance = null;
    };
}