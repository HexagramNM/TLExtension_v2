namespace TLExtension;

public partial class BrowserPage : ContentPage
{
	public WebViewSource CurrentSource
	{ 
		get
		{
			return MainWebView.Source;
		}
		set
		{
			MainWebView.Source = value;
		}
	}

    public string Domain { get; set; } = "";

    private bool _drawerInitialized = false;
    private bool _drawerOpened = false;
    private double _drawerMinY = 0.0;
    private double _drawerMaxY = 0.0;

    public BrowserPage()
	{
		InitializeComponent();
    }

    protected override bool OnBackButtonPressed()
    {
        MainWebView.GoBack();
        return true;
    }

    private void ReloadButton_Clicked(object sender, EventArgs e)
    {
		MainWebView.Reload();
    }

    private async void CopyUrlButton_Clicked(object sender, EventArgs e)
    {
        try
        {
            string url = await MainWebView.EvaluateJavaScriptAsync("window.location.href;");
            await Clipboard.Default.SetTextAsync(url);
        }
        catch (Exception ex)
        {
            await Console.Out.WriteLineAsync($"Failed to copy the current url: {ex.Message}");
        }
        
    }

    private void OnDrawerSizeChanged(object? sender, EventArgs e)
    {
        if (Drawer.Height <= 0 || DrawerHandler.Height <= 0 || _drawerInitialized)
        {
            return;
        }

        _drawerInitialized = true;
        _drawerOpened = false;
        _drawerMinY = -Drawer.Height + DrawerHandler.Height;
        _drawerMaxY = 0.0;
        Drawer.TranslationY = _drawerMinY;
    }

    private async void OnDrawerTapped(object sender, TappedEventArgs e)
    {
        if (!_drawerInitialized)
        {
            return;
        }

        _drawerOpened = !_drawerOpened;
        double target = _drawerOpened ? _drawerMaxY : _drawerMinY;
        DrawerHandlerLabel.Text = _drawerOpened ? "▲" : "▼";
        await Drawer.TranslateTo(Drawer.TranslationX, target, 200, Easing.CubicOut);
    }
}