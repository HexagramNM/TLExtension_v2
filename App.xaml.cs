using Microsoft.Maui.Controls;

namespace TLExtension
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        protected override void OnAppLinkRequestReceived(Uri uri)
        {
            base.OnAppLinkRequestReceived(uri);
            string currentDomain = uri.Host;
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
                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                page.CurrentSource = uri;
                                Shell.Current.CurrentItem = sec;
                            });
                            return;
                        }
                    }
                }
            }
        }
    }
}