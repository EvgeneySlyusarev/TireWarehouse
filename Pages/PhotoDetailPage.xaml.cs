using System;
using System.IO;
using System.Threading.Tasks;
using TireWarehouse.DB_ConectServis;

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
            _ = LoadImagesAsync(_selectedItem);
        }

        public async Task LoadImagesAsync(Product selectedItem)
        {
            PhotoTread.Source = await LoadImageAsync(selectedItem.ImageTread);
            PhotoSide.Source = await LoadImageAsync(selectedItem.ImageSide);
            PhotoDot.Source = await LoadImageAsync(selectedItem.ImageDOT);
            PhotoSerialNumber.Source = await LoadImageAsync(selectedItem.ImageSerialNumber);
            PhotoRepeir1.Source = await LoadImageAsync(selectedItem.ImageRepeir1);
            PhotoRepeir2.Source = await LoadImageAsync(selectedItem.ImageRepair2);
            PhotoRepeir3.Source = await LoadImageAsync(selectedItem.ImageRepair3);
        }

        private async Task<ImageSource?> LoadImageAsync(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return null;
            }

            try
            {
                byte[] imageBytes = await Task.Run(() =>
                {
                    if (File.Exists(imagePath))
                    {
                        return File.ReadAllBytes(imagePath);
                    }
                    return null;
                });

                if (imageBytes != null)
                {
                    return ImageSource.FromStream(() => new MemoryStream(imageBytes));
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                return null;
            }
        }
    }

}