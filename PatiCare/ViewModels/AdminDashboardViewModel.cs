using PatiCare.Models;

namespace PatiCare.ViewModels;

public class AdminDashboardViewModel
{
    // Toplam randevu sayısı
    public int ToplamRandevu { get; set; }

    // Aktif veteriner sayısı
    public int AktifVeteriner { get; set; }

    // Kayıtlı evcil hayvan sayısı
    public int KayitliHayvan { get; set; }

    // Onay bekleyen randevu sayısı
    public int OnayBekleyenRandevu { get; set; }

    // Aktif hizmet sayısı
    public int AktifHizmet { get; set; }

    // Tamamlanan randevu sayısı
    public int TamamlananRandevu { get; set; }

    // Toplam üye sayısı
    public int ToplamUye { get; set; }

    // Son randevular
    public List<Randevu> SonRandevular { get; set; } = new();
}