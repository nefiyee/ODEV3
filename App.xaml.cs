namespace GORSEL3;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Uygulama direkt giriş sayfasıyla başlar [cite: 2026-01-07]
        MainPage = new NavigationPage(new Views.LoginPage());
    }
}