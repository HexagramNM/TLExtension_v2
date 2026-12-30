using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.LifecycleEvents;

namespace TLExtension
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if ANDROID
            builder.Services.AddSingleton<FileChooserService>();

            WebViewHandler.Mapper.AppendToMapping("ImageLongClick",
                (handler, view) => 
                {
                    var webview = handler.PlatformView;
                    webview.LongClickable = true;
                    webview.SetOnLongClickListener(
                        new ImageContextMenuListener(webview));
                });

            WebViewHandler.Mapper.AppendToMapping("CustomWebViewClient",
                (handler, view) =>
                {
                    IElement? current = view;
                    while (current != null && current is not BrowserPage)
                    {
                        current = current.Parent;
                    }

                    BrowserPage? page = current as BrowserPage;
                    handler.PlatformView.Settings.SetSupportMultipleWindows(false);
                    handler.PlatformView.SetWebViewClient(
                        new BrowserWebViewClient{
                            Page = page
                        });
                });

            WebViewHandler.Mapper.AppendToMapping("CustomWebChromeClient",
                (handler, view) =>
                {
                    FileChooserService? service = IPlatformApplication.Current?.Services
                        .GetRequiredService<FileChooserService>();

                    if (service != null)
                    {
                        handler.PlatformView.SetWebChromeClient(
                            new BrowserWebChromeClient(service));
                    }

                });
#endif

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
