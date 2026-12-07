using System.ComponentModel.DataAnnotations;

namespace PatiCare.Models;

public class MuayeneKaydi
{
    public int Id { get; set; }

    public int RandevuId { get; set; }

    public Randevu Randevu { get; set; } = null!;

    [Required]
    [StringLength(1000)]
    public string Teshis { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Tedavi { get; set; }

    [StringLength(2000)]
    public string? MuayeneNotlari { get; set; }

    [StringLength(1000)]
    public string? Oneriler { get; set; }

    public DateTime KayitTarihi { get; set; }
        = DateTime.UtcNow;
}