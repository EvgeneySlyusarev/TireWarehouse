using TireWarehouse.DBTables;

namespace TireWarehouse.Pages
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PhotoDetailPage : ContentPage
    {
        private readonly Product _selectedItem;

        public PhotoDetailPage(Product selectedItem)
        {
            InitializeComponent();
            _selectedItem = selectedItem;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _ = LoadImagesAsync();
        }

        private async Task LoadImagesAsync()
        {
            PhotoTread.Source = await TryLoad(_selectedItem.ImageTread);
            PhotoSide.Source = await TryLoad(_selectedItem.ImageSide);
            PhotoDot.Source = await TryLoad(_selectedItem.ImageDOT);
            PhotoSerialNumber.Source = await TryLoad(_selectedItem.ImageSerialNumber);
            PhotoRepeir1.Source = await TryLoad(_selectedItem.ImageRepair1);
            PhotoRepeir2.Source = await TryLoad(_selectedItem.ImageRepair2);
            PhotoRepeir3.Source = await TryLoad(_selectedItem.ImageRepair3);
        }

        private static async Task<ImageSource?> TryLoad(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;

            try
            {
                if (Uri.IsWellFormedUriString(path, UriKind.Absolute))
                {
                    // URL (например, Cloudinary)
                    return ImageSource.FromUri(new Uri(path));
                }
                else if (File.Exists(path))
                {
                    // Локальный файл
                    byte[] bytes = await Task.Run(() => File.ReadAllBytes(path));
                    return ImageSource.FromStream(() => new MemoryStream(bytes));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки изображения: {ex.Message}");
            }

            return null;
        }
    }
}
