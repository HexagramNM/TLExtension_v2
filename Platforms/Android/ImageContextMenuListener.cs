using Android.Content;
using Android.Provider;
using Android.Webkit;
using Uri = Android.Net.Uri;

namespace TLExtension
{
    class ImageContextMenuListener: Java.Lang.Object,
        Android.Views.View.IOnLongClickListener
    {
        private readonly Android.Webkit.WebView webview;

        public ImageContextMenuListener(Android.Webkit.WebView webview)
        {
            this.webview = webview;
        }

        public bool OnLongClick(Android.Views.View? v)
        {
            Android.Webkit.WebView.HitTestResult result = webview.GetHitTestResult();
            if (result?.Type == HitTestResult.ImageType
                || result?.Type == HitTestResult.SrcImageAnchorType)
            {
                ShowContextMenu(result.Extra);
                return true;
            }

            return false;
        }

        private void ShowContextMenu(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
            {
                return;
            }

            Context? context = webview.Context;
            if (context == null)
            {
                return;
            }

            string[] items = new[]
            {
                "画像を保存"
            };

            new AndroidX.AppCompat.App.AlertDialog.Builder(context)
                .SetItems(items, async (s, e) =>
                {
                    switch(e.Which)
                    {
                        case 0:
                            await SaveImageAsync(imageUrl);
                            break;
                    }
                }).Show();
        }

        private string? GetExtensionFromMediaType(string mediaType)
        {
            switch(mediaType)
            {
                case "image/jpeg":
                    return "jpg";
                case "image/png":
                    return "png";
                case "image/gif":
                    return "gif";
                case "image/webp":
                    return "webp";
            }

            return null;
        }

        private async Task SaveImageAsync(string imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
            {
                return;
            }

            string resultMessage = "";
            try
            {
                ContentResolver? resolver = Android.App.Application.Context.ContentResolver;
                if (resolver == null)
                {
                    throw new Exception("Content resolver is null.");
                }

                CookieManager? cookieManager = CookieManager.Instance;
                if (cookieManager == null)
                {
                    throw new Exception("Cookie manager is null.");
                }

                Uri? externalContentUri = MediaStore.Images.Media.ExternalContentUri;
                if (externalContentUri == null)
                {
                    throw new Exception("External content uri is null.");
                }

                using HttpClient httpClient = new HttpClient();
                string? cookie = cookieManager.GetCookie(imageUrl);
                using HttpRequestMessage request
                    = new HttpRequestMessage(HttpMethod.Get, imageUrl);

                if (!string.IsNullOrEmpty(cookie))
                {
                    request.Headers.TryAddWithoutValidation("Cookie", cookie);
                }

                HttpResponseMessage response = await httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();
                byte[] data = await response.Content.ReadAsByteArrayAsync();
                string? mediaType = response.Content.Headers.ContentType?.MediaType;
                if (string.IsNullOrEmpty(mediaType))
                {
                    throw new Exception("Failed to extract media type.");
                }

                string? extension = GetExtensionFromMediaType(mediaType);
                if (string.IsNullOrEmpty(extension))
                {
                    throw new Exception("Invalid media type.");
                }
                
                string fileName = $"image_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.{extension}";
                ContentValues values = new ContentValues();
                values.Put(MediaStore.Images.Media.InterfaceConsts.DisplayName, fileName);
                values.Put(MediaStore.Images.Media.InterfaceConsts.MimeType, mediaType);
                values.Put(MediaStore.Images.Media.InterfaceConsts.RelativePath,
                    "DCIM/TLExtensionMedia");

                Uri? uri = resolver.Insert(externalContentUri, values);
                if (uri == null)
                {
                    throw new Exception("Failed to get the output uri.");
                }

                using Stream? output = resolver.OpenOutputStream(uri);
                if (output == null)
                {
                    throw new Exception("Failed to get the output stream.");
                }

                await output.WriteAsync(data);
                values.Clear();

                resultMessage = "画像を保存しました。";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                resultMessage = "画像の保存に失敗しました。";
            }
            finally
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Application.Current!.Windows[0].Page!
                        .DisplayAlert("画像保存", resultMessage, "OK");
                });
            }
        }
    }
}
