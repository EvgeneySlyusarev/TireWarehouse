namespace TireWarehouse.ConectServis
{
    public static class SetFolderImageSaved
    {
        private static string _folderImagePath = FileSystem.AppDataDirectory;

        public static string FolderImagePath
        {
            get { return _folderImagePath; }
            set { _folderImagePath = value; }
        }
    }
}
