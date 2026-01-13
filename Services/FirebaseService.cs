using Firebase.Database;
using Firebase.Database.Query;

namespace GORSEL3.Services;

public class FirebaseService
{
    // image_10c1cb'deki kesinleşen çalışan URL [cite: 2026-01-07]
    private readonly FirebaseClient firebase = new FirebaseClient("https://gorsel3-51d6c-default-rtdb.europe-west1.firebasedatabase.app/");

    // Yeni kullanıcı kaydı için [cite: 2026-01-07]
    public async Task<bool> KayitOl(string email, string sifre)
    {
        try
        {
            // Kullanıcılar alt ağına veriyi ekler [cite: 2026-01-07]
            await firebase
                .Child("Kullanicilar")
                .PostAsync(new { Email = email, Sifre = sifre });
            return true;
        }
        catch
        {
            return false;
        }
    }

    // Giriş kontrolü için [cite: 2026-01-07]
    public async Task<bool> GirisYap(string email, string sifre)
    {
        try
        {
            var kullanicilar = await firebase
                .Child("Kullanicilar")
                .OnceAsync<dynamic>();

            // E-posta ve şifre eşleşmesi kontrolü [cite: 2026-01-07]
            return kullanicilar.Any(u => u.Object.Email == email && u.Object.Sifre == sifre);
        }
        catch
        {
            return false;
        }
    }
}