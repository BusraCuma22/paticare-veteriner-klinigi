using System.ComponentModel.DataAnnotations;

namespace PatiCare.ViewModels;

public class VeterinerSifreViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Yeni şifre zorunludur.")]
    [StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    [Display(Name = "Yeni Şifre")]
    public string YeniSifre { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Compare(nameof(YeniSifre),
        ErrorMessage = "Şifreler eşleşmiyor.")]
    [Display(Name = "Yeni Şifre Tekrar")]
    public string YeniSifreTekrar { get; set; } = string.Empty;
}