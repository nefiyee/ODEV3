using Firebase.Auth;
using Firebase.Auth.Providers;

namespace GORSEL3.Views;

public partial class RegisterPage : ContentPage
{
    string WebApiKey = "AIzaSyCDBfu_36xdC-Kwv-syPhgn9iMnksRpQCk";
    string AuthDomain = "gorsel3-51d6c.firebaseapp.com";

    public RegisterPage() => InitializeComponent();

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        try
        {
            var config = new FirebaseAuthConfig
            {
                ApiKey = WebApiKey,
                AuthDomain = AuthDomain,
                // BURAYA DA EKLEDÝK:
                Providers = new FirebaseAuthProvider[] { new EmailProvider() }
            };

            var client = new FirebaseAuthClient(config);
            await client.CreateUserWithEmailAndPasswordAsync(EmailEntry.Text, PasswordEntry.Text);

            await DisplayAlert("Baþarýlý", "Kayýt tamamlandý!", "Tamam");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", "Kayýt hatasý: " + ex.Message, "Tamam");
        }
    }

    private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();
}