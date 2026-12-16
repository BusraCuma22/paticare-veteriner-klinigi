using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PatiCare.ViewModels;

public class RandevuCreateViewModel
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Lütfen evcil hayvan seçiniz.")]
    [Display(Name = "Evcil Hayvan")]
    public int EvcilHayvanId { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Lütfen hizmet seçiniz.")]
    [Display(Name = "Hizmet")]
    public int HizmetId { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Lütfen veteriner seçiniz.")]
    [Display(Name = "Veteriner")]
    public int VeterinerId { get; set; }

    [Required(ErrorMessage = "Randevu tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Randevu Tarihi")]
    public DateOnly? Tarih { get; set; }

    [Required(ErrorMessage = "Randevu saati zorunludur.")]
    [DataType(DataType.Time)]
    [Display(Name = "Randevu Saati")]
    public TimeOnly? Saat { get; set; }

    [StringLength(500)]
    [Display(Name = "Notlar")]
    public string? Notlar { get; set; }

    public List<SelectListItem> EvcilHayvanlar { get; set; }
        = new();

    public List<SelectListItem> Hizmetler { get; set; }
        = new();

    public List<SelectListItem> Veterinerler { get; set; }
        = new();
}