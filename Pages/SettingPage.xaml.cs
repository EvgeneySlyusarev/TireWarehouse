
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
            PickFolderButton_Clicked(sender, e);
        }
        private void OnSelectDatabaseStorageLocationClicked(object sender, EventArgs e)
        {
            PickFolderButton_Clicked(sender, e);
        }

        private void OnSaveClicked(object sender, EventArgs e)
        {

        }

        async void PickFolderButton_Clicked(object sender, EventArgs e)
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Выберите папку"
            });

            if (result != null)
            {
                string folderPath = result.FullPath;
                // Далее можно использовать выбранный путь к папке
            }
        }

    }

}


