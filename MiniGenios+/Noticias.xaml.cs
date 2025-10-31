using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace MiniGenios_
{
    public partial class Noticias : ContentPage
    {
        public ObservableCollection<Noticia> NoticiasCollection { get; } = new();

        public Noticias()
        {
            InitializeComponent();
            _ = CargarNoticias();
        }

        public async Task CargarNoticias()
        {
            try
            {
                Mensaje.Text = "Cargando noticias...";
                Mensaje.IsVisible = true;
                NoticiasList.IsVisible = false;

                // ?? Usa aquí la MISMA URL que te abre en el navegador del teléfono
                const string url = "http://192.168.1.95/Practicas/GetNoticias.php";

                using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
                var json = await client.GetStringAsync(url);

                var noticias = JsonSerializer.Deserialize<List<Noticia>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (noticias == null || noticias.Count == 0)
                {
                    Mensaje.Text = "No hay noticias disponibles.";
                    return;
                }

                NoticiasCollection.Clear();
                foreach (var n in noticias) NoticiasCollection.Add(n);

                NoticiasList.ItemsSource = NoticiasCollection;
                NoticiasList.IsVisible = true;
                Mensaje.IsVisible = false;
            }
            catch (Exception ex)
            {
                Mensaje.Text = "Error al cargar noticias: " + ex.Message;
                NoticiasList.IsVisible = false;
                Mensaje.IsVisible = true;
            }
        }
    }

    public class Noticia
    {
        public string id { get; set; }
        public string titulo { get; set; }
        public string autor { get; set; }
        public string fecha { get; set; }
        public string imagen { get; set; }
        public string contenido { get; set; }
    }
}