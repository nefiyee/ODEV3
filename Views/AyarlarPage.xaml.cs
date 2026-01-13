namespace GORSEL3.Views;

public partial class AyarlarPage : ContentPage
{
    public AyarlarPage()
    {
        InitializeComponent();
        ThemeSwitch.IsToggled = Application.Current.RequestedTheme == AppTheme.Dark;
    }

    private void OnThemeToggled(object sender, ToggledEventArgs e)
    {
        Application.Current.UserAppTheme = e.Value ? AppTheme.Dark : AppTheme.Light;
    }

    private async void OnCikisYapClicked(object sender, EventArgs e)
    {
        bool onay = await DisplayAlert("Çýkýþ", "Hesaptan çýkýþ yapýlsýn mý?", "Evet", "Hayýr");

        if (onay)
        {
            try
            {
                // Uygulamayý kapatmaz, sadece mevcut sayfalarý silip LoginPage'e gider [cite: 2026-01-07]
                // "//" iþareti navigasyon geçmiþini sýfýrlayarak en baþa dönmeyi saðlar.
                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (Exception ex)
            {
                // Eðer hata verirse sayfayý manuel olarak deðiþtirir [cite: 2026-01-07]
                Application.Current.MainPage = new AppShell();
                await Shell.Current.GoToAsync("//LoginPage");
            }
        }
    }
}