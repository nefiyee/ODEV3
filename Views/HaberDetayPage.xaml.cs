using GORSEL3.Models;

namespace GORSEL3.Views;

public partial class HaberDetayPage : ContentPage
{
    // Hata buradaydý: Parantez içine (Haber secilenHaber) ekledik [cite: 2026-01-07]
    public HaberDetayPage(Haber secilenHaber)
    {
        InitializeComponent();

        // Sayfanýn içindeki verileri bu habere baðlýyoruz [cite: 2026-01-07]
        BindingContext = secilenHaber;
    }

    // Haberin orijinal sitesini açmak için buton kodu [cite: 2026-01-07]
    private async void OnOpenWebClicked(object sender, EventArgs e)
    {
        var haber = (Haber)BindingContext;
        if (haber != null && !string.IsNullOrEmpty(haber.Url))
        {
            await Launcher.Default.OpenAsync(new Uri(haber.Url));
        }
    }
}