using Microsoft.Maui.Controls;

namespace MiniGenios_
{
    public partial class NoticiasWeb : ContentPage
    {
        private const string HtmlUrl = "http://192.168.1.66/minigenios/consulta_noticias.php";
        // Para emulador AVD: "http://10.0.2.2/minigenios/consulta_noticias.php"

        public NoticiasWeb()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            Loader.IsVisible = true;
            Loader.IsRunning = true;

            Web.Source = new UrlWebViewSource { Url = HtmlUrl };
        }

        private void Web_Navigating(object? sender, WebNavigatingEventArgs e)
        {
            Loader.IsVisible = true;
            Loader.IsRunning = true;
        }

        private void Web_Navigated(object? sender, WebNavigatedEventArgs e)
        {
            Loader.IsRunning = false;
            Loader.IsVisible = false;
        }
    }
}