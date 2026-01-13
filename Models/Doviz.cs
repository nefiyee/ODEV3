namespace GORSEL3.Models;

public class Doviz
{
    public string Tur { get; set; }      // Dolar, Euro vb.
    public string Alis { get; set; }    // Alış fiyatı
    public string Satis { get; set; }   // Satış fiyatı
    public string Fark { get; set; }    // Değişim oranı
    public string Yon { get; set; }     // ↑ veya ↓ sembolü
    public Color YonRenk { get; set; }  // Yeşil veya Kırmızı
}