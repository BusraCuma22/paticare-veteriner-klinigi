using System.ComponentModel.DataAnnotations;

namespace PatiCare.ViewModels;

public class VeterinerHizmetViewModel
{
    public int VeterinerId { get; set; }

    public string VeterinerAdi { get; set; }
        = string.Empty;

    public List<HizmetSecimViewModel> Hizmetler
    { get; set; } = new();
}

public class HizmetSecimViewModel
{
    public int HizmetId { get; set; }

    public string HizmetAdi { get; set; }
        = string.Empty;

    public bool SeciliMi { get; set; }
}