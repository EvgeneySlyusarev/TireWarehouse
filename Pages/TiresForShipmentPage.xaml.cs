using SQLite;
using System.Collections.ObjectModel;
using System.Diagnostics;
using TireWarehouse.ConectServis;
using TireWarehouse.ConectServis.DBTables;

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
        private void ShipmentSelectedItemsFromDB_Clicked(object sender, EventArgs e)
        {
            using SQLiteConnection sQLiteConnectDBTires = new SQLiteConnection(DB_Conect.GetDatabasePath());
            try
            {
                foreach (Product product in selectedProducts)
                {
                    sQLiteConnectDBTires.BeginTransaction();

                    try
                    {
                        if (product.ImageTread != null)
                            _ = DeletingFilesFromMemoryProgramyAsync(product.ImageTread);
                        if (product.ImageSide != null)
                            _ = DeletingFilesFromMemoryProgramyAsync(product.ImageSide);
                        if (product.ImageSerialNumber != null)
                            _ = DeletingFilesFromMemoryProgramyAsync(product.ImageSerialNumber);
                        if (product.DOT != null)
                            _ = DeletingFilesFromMemoryProgramyAsync(product.DOT);
                        if (product.ImageRepair1 != null)
                            _ = DeletingFilesFromMemoryProgramyAsync(product.ImageRepair1);
                        if (product.ImageRepair2 != null)
                            _ = DeletingFilesFromMemoryProgramyAsync(product.ImageRepair2);
                        if (product.ImageRepair3 != null)
                            _ = DeletingFilesFromMemoryProgramyAsync(product.ImageRepair3);

                        _ = sQLiteConnectDBTires.Delete<Product>(product.Id);

                        sQLiteConnectDBTires.Commit();
                    }
                    catch (Exception)
                    {
                        sQLiteConnectDBTires.Rollback();
                        throw;
                    }
                }

                selectedProducts.Clear();
                _ = DisplayAlert("Notification", "Shipped!", "OK");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                sQLiteConnectDBTires.Close();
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