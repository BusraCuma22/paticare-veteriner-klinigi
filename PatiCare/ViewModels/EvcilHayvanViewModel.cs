using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace PatiCare.ViewModels;

public class EvcilHayvanViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Hayvan adı zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Hayvan Adı")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hayvan türü zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Tür")]
    public string Tur { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Irk")]
    public string? Irk { get; set; }

    [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Doğum Tarihi")]
    public DateOnly? DogumTarihi { get; set; }

    [Range(0.01, 1000,
        ErrorMessage = "Kilo 0.01 ile 1000 arasında olmalıdır.")]
    [Display(Name = "Kilo (kg)")]
    public decimal Kilo { get; set; }

    [Display(Name = "Hayvan Fotoğrafı")]
    public IFormFile? Fotograf { get; set; }

    public string? MevcutFotografYolu { get; set; }
}