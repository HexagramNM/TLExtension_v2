namespace TLExtension
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            ShellContent twitterTab = new ShellContent {
                Title = "Twitter",
                Icon = new FontImageSource
                {
                    FontFamily = "OpenSansSemibold",
                    Glyph = "tw",
                    Size = 30
                },
                Content = new BrowserPage
                {
                    CurrentSource = "https://x.com/explore",
                    Domain = "x.com"
                }
            };

            ShellContent misskeyIoTab = new ShellContent
            {
                Title = "Misskey.io",
                Icon = new FontImageSource
                {
                    FontFamily = "OpenSansSemibold",
                    Glyph = "Mi",
                    Size = 30
                },
                Content = new BrowserPage
                {
                    CurrentSource = "https://misskey.io/",
                    Domain = "misskey.io"
                }
            };

            ShellContent mixi2Tab = new ShellContent
            {
                Title = "mixi2",
                Icon = new FontImageSource
                {
                    FontFamily = "OpenSansSemibold",
                    Glyph = "m",
                    Size = 30
                },
                Content = new BrowserPage
                {
                    CurrentSource = "https://mixi.social/home",
                    Domain = "mixi.social"
                }
            };

            MainTab.Items.Add(twitterTab);
            MainTab.Items.Add(misskeyIoTab);
            MainTab.Items.Add(mixi2Tab);
        }
    }
}
