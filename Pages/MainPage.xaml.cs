namespace TireWarehouse.Pages
{
    public partial class MainPage : FlyoutPage
    {
        public MainPage()
        {
            InitializeComponent();
            IsPresentedChanged += (sender, e) =>
            {
                Detail.IsEnabled = !IsPresented;
            };
        }
    }
}

