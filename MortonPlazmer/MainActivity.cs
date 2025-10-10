using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Webkit;
using AndroidX.AppCompat.App;
using MortonPlazmer;
using System;
using static Google.Android.Material.Tabs.TabLayout;
using static MortonPlazmer.MainActivity;


namespace MortonPlazmer
{

    [Activity(Label = "@string/app_name", Theme = "@style/AppTheme", MainLauncher = false)]
    public class MainActivity : AppCompatActivity
    {
        WebView web_view;
        protected override void OnCreate(Bundle bundle)
        {
            base.OnCreate(bundle);

            // Set our view from the "main" layout resource  
            //  this.RequestWindowFeature(Android.Views.WindowFeatures.NoTitle);
            SetContentView(Resource.Layout.activity_main);
            web_view = FindViewById<WebView>(Resource.Id.webview);
            web_view.Settings.JavaScriptEnabled = true;
            web_view.Settings.SaveFormData = true;
            web_view.SetBackgroundColor(color: Android.Graphics.Color.Black);
            web_view.Settings.BuiltInZoomControls = true;
            web_view.Settings.DisplayZoomControls = false;
            web_view.Settings.LoadWithOverviewMode = true;
            web_view.Settings.UseWideViewPort = true;

            //  web_view.SetDownloadListener(new FileDownloadListener());

            web_view.LoadUrl("https://mortonplazmer.wixsite.com/plazmerdi");
            web_view.SetWebViewClient(new MortonPlazmerClient());
        }

   

        public class MortonPlazmerClient : WebViewClient
        {
            [Obsolete]
            public override bool ShouldOverrideUrlLoading(WebView view, string url)
            {
                view.LoadUrl(url);
                return true;
            }
            public override void OnPageStarted(WebView view, string url, Android.Graphics.Bitmap favicon)
            {
                base.OnPageStarted(view, url, favicon);
            }

            public override void OnPageFinished(WebView view, string url)
            {
                base.OnPageFinished(view, url);
            }

            [Obsolete]
            public override void OnReceivedError(WebView view, ClientError errorCode, string description, string failingUrl)
            {
                base.OnReceivedError(view, errorCode, description, failingUrl);
            }

        }
        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }

        [Obsolete]
        public override void OnBackPressed()
        {
            web_view = FindViewById<WebView>(Resource.Id.webview);
            if (web_view.CanGoBack())
            {
                web_view.GoBack();
            }
        }
    }
}