using Android.App;
using Android.Content.PM;

namespace TireWarehouse
{
    [Activity(Label = "Tire Warehouse", Theme = "@style/Maui.SplashTheme", Icon = "@drawable/logo_android", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        public static object Instance { get; internal set; }
    }
}
