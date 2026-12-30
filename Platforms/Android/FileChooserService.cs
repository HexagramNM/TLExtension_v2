using Android.App;
using Android.Content;
using Android.Webkit;
using AndroidX.Activity.Result;
using AndroidX.Activity.Result.Contract;
using Uri = Android.Net.Uri;

namespace TLExtension
{
    internal class FileChooserResultCallback: Java.Lang.Object, IActivityResultCallback
    {
        private readonly FileChooserService _service;

        public FileChooserResultCallback(FileChooserService service)
        {
            _service = service;
        }

        public void OnActivityResult(Java.Lang.Object? result)
        {
            if (result is ActivityResult activityResult)
            {
                _service.OnResult(activityResult);
            }
        }
    }

    class FileChooserService
    {
        private ActivityResultLauncher? _launcher;
        private IValueCallback? _filePathCallback;

        public void Initialize(MauiAppCompatActivity activity)
        {
            _launcher = activity.RegisterForActivityResult(
                new ActivityResultContracts.StartActivityForResult(),
                new FileChooserResultCallback(this));
        }

        public void Launch(Intent intent, IValueCallback filePathCallback)
        {
            _filePathCallback?.OnReceiveValue(null);
            _filePathCallback = filePathCallback;
            _launcher?.Launch(intent);
        }

        internal void OnResult(ActivityResult result)
        {
            IValueCallback? callback = _filePathCallback;
            _filePathCallback = null;

            if (callback == null)
            {
                return;
            }

            Uri[]? uris = null;
            if (result.ResultCode == (int)Result.Ok
                && result.Data != null)
            {
                Intent data = result.Data;
                if (data.ClipData != null)
                {
                    int count = data.ClipData.ItemCount;
                    List<Uri> uriList = new List<Uri>();
                    for (int i = 0; i < count; i++)
                    {
                        Uri? clipDataUri = data.ClipData.GetItemAt(i)?.Uri;
                        if (clipDataUri != null)
                        {
                            uriList.Add(clipDataUri);
                        }
                    }

                    uris = uriList.ToArray();
                }
                else if (data.Data != null)
                {
                    uris = new[]
                    {
                        data.Data
                    };
                }
            }

            callback.OnReceiveValue(uris);
        }
    }
}
