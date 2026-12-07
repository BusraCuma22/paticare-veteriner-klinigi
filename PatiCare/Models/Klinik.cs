using System.ComponentModel.DataAnnotations;

namespace PatiCare.Models;

public class Klinik
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string KlinikAdi { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Adres { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string Telefon { get; set; } = string.Empty;

    [EmailAddress]
    public string? Email { get; set; }

    [StringLength(1000)]
    public string? Aciklama { get; set; }
}