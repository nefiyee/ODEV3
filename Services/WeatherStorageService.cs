using Firebase.Database;
using Firebase.Database.Query;
using GORSEL3.Models;

namespace GORSEL3.Services;

public class WeatherStorageService
{
    private readonly FirebaseClient firebase = new FirebaseClient("https://gorsel3-51d6c-default-rtdb.europe-west1.firebasedatabase.app/");

    public async Task SaveLastCity(string userId, string cityName, string degree)
    {
        try
        {
            await firebase.Child("HavaDurumuGecmisi").Child(userId).PostAsync(new HavaDurumuKayit
            {
                Sehir = cityName,
                Derece = degree,
                Tarih = DateTime.Now.ToString("dd.MM.yyyy HH:mm")
            });
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"HATA: {ex.Message}"); }
    }

    public async Task<List<HavaDurumuKayit>> TumGecmisiGetir(string userId)
    {
        try
        {
            var sorgu = await firebase.Child("HavaDurumuGecmisi").Child(userId).OnceAsync<HavaDurumuKayit>();
            return sorgu.Select(item => new HavaDurumuKayit
            {
                Id = item.Key,
                Sehir = item.Object.Sehir,
                Derece = item.Object.Derece
            }).ToList();
        }
        catch { return new List<HavaDurumuKayit>(); }
    }

    public async Task Sil(string userId, string kayitId)
    {
        await firebase.Child("HavaDurumuGecmisi").Child(userId).Child(kayitId).DeleteAsync();
    }
}