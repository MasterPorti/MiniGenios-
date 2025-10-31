namespace MiniGenios_
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void AprenderLeer_Tapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AprenderLeer());
        }

        private async void AprenderHablar_Tapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AprenderHablar());
        }

        private async void Sumas_Tapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Sumas());
        }

        private async void Restas_Tapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Restas());
        }

        private async void Multiplicar_Tapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Multiplicaciones());
        }

        private async void Dividir_Tapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Divisiones());
        }

        private async void Colores_Tapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Colores());
        }

        private async void Sonidos_Tapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Sonidos());
        }

        private async void AcercaDe_Tapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AcercaDe());
        }



        private async void NoticiasMenu_Tapped(object sender, EventArgs e)
        {
            try
            {
                // Abrir la página Noticias
                await Navigation.PushAsync(new Noticias());
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "No se pudo abrir la página de noticias: " + ex.Message, "OK");
            }
        }



    }
}
