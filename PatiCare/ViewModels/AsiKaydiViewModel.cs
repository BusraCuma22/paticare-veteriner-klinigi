using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PatiCare.ViewModels;

public class AsiKaydiViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    [Display(Name = "Evcil Hayvan")]
    public int EvcilHayvanId { get; set; }

    [Range(1, int.MaxValue)]
    [Display(Name = "Veteriner")]
    public int VeterinerId { get; set; }

    [Required]
    [StringLength(150)]
    [Display(Name = "Aşı Adı")]
    public string AsiAdi { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Aşı Tarihi")]
    public DateOnly? AsiTarihi { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Sonraki Doz Tarihi")]
    public DateOnly? SonrakiDozTarihi { get; set; }

    [StringLength(1000)]
    public string? Notlar { get; set; }

    public List<SelectListItem> Hayvanlar { get; set; } = new();

    public List<SelectListItem> Veterinerler { get; set; } = new();
}