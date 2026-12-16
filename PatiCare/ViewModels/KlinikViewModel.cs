using System.ComponentModel.DataAnnotations;

namespace PatiCare.ViewModels;

public class KlinikViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    [Display(Name = "Klinik Adı")]
    public string KlinikAdi { get; set; }
        = string.Empty;

    [Required]
    [StringLength(500)]
    [Display(Name = "Adres")]
    public string Adres { get; set; }
        = string.Empty;

    [Required]
    [Phone]
    [Display(Name = "Telefon")]
    public string Telefon { get; set; }
        = string.Empty;

    [EmailAddress]
    [Display(Name = "E-posta")]
    public string? Email { get; set; }

    [StringLength(1000)]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }
}