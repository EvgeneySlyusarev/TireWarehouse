using CommunityToolkit.Maui.Storage;
using SQLite;
using TireWarehouse.ConectServis;
using TireWarehouse.ConectServis.DBTables;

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
            string tempFolderImagePath = SetFolderImageSaved.FolderImagePath;
            string tempFolderPath = Convert.ToString(PickFolder());

            if (tempFolderPath != null && tempFolderImagePath != tempFolderPath)
            {
                FolderPhotoStorageLocation = tempFolderPath;
            }
        }
        private void OnSelectDatabaseStorageLocationClicked(object sender, EventArgs e)
        {
            string tempDataBasePath = DB_Conect.DataBasePath;
            string tempFolderPath = Convert.ToString(PickFolder());

            if (tempFolderPath != null && tempDataBasePath != tempFolderPath)
            {
                FolderDatabaseStorageLocation = tempFolderPath;
            }
        }
        private static bool CheckLoginPassword()
        {
            using (SQLiteConnection sQLiteConnectDBTires = new SQLiteConnection(DB_Conect.GetDatabasePath()))
            {
                TableQuery<User> filteredUser = from item in sQLiteConnectDBTires.Table<User>()
                                                where item.Login == CurrentUser.Instance.Login && item.Password == CurrentUser.Instance.Password
                                                select item;

                if (filteredUser.Any())
                { 
                    return true;
                }
                else
                    return false;
            }
        }

        private void OnSaveClicked(object sender, EventArgs e)
        {
            if(CheckLoginPassword())
            {
                SetNewLocation();
                SetRenameUser();
            }
            else
            {
                DisplayAlert("Alert", "No changes have been made to the database, the password for changes is incorrect", "OK");
            }
        }

        private void SetRenameUser()
        {
            if (CheckLoginPassword())
            {
                if (ÑhangeNameEntry.Text == string.Empty)
                {
                    CurrentUser.Instance.Name = ÑhangeNameEntry.Text;
                }
                if (ÑhangeLastNameEntry.Text == string.Empty)
                {
                    CurrentUser.Instance.LastName = ÑhangeLastNameEntry.Text;
                }
                if (ÑhangePasswordEntry.Text == string.Empty)
                {
                    CurrentUser.Instance.Password = ÑhangePasswordEntry.Text;
                }
            }
        }
        private void SetNewLocation()
        {
            if (CheckLoginPassword())
            {
                if (EntrySetNameDatabase.Text == string.Empty)
                {
                    DB_Conect.DataBaseName = EntrySetNameDatabase.Text;
                }
                SetFolderImageSaved.FolderImagePath = FolderPhotoStorageLocation;
                DB_Conect.DataBasePath = FolderDatabaseStorageLocation;
            }
            
        }

        private string FolderDatabaseStorageLocation = DB_Conect.DataBasePath;
        private string FolderPhotoStorageLocation = SetFolderImageSaved.FolderImagePath;
        
        //return string Path
        private async Task<string?> PickFolder()
        {
            var folderPath = await FolderPicker.Default.PickAsync();
            if (folderPath != null)
            {
                await DisplayAlert("Title", folderPath?.ToString(), "OK");
            }
            return folderPath?.ToString();
        }
        private async Task<string?> PickFile(object sender, EventArgs e)
        {
            var filePath = await FilePicker.Default.PickAsync();
            if (filePath != null)
            {
                await DisplayAlert("Title", filePath?.ToString(), "OK");
            }
            return filePath?.ToString();
        }
    }
}



