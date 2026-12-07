using System.ComponentModel.DataAnnotations;

namespace PatiCare.Models;

public class Randevu
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }

    public EvcilHayvan EvcilHayvan { get; set; } = null!;

    public int VeterinerId { get; set; }

    public Veteriner Veteriner { get; set; } = null!;

    public int HizmetId { get; set; }

    public Hizmet Hizmet { get; set; } = null!;

    public DateTime BaslangicZamani { get; set; }

    public DateTime BitisZamani { get; set; }

    [Range(1, 1440)]
    public int SureDakika { get; set; }

    [Range(0, 1000000)]
    public decimal Ucret { get; set; }

    public RandevuDurumu Durum { get; set; }
        = RandevuDurumu.OnayBekliyor;

    [StringLength(500)]
    public string? Notlar { get; set; }

    public DateTime OlusturmaTarihi { get; set; }
        = DateTime.UtcNow;
}