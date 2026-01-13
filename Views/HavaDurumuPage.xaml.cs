using GORSEL3.Models;
using GORSEL3.Services;
using System.Collections.ObjectModel;

namespace GORSEL3.Views;

public partial class HavaDurumuPage : ContentPage
{
    private readonly WeatherStorageService _weatherService = new WeatherStorageService();
    public ObservableCollection<HavaDurumuKayit> Kayitlar { get; set; } = new ObservableCollection<HavaDurumuKayit>();

    public HavaDurumuPage()
    {
        InitializeComponent();
        HavaDurumuList.ItemsSource = Kayitlar;
        VerileriYukle();
    }

    private async void OnSehirAraClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(SehirEntry.Text)) return;

        string sehir = SehirEntry.Text;
        string derece = "24°C"; // API baðlý deðilse sabit gelir [cite: 2026-01-07]
        DereceLabel.Text = $"{sehir}: {derece}";

        await _weatherService.SaveLastCity("Kullanici_1", sehir, derece);
        VerileriYukle(); // Listeyi tazele [cite: 2026-01-07]
    }

    private async void VerileriYukle()
    {
        var liste = await _weatherService.TumGecmisiGetir("Kullanici_1");
        Kayitlar.Clear();
        foreach (var k in liste) Kayitlar.Add(k);
    }

    private async void OnSilClicked(object sender, EventArgs e)
    {
        var buton = sender as Button;
        if (buton?.CommandParameter is HavaDurumuKayit kayit)
        {
            await _weatherService.Sil("Kullanici_1", kayit.Id);
            VerileriYukle();
        }
    }
}