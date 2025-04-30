using System.Collections.ObjectModel;
using System.Diagnostics;
using TireWarehouse.ConectServis;
using TireWarehouse.ConectServis.DBTables;

namespace TireWarehouse.Pages;

public partial class FindUsedTires : ContentPage
{
    public static FindUsedTires? Instance => _instance;
    private static FindUsedTires? _instance = null;

    public ObservableCollection<Product> _products;
    private readonly ProductRepository _productRepository = new();
    private readonly SyncService syncService;

    private static readonly string[] _weightTire_array = new string[]
    {
        "205", "215", "225", "235", "245", "255", "265", "275",
        "285", "295", "305", "315", "385", "425", "435", "445"
    };

    private static readonly string[] _hightTire_array = new string[]
    {
        "45", "50", "55", "60", "65", "70", "75", "80", "90", "00"
    };

    private static readonly string[] _diametrTire_array = new string[]
    {
        "17,5", "19,5", "20", "22,5", "24"
    };

    private string _wigthTires = _weightTire_array[0];
    private string _higthTires = _hightTire_array[0];
    private string _diametrTires = _diametrTire_array[0];

    public FindUsedTires()
    {
        InitializeComponent();

        Debug.Assert(_instance == null);
        _instance = this;

        syncService = new SyncService(ProgressBarSync);

        PickerWight.ItemsSource = _weightTire_array;
        PickerHeight.ItemsSource = _hightTire_array;
        PickerDiametr.ItemsSource = _diametrTire_array;

        _products = new ObservableCollection<Product>();
        ProductsCollectionView.ItemsSource = _products;
    }

    private ObservableCollection<Product> GetFindTiresSizeFromDatabase()
    {
        var filteredProducts = _productRepository.GetProductsBySize(_wigthTires, _higthTires, _diametrTires);
        return new ObservableCollection<Product>(filteredProducts);
    }

    private ObservableCollection<Product> GetAllProductsFromDatabase()
    {
        var allProducts = _productRepository.GetAll();
        return new ObservableCollection<Product>(allProducts);
    }

    private async void ButtonMorePhoto_Clicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is Product productDB)
        {
            await Navigation.PushModalAsync(new PhotoDetailPage(productDB));
        }
    }

    private void ButtonFindTiresSizes_Clicked(object sender, EventArgs e)
    {
        _products = GetFindTiresSizeFromDatabase();
        ProductsCollectionView.ItemsSource = _products;
    }

    private void ButtonALL_DBLocal_Download_Clicked(object sender, EventArgs e)
    {
        _products = GetAllProductsFromDatabase();
        ProductsCollectionView.ItemsSource = _products;
    }

    private void ButtonDB_DellAllItemDBLocal_Clicked(object sender, EventArgs e)
    {
        try
        {
            _productRepository.DeleteAllProducts();
            _products.Clear();
            _ = DisplayAlert("Success", "All local products deleted.", "OK");
        }
        catch (Exception ex)
        {
            _ = DisplayAlert("Error", $"Failed to delete local products: {ex.Message}", "OK");
        }
    }

    private async void ProductsCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Product product)
        {
            bool result = await DisplayAlert("Add to basket",
                $"{product.TitleTires} {product.ModelTires} {product.WidthTires} {product.HeightTires}/{product.DiametrTires} ?",
                "Yes", "No");

            if (result)
            {
                TiresForShipment.Instance?.selectedProducts.Add(product);
                _ = _products.Remove(product);
            }
        }

        ((CollectionView)sender).SelectedItem = null;
    }

    private void PickerWight_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (PickerWight.SelectedIndex >= 0)
            _wigthTires = PickerWight.SelectedItem?.ToString() ?? _wigthTires;
    }

    private void PickerHeight_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (PickerHeight.SelectedIndex >= 0)
            _higthTires = PickerHeight.SelectedItem?.ToString() ?? _higthTires;
    }

    private void PickerDiametr_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (PickerDiametr.SelectedIndex >= 0)
            _diametrTires = PickerDiametr.SelectedItem?.ToString() ?? _diametrTires;
    }

    private async void ButtonALL_DBFB_Download_Clicked(object sender, EventArgs e)
    {
        try
        {
            FirebaseService firebaseService = new();
            var productsFromFirebase = await firebaseService.GetAllProductsAsync();

            if (productsFromFirebase.Count == 0)
            {
                await DisplayAlert("Information", "No products found in Firebase.", "OK");
                return;
            }

            foreach (var product in productsFromFirebase)
            {
                if (!_productRepository.ExistsBySerialNumber(product.SerialNumber))
                {
                    _ = _productRepository.AddProductAsync(product);
                }
            }

            _products = GetAllProductsFromDatabase();
            ProductsCollectionView.ItemsSource = _products;

            await DisplayAlert("Success", "Products downloaded and saved locally.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to download products: {ex.Message}", "OK");
        }
    }

    private async void ButtonDBFB_DellAllItemDB_Clicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Confirm", "Delete ALL products from Firebase?", "Yes", "No");
        if (!confirm)
            return;

        try
        {
            FirebaseService firebaseService = new();
            await firebaseService.DeleteAllProductsAsync();
            await DisplayAlert("Success", "All products deleted from Firebase.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to delete products: {ex.Message}", "OK");
        }
    }

    private async void OnSyncButtonClicked(object sender, EventArgs e)
    {
        try
        {
            await syncService.SynchronizeLocalWithRemoteAsync();
            _products = GetAllProductsFromDatabase();
            ProductsCollectionView.ItemsSource = _products;
            await DisplayAlert("Sync Complete", "Local and remote data synchronized.", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Synchronization failed: {ex.Message}", "OK");
        }
    }
}
