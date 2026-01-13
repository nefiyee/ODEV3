using System.Collections.ObjectModel;
using GORSEL3.Models;
using GORSEL3.Services;

namespace GORSEL3.Views;

public partial class YapilacaklarPage : ContentPage
{
    private readonly GorevService _gorevService = new GorevService();
    public ObservableCollection<Gorev> Gorevler { get; set; } = new ObservableCollection<Gorev>();

    public YapilacaklarPage()
    {
        InitializeComponent();
        GorevlerList.ItemsSource = Gorevler;
        _ = VerileriYukle();
    }

    private async void OnGorevEkleClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(GorevEntry.Text)) return;

        var yeni = new Gorev
        {
            Baslik = GorevEntry.Text,
            IsCompleted = false,
            OlusturmaTarihi = DateTime.Now.ToString("dd.MM.yyyy")
        };

        bool basarili = await _gorevService.GorevKaydet(yeni);

        if (basarili)
        {
            GorevEntry.Text = string.Empty;
            await VerileriYukle();
            await DisplayAlert("Baþarýlý", "", "Tamam");
        }
        else
        {
            await DisplayAlert("Hata", "Baðlantý sorunu! Rules kýsmýný kontrol et.", "Anladým");
        }
    }

    private async Task VerileriYukle()
    {
        var liste = await _gorevService.GorevleriGetir();
        Gorevler.Clear();
        // Firebase'den gelen 1 deðerini deðil, sadece gerçek görevleri listeler [cite: 2026-01-07]
        foreach (var g in liste.Where(x => x.Baslik != null))
        {
            Gorevler.Add(g);
        }
    }
}