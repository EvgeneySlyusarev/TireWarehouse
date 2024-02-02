using CommunityToolkit.Maui.Storage;

namespace TireWarehouse.Pages
{
    public partial class SettingsPage : ContentPage
    {

        public SettingsPage()
        {
            InitializeComponent();
        }
        private void OnSelectPhotoStorageLocationClicked(object sender, EventArgs e)
        {
            PickFolderButton_Clicked();
        }
        private void OnSelectDatabaseStorageLocationClicked(object sender, EventArgs e)
        {
            PickFolderButton_Clicked();
        }

        private void OnSaveClicked(object sender, EventArgs e)
        {

        }

        private async void PickFolderButton_Clicked()
        {
            try
            {
                var folderPicker = DependencyService.Get<CommunityToolkit.Maui.Storage.IFolderPicker>();
                var result = await folderPicker.PickAsync();

                if (result != null)
                {
                    string selectedFolderPath = result.ToString();
                    // Теперь вы можете использовать selectedFolderPath для сохранения файлов
                    // Например: File.WriteAllText(Path.Combine(selectedFolderPath, "example.txt"), "Hello, World!");
                }
            }
            catch (Exception)
            {
            }
        }
    }

}


