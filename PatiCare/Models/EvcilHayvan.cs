using System.ComponentModel.DataAnnotations;

namespace PatiCare.Models;

public class EvcilHayvan
{
    public int Id { get; set; }

    [Required]
    public string SahipId { get; set; } = string.Empty;

    public ApplicationUser Sahip { get; set; } = null!;

    [Required]
    [StringLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Tur { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Irk { get; set; }

    [DataType(DataType.Date)]
    public DateOnly DogumTarihi { get; set; }

    [Range(0.01, 1000)]
    public decimal Kilo { get; set; }

    [StringLength(500)]
    public string? FotografYolu { get; set; }
}