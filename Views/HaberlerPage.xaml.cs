using GORSEL3.Models;
using GORSEL3.Services;

namespace GORSEL3.Views;

public partial class HaberlerPage : ContentPage
{
    NewsService _newsService = new NewsService();

    public HaberlerPage()
    {
        InitializeComponent();
        HaberleriYukle();
    }

    private async void HaberleriYukle()
    {
        HaberlerList.ItemsSource = await _newsService.GetCanliHaberler();
    }

    private async void OnHaberSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Haber secilen)
        {
            await Navigation.PushAsync(new HaberDetayPage(secilen));
        }
    }
}