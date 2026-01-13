using Firebase.Auth;
using Firebase.Auth.Providers; // Bu satýrý eklemeyi unutma!

namespace GORSEL3.Views;

public partial class LoginPage : ContentPage
{
    string WebApiKey = "AIzaSyCDBfu_36xdC-Kwv-syPhgn9iMnksRpQCk";
    string AuthDomain = "gorsel3-51d6c.firebaseapp.com";

    public LoginPage() => InitializeComponent();

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        try
        {
            var config = new FirebaseAuthConfig
            {
                ApiKey = WebApiKey,
                AuthDomain = AuthDomain,
                // EN KRÝTÝK EKSÝK BURASIYDI:
                Providers = new FirebaseAuthProvider[] { new EmailProvider() }
            };

            var client = new FirebaseAuthClient(config);
            var userCredential = await client.SignInWithEmailAndPasswordAsync(EmailEntry.Text, PasswordEntry.Text);

            if (userCredential.User != null)
                Application.Current.MainPage = new AppShell();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", "Giriþ baþarýsýz: " + ex.Message, "Tamam");
        }
    }

    private async void OnGoToRegisterClicked(object sender, EventArgs e)
        => await Navigation.PushAsync(new RegisterPage());
}