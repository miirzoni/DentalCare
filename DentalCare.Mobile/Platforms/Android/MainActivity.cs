using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using AndroidX.Core.View;

namespace DentalCare.Mobile
{
    [Activity(
        Theme = "@style/Maui.SplashTheme",
        MainLauncher = true,
        LaunchMode = LaunchMode.SingleTop,
        ConfigurationChanges =
            ConfigChanges.ScreenSize |
            ConfigChanges.Orientation |
            ConfigChanges.UiMode |
            ConfigChanges.ScreenLayout |
            ConfigChanges.SmallestScreenSize |
            ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            if (Window != null)
            {
                var controller = WindowCompat.GetInsetsController(
                    Window,
                    Window.DecorView);

                // Bijele ikonice statusne trake.
                controller.AppearanceLightStatusBars = false;

                // Tamne ikonice donje navigacijske trake.
                controller.AppearanceLightNavigationBars = true;

                // Podrska za starije verzije Androida.
                if (Build.VERSION.SdkInt < BuildVersionCodes.VanillaIceCream)
                {
                    Window.SetStatusBarColor(
                        Android.Graphics.Color.ParseColor("#087F8C"));

                    Window.SetNavigationBarColor(
                        Android.Graphics.Color.ParseColor("#F5F8FA"));
                }
            }
        }
    }
}