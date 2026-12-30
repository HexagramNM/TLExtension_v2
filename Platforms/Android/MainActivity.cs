using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;

namespace TLExtension
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, Exported = true,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    [IntentFilter(
        new string[] { Intent.ActionView },
        Categories = new[] {Intent.CategoryDefault, Intent.CategoryBrowsable},
        DataScheme = "https",
        DataHost = "x.com")]
    [IntentFilter(
        new string[] { Intent.ActionView },
        Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
        DataScheme = "https",
        DataHost = "misskey.io")]
    [IntentFilter(
        new string[] { Intent.ActionView },
        Categories = new[] { Intent.CategoryDefault, Intent.CategoryBrowsable },
        DataScheme = "https",
        DataHost = "mixi.social")]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            FileChooserService? service
                = IPlatformApplication.Current?.Services
                    .GetRequiredService<FileChooserService>();
            service?.Initialize(this);

            string? action = Intent?.Action;
            string? data = Intent?.Data?.ToString();
            if (action == Intent.ActionView
                && data is not null
                && Uri.TryCreate(data, UriKind.RelativeOrAbsolute, out Uri? uri))
            {
                Task.Run(() =>
                {
                    if (IPlatformApplication.Current?.Application is App app)
                    {
                        app.SendOnAppLinkRequestReceived(uri);
                    }
                });
            }
        }

        protected override void OnNewIntent(Intent? intent)
        {
            string? action = intent?.Action;
            string? data = intent?.Data?.ToString();
            if (action == Intent.ActionView
                && data is not null
                && Uri.TryCreate(data, UriKind.RelativeOrAbsolute, out Uri? uri))
            {
                Task.Run(() =>
                {
                    if (IPlatformApplication.Current?.Application is App app)
                    {
                        app.SendOnAppLinkRequestReceived(uri);
                    }
                });
            }
        }
    }
}
