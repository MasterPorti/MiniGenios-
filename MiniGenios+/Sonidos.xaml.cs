using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

#if ANDROID
using Android.Media;
#endif

#if IOS || MACCATALYST
using AVFoundation;
using Foundation;
#endif

namespace MiniGenios_
{
    public partial class Sonidos : ContentPage
    {
#if ANDROID
        private MediaPlayer? _player;
#endif

#if IOS || MACCATALYST
        private AVAudioPlayer? _player;
#endif

        public Sonidos()
        {
            InitializeComponent();
        }

        // ----------------- MAR -----------------
        private async void Mar_Clicked(object sender, EventArgs e)
        {
            using var input = await FileSystem.OpenAppPackageFileAsync("mar.mp3");
            var path = Path.Combine(FileSystem.CacheDirectory, "mar.mp3");
            using (var output = File.Create(path)) await input.CopyToAsync(output);

#if ANDROID
            _player?.Stop(); _player?.Release(); _player = null;
            _player = new MediaPlayer();
            _player.SetDataSource(path);
            _player.Prepare();
            _player.Start();
            await Task.Delay(10000);
            _player?.Stop(); _player?.Release(); _player = null;

#elif IOS || MACCATALYST
            _player?.Stop(); _player?.Dispose(); _player = null;
            _player = AVAudioPlayer.FromUrl(NSUrl.FromFilename(path));
            _player.Volume = 1.0f;
            _player.PrepareToPlay();
            _player.Play();
            await Task.Delay(10000);
            _player?.Stop(); _player?.Dispose(); _player = null;

#else
#warning Reproducción de audio no implementada para esta plataforma (solo Android/iOS).
            await DisplayAlert("Aviso", "Sonidos solo en Android/iOS.", "OK");
#endif
        }

        // ----------------- FUEGO -----------------
        private async void Fuego_Clicked(object sender, EventArgs e)
        {
            using var input = await FileSystem.OpenAppPackageFileAsync("fuego.mp3");
            var path = Path.Combine(FileSystem.CacheDirectory, "fuego.mp3");
            using (var output = File.Create(path)) await input.CopyToAsync(output);

#if ANDROID
            _player?.Stop(); _player?.Release(); _player = null;
            _player = new MediaPlayer();
            _player.SetDataSource(path);
            _player.Prepare();
            _player.Start();
            await Task.Delay(10000);
            _player?.Stop(); _player?.Release(); _player = null;

#elif IOS || MACCATALYST
            _player?.Stop(); _player?.Dispose(); _player = null;
            _player = AVAudioPlayer.FromUrl(NSUrl.FromFilename(path));
            _player.Volume = 1.0f;
            _player.PrepareToPlay();
            _player.Play();
            await Task.Delay(10000);
            _player?.Stop(); _player?.Dispose(); _player = null;

#else
#warning Reproducción de audio no implementada para esta plataforma (solo Android/iOS).
            await DisplayAlert("Aviso", "Sonidos solo en Android/iOS.", "OK");
#endif
        }

        // ----------------- VIENTO -----------------
        private async void Viento_Clicked(object sender, EventArgs e)
        {
            using var input = await FileSystem.OpenAppPackageFileAsync("viento.mp3");
            var path = Path.Combine(FileSystem.CacheDirectory, "viento.mp3");
            using (var output = File.Create(path)) await input.CopyToAsync(output);

#if ANDROID
            _player?.Stop(); _player?.Release(); _player = null;
            _player = new MediaPlayer();
            _player.SetDataSource(path);
            _player.Prepare();
            _player.Start();
            await Task.Delay(10000);
            _player?.Stop(); _player?.Release(); _player = null;

#elif IOS || MACCATALYST
            _player?.Stop(); _player?.Dispose(); _player = null;
            _player = AVAudioPlayer.FromUrl(NSUrl.FromFilename(path));
            _player.Volume = 1.0f;
            _player.PrepareToPlay();
            _player.Play();
            await Task.Delay(10000);
            _player?.Stop(); _player?.Dispose(); _player = null;

#else
#warning Reproducción de audio no implementada para esta plataforma (solo Android/iOS).
            await DisplayAlert("Aviso", "Sonidos solo en Android/iOS.", "OK");
#endif
        }

        // ----------------- LLUVIA -----------------
        private async void Lluvia_Clicked(object sender, EventArgs e)
        {
            using var input = await FileSystem.OpenAppPackageFileAsync("lluvia.mp3");
            var path = Path.Combine(FileSystem.CacheDirectory, "lluvia.mp3");
            using (var output = File.Create(path)) await input.CopyToAsync(output);

#if ANDROID
            _player?.Stop(); _player?.Release(); _player = null;
            _player = new MediaPlayer();
            _player.SetDataSource(path);
            _player.Prepare();
            _player.Start();
            await Task.Delay(10000);
            _player?.Stop(); _player?.Release(); _player = null;

#elif IOS || MACCATALYST
            _player?.Stop(); _player?.Dispose(); _player = null;
            _player = AVAudioPlayer.FromUrl(NSUrl.FromFilename(path));
            _player.Volume = 1.0f;
            _player.PrepareToPlay();
            _player.Play();
            await Task.Delay(10000);
            _player?.Stop(); _player?.Dispose(); _player = null;

#else
#warning Reproducción de audio no implementada para esta plataforma (solo Android/iOS).
            await DisplayAlert("Aviso", "Sonidos solo en Android/iOS.", "OK");
#endif
        }
    }
}