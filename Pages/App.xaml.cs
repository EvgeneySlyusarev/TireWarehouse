using TireWarehouse.Pages;

namespace TireWarehouse
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new LoginPage();
        }
        public void NavigateToMainPage()
        {
            MainPage = new MainPage();
        }
    }
}
