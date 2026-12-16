namespace PatiCare.ViewModels;

public class KlinikCalismaSaatiViewModel
{
    public int KlinikId { get; set; }

    public string KlinikAdi { get; set; }
        = string.Empty;

    public List<KlinikGunViewModel> Gunler
    { get; set; } = new();
}

public class KlinikGunViewModel
{
    public DayOfWeek Gun { get; set; }

    public string GunAdi { get; set; }
        = string.Empty;

    public TimeOnly? AcilisSaati { get; set; }
        = new TimeOnly(8, 0);

    public TimeOnly? KapanisSaati { get; set; }
        = new TimeOnly(18, 0);

    public bool AcikMi { get; set; }
}