using SQLite;
using TireWarehouse.ConectServis;
using TireWarehouse.SvcDB;

namespace TireWarehouse.Pages
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AddUsedTires : ContentPage
    {
        public AddUsedTires()
        {
            InitializeComponent();
            PickerWight.ItemsSource = _weightTire_array;
            PickerHeight.ItemsSource = _hightTire_array;
            PickerDiametr.ItemsSource = _diametrTire_array;
            buttonData = new Dictionary<string, string>
            {
                {"ButtonTread", "imageTreadCash" },
                {"ButtonSide", "imageSideCash" },
                {"ButtonDOT", "imageDOTCash" },
                {"ButtonSerialNumber", "imageSerialNumberCash" },
                {"ButtonRepeir1", "imageRepeir1Cash" },
                {"ButtonRepeir2", "imageRepeir2Cash" },
                {"ButtonRepeir3", "imageRepeir3Cash" }
            };
        }

        private async void TakePhotoAsyncAndSave(object sender, EventArgs e)
        {
            if (sender is ImageButton button)
            {
                string buttonName = button.CommandParameter?.ToString();
                try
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

                    if (await Permissions.CheckStatusAsync<Permissions.Camera>() != PermissionStatus.Granted)
                    {
                        var cameraStatus = await Permissions.RequestAsync<Permissions.Camera>();
                        if (cameraStatus != PermissionStatus.Granted)
                        {
                            await DisplayAlert("No permission", "Permission to use the camera is required to perform this action.", "OK");
                            return;
                        }
                    }

                    FileResult fileResult = await MediaPicker.CapturePhotoAsync(new MediaPickerOptions());

                    if (fileResult != null)
                    {
                        string filePath = fileResult.FullPath;

                        // Преобразование файла в массив байтов
                        byte[] fileBytes = await File.ReadAllBytesAsync(filePath);

                        if (fileBytes != null && fileBytes.Length > 0)
                        {
                            string directory = SetFolderImageSaved.FolderImagePath;
                            string uniqueFileName = $"photo_{DateTime.Now:yyyyMMddHHmmssfff}.jpeg";
                            string filename = Path.Combine(directory, uniqueFileName);

                            // Сохранение изображения в формате JPEG
                            File.WriteAllBytes(filename, fileBytes);

                            ImageSource imageSource = ImageSource.FromFile(filename);
                            buttonData[buttonName!] = filename;
                            button.Source = imageSource;
                        }
                    }
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Фото не сделано", ex.Message, "OK");
                }
            }
        }

        private bool TableExists(SQLiteConnection connection, string tableName)
        {
            const string query = "SELECT name FROM sqlite_master WHERE type='table' AND name=?";
            var result = connection.ExecuteScalar<string>(query, tableName);
            return !string.IsNullOrEmpty(result);
        }

        private async void BD_AddItem()
        {
            try
            {
                var serialNumber = EnterySerialNumber.Text?.Trim();

                if (string.IsNullOrWhiteSpace(serialNumber))
                {
                    await DisplayAlert("Validation Error", "Serial number is required.", "OK");
                    return;
                }

                ProductRepository repository = new();

                if (repository.ExistsBySerialNumber(serialNumber))
                {
                    await DisplayAlert("Duplicate", $"A product with serial number \"{serialNumber}\" already exists.", "OK");
                    return;
                }

                Product newItem = new()
                {
                    TitleTires = EnteryTitle.Text,
                    ModelTires = EnteryModel.Text,
                    PriseUsedTires = Convert.ToDecimal(EnteryPrice.Text),
                    WidthTires = _wigthTires,
                    HeightTires = _higthTires,
                    DiametrTires = _diametrTires,
                    SerialNumber = serialNumber,
                    DOT = EnteryDOT.Text,
                    ResidualTreadDepth = EnteryResidualTreadDepth.Text,
                    Description = EditorDescription.Text,
                    ImageTread = buttonData["ButtonTread"],
                    ImageSide = buttonData["ButtonSide"],
                    ImageDOT = buttonData["ButtonDOT"],
                    ImageSerialNumber = buttonData["ButtonSerialNumber"],
                    ImageRepeir1 = buttonData["ButtonRepeir1"],
                    ImageRepair2 = buttonData["ButtonRepeir2"],
                    ImageRepair3 = buttonData["ButtonRepeir3"],
                    IsSynced = false
                };

                repository.AddProduct(newItem);

                if (Connectivity.Current.NetworkAccess == NetworkAccess.Internet)
                {
                    SyncService syncService = new();
                    await syncService.SyncUnsyncedProductsAsync();
                }

                await DisplayAlert("Notification", "Product saved successfully.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to save: {ex.Message}", "OK");
            }
        }

        private void Save_Clicked(object sender, EventArgs e)
        {
            BD_AddItem();

            // Очистка полей
            EnteryTitle.Text = string.Empty;
            EnteryModel.Text = string.Empty;
            EnteryPrice.Text = string.Empty;
            PickerWight.SelectedItem = null;
            PickerHeight.SelectedItem = null;
            PickerDiametr.SelectedItem = null;
            EnterySerialNumber.Text = string.Empty;
            EnteryDOT.Text = string.Empty;
            EnteryResidualTreadDepth.Text = string.Empty;
            EditorDescription.Text = string.Empty;

            ButtonSide.Source = ImageSource.FromFile("camera360.png");
            ButtonTread.Source = ImageSource.FromFile("camera360.png");
            ButtonDOT.Source = ImageSource.FromFile("camera360.png");
            ButtonSerialNumber.Source = ImageSource.FromFile("camera360.png");
            ButtonRepeir1.Source = ImageSource.FromFile("camera360.png");
            ButtonRepeir2.Source = ImageSource.FromFile("camera360.png");
            ButtonRepeir3.Source = ImageSource.FromFile("camera360.png");
        }

        private readonly Dictionary<string, string> buttonData;

        private readonly string[] _weightTire_array = new string[]
        {
            "175",
            "185",
            "195",
            "205",
            "215",
            "225",
            "235",
            "245",
            "255",
            "265",
            "275",
            "285",
            "295",
            "305",
            "315",
            "355",
            "365",
            "385",
            "425",
            "435",
            "445",
            "455"
        };
        private readonly string[] _hightTire_array = new string[]
        {
            "45",
            "50",
            "55",
            "60",
            "65",
            "70",
            "75",
            "80",
            "90",
            "00"
        };
        private readonly string[] _diametrTire_array = new string[]
            {
                "16C",
                "17,5",
                "19,5",
                "20",
                "22,5",
                "24"
            };

        private string _wigthTires = "---";
        private string _higthTires = "--";
        private string _diametrTires = "--,-";

        private void PickerWight_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (PickerWight.SelectedIndex >= 0 && PickerWight.SelectedIndex < PickerWight.Items.Count)
            {
                _wigthTires = PickerWight.Items[PickerWight.SelectedIndex].ToString();
            }
        }
        private void PickerHeight_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (PickerHeight.SelectedIndex >= 0 && PickerHeight.SelectedIndex < PickerHeight.Items.Count)
            {
                _higthTires = PickerHeight.Items[PickerHeight.SelectedIndex].ToString();
            }
        }
        private void PickerDiametr_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (PickerDiametr.SelectedIndex >= 0 && PickerDiametr.SelectedIndex < PickerDiametr.Items.Count)
            {
                _diametrTires = PickerDiametr.Items[PickerDiametr.SelectedIndex].ToString();
            }
        }
    }
}