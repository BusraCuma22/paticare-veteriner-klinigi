namespace PatiCare.ViewModels;

public class VeterinerCalismaSaatiViewModel
{
    public int VeterinerId { get; set; }

    public string VeterinerAdi { get; set; }
        = string.Empty;

    public List<GunCalismaSaatiViewModel> Gunler
    { get; set; } = new();
}

public class GunCalismaSaatiViewModel
{
    public DayOfWeek Gun { get; set; }

    public string GunAdi { get; set; }
        = string.Empty;

    public TimeOnly BaslangicSaati { get; set; }
        = new TimeOnly(9, 0);

    public TimeOnly BitisSaati { get; set; }
        = new TimeOnly(17, 0);

    public bool AktifMi { get; set; }
}