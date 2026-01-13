using GORSEL3.Models;
using System.Text.Json;

namespace GORSEL3.Views;

public partial class KurlarPage : ContentPage
{
    private const string ApiUrl = "https://api.genelpara.com/embed/doviz.json";

    public KurlarPage()
    {
        InitializeComponent();
        _ = KurlariGetir();
    }

    private async Task KurlariGetir()
    {
        LoadingIndicator.IsRunning = true;
        LoadingIndicator.IsVisible = true;

        try
        {
            using HttpClient client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(10);

            var response = await client.GetStringAsync(ApiUrl);
            var data = JsonDocument.Parse(response);
            var root = data.RootElement;

            var liste = new List<Doviz>();
            // Genelpara API anahtarları
            string[] semboller = { "USD", "EUR", "GBP", "GA", "C" };
            string[] isimler = { "Dolar", "Euro", "Sterlin", "Gram Altın", "Çeyrek Altın" };

            for (int i = 0; i < semboller.Length; i++)
            {
                if (root.TryGetProperty(semboller[i], out var kur))
                {
                    string degisim = kur.GetProperty("degisim").GetString();
                    liste.Add(new Doviz
                    {
                        Tur = isimler[i],
                        Alis = kur.GetProperty("alis").GetString(),
                        Satis = kur.GetProperty("satis").GetString(),
                        Fark = "%" + degisim,
                        Yon = degisim.Contains("-") ? "↓" : "↑",
                        YonRenk = degisim.Contains("-") ? Colors.Red : Colors.Green
                    });
                }
            }

            MainThread.BeginInvokeOnMainThread(() => {
                KurlarList.ItemsSource = liste;
            });
        }
        catch (Exception)
        {
            await DisplayAlert("Hata", "Canlı verilere ulaşılamadı. İnternet bağlantınızı kontrol edin.", "Tamam");
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }

    private async void OnRefreshClicked(object sender, EventArgs e) => await KurlariGetir();
}