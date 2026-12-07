using System.ComponentModel.DataAnnotations;

namespace PatiCare.Models;

public class AsiKaydi
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }

    public EvcilHayvan EvcilHayvan { get; set; } = null!;

    public int VeterinerId { get; set; }

    public Veteriner Veteriner { get; set; } = null!;

    [Required]
    [StringLength(150)]
    public string AsiAdi { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateOnly AsiTarihi { get; set; }

    [DataType(DataType.Date)]
    public DateOnly? SonrakiDozTarihi { get; set; }

    [StringLength(1000)]
    public string? Notlar { get; set; }
}