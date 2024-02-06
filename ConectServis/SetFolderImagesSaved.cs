using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
