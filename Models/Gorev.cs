namespace GORSEL3.Models
{
    public class Gorev
    {
        // Firebase'deki her görevin benzersiz kimliği (Silme/Güncelleme için lazım) [cite: 2026-01-07]
        public string Id { get; set; }

        // Görevin başlığı (Örn: "Ödevi bitir") [cite: 2026-01-07]
        public string Baslik { get; set; }

        // Görev tamamlandı mı? (Checkbox ile bağlanacak) [cite: 2026-01-07]
        public bool IsCompleted { get; set; }

        // Görevin oluşturulma tarihi [cite: 2026-01-07]
        public string OlusturmaTarihi { get; set; }
    }
}