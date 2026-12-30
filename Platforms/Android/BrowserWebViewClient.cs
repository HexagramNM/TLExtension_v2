using Android.Webkit;
using System.Threading.Tasks;

namespace TLExtension
{
    class BrowserWebViewClient: WebViewClient
    {
        public BrowserPage? Page { get; set; } = null;

        public override void DoUpdateVisitedHistory(
            Android.Webkit.WebView? view, string? url, bool isReloaded)
        {
            if (string.IsNullOrEmpty(url))
            {
                return;
            }

            string? currentDomain = new System.Uri(url).Host;
            if (!string.IsNullOrEmpty(currentDomain)
                && Page != null && Page.Domain == currentDomain)
            {
                return;
            }

            if (view != null)
            {
                view.GoBack();
            }

            Task.Run(async () =>
            {
                // 短縮URL変換
                using HttpClientHandler handler = new HttpClientHandler
                {
                    AllowAutoRedirect = true
                };

                using HttpClient client = new HttpClient(handler);
                using HttpRequestMessage request = new HttpRequestMessage(
                    HttpMethod.Head, url);
                using HttpResponseMessage response = await client.SendAsync(request);
                string actualUrl = response.RequestMessage?.RequestUri?.ToString() ?? url;
                currentDomain = new System.Uri(actualUrl).Host;

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    foreach (ShellItem item in Shell.Current.Items)
                    {
                        foreach (ShellSection sec in item.Items)
                        {
                            foreach (ShellContent content in sec.Items)
                            {
                                if (content.Content is BrowserPage page
                                    && !string.IsNullOrEmpty(currentDomain)
                                    && page.Domain == currentDomain)
                                {
                                    page.CurrentSource = actualUrl;
                                    Shell.Current.CurrentItem = sec;
                                    return;
                                }
                            }
                        }
                    }

                    Launcher.OpenAsync(actualUrl);
                });
            });
        }
    }
}
