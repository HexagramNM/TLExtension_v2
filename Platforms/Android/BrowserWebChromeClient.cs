using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Views;
using Android.Webkit;
using Android.Widget;

namespace TLExtension
{
    class BrowserWebChromeClient: WebChromeClient
    {
        private readonly FileChooserService _fileChooserService;

        private readonly Activity? _context;

        private Android.Views.View? _customView = null;

        private ICustomViewCallback? _customViewCallback = null;

        private ScreenOrientation _previousScreenOrientation;


        public BrowserWebChromeClient(FileChooserService service)
        {
            _fileChooserService = service;
            _context = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
            _previousScreenOrientation = ScreenOrientation.UserPortrait;
        }

        public override bool OnShowFileChooser(
            Android.Webkit.WebView? view, IValueCallback? filePathCallback, 
            FileChooserParams? fileChooserParams)
        {
            if (filePathCallback == null
                || fileChooserParams == null)
            {
                filePathCallback?.OnReceiveValue(null);
                return false;
            }

            try
            {
                Intent? intent = fileChooserParams.CreateIntent();
                if (intent == null)
                {
                    filePathCallback?.OnReceiveValue(null);
                    return false;
                }

                intent.AddCategory(Intent.CategoryOpenable);
                intent.SetType("*/*");

                //misskeyだとGetAcceptTypesで取れなかったので、ここで修正する。
                string[] acceptTypes = fileChooserParams?.GetAcceptTypes() ?? [];
                if (acceptTypes.Length == 1)
                {
                    if (acceptTypes[0] == "")
                    {
                        Array.Resize(ref acceptTypes, 4);
                        acceptTypes[0] = "image/jpeg";
                        acceptTypes[1] = "image/png";
                        acceptTypes[2] = "image/gif";
                        acceptTypes[3] = "video/mp4";
                    }
                }

                intent.PutExtra(Intent.ExtraMimeTypes, acceptTypes);
                _fileChooserService.Launch(intent, filePathCallback);
                return true;
            }
            catch
            {
                filePathCallback?.OnReceiveValue(null);
                return false;
            }
        }

        public override void OnShowCustomView(Android.Views.View? view,
            ICustomViewCallback? callback)
        {
            if (_customView != null)
            {
                OnHideCustomView();
                return;
            }

            if (_context == null)
            {
                return;
            }

            _customView = view;
            _customViewCallback = callback;
            _previousScreenOrientation = _context.RequestedOrientation;
            _context.RequestedOrientation = ScreenOrientation.Landscape;
            if (!OperatingSystem.IsAndroidVersionAtLeast(35))
            {
                _context.Window?.SetDecorFitsSystemWindows(false);
            }
            _context.Window?.InsetsController?.Hide(WindowInsets.Type.SystemBars());

            if (_context?.Window?.DecorView is FrameLayout layout)
            {
                layout.AddView(
                    _customView, new FrameLayout.LayoutParams(
                        ViewGroup.LayoutParams.MatchParent,
                        ViewGroup.LayoutParams.MatchParent
                    ));
            }
        }

        public override void OnHideCustomView()
        {
            if (_context == null)
            {
                return;
            }

            if (_context.Window?.DecorView is FrameLayout layout)
            {
                layout.RemoveView(_customView);
            }

            _context.RequestedOrientation = _previousScreenOrientation;
            if (!OperatingSystem.IsAndroidVersionAtLeast(35))
            {
                _context.Window?.SetDecorFitsSystemWindows(true);
            }
            _context.Window?.InsetsController?.Show(WindowInsets.Type.SystemBars());
            _customViewCallback?.OnCustomViewHidden();
            _customView?.Dispose();
            _customView = null;
            _customViewCallback = null;
        }
    }
}
