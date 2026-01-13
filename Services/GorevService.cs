using Firebase.Database;
using Firebase.Database.Query;
using GORSEL3.Models;

namespace GORSEL3.Services;

public class GorevService
{
    // PANELDEKİ GERÇEK LİNKİN (image_10c89a) [cite: 2026-01-07]
    private readonly FirebaseClient firebase = new FirebaseClient("https://gorsel3-51d6c-default-rtdb.europe-west1.firebasedatabase.app/");

    public async Task<bool> GorevKaydet(Gorev yeniGorev)
    {
        try
        {
            // "Gorevler" çekmecesine veriyi atıyoruz [cite: 2026-01-07]
            await firebase.Child("Gorevler").PostAsync(yeniGorev);
            return true;
        }
        catch { return false; }
    }

    public async Task<List<Gorev>> GorevleriGetir()
    {
        try
        {
            var sorgu = await firebase.Child("Gorevler").OnceAsync<Gorev>();
            return sorgu.Select(item => new Gorev
            {
                Id = item.Key,
                Baslik = item.Object.Baslik,
                IsCompleted = item.Object.IsCompleted
            }).ToList();
        }
        catch { return new List<Gorev>(); }
    }
}