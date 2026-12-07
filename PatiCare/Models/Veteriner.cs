using System.ComponentModel.DataAnnotations;

namespace PatiCare.Models;

public class Veteriner
{
    public int Id { get; set; }

    [Required]
    public string ApplicationUserId { get; set; } = string.Empty;

    public ApplicationUser ApplicationUser { get; set; } = null!;

    [Required]
    [StringLength(150)]
    public string UzmanlikAlani { get; set; } = string.Empty;

    [Range(0, 70)]
    public int DeneyimYili { get; set; }

    [StringLength(1000)]
    public string? Aciklama { get; set; }

    public bool AktifMi { get; set; } = true;
}