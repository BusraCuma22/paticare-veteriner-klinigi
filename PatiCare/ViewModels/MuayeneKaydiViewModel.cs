using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PatiCare.ViewModels;

public class MuayeneKaydiViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue)]
    [Display(Name = "Randevu")]
    public int RandevuId { get; set; }

    [Required]
    [StringLength(1000)]
    [Display(Name = "Teşhis")]
    public string Teshis { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Tedavi { get; set; }

    [StringLength(2000)]
    [Display(Name = "Muayene Notları")]
    public string? MuayeneNotlari { get; set; }

    [StringLength(1000)]
    [Display(Name = "Öneriler")]
    public string? Oneriler { get; set; }

    public List<SelectListItem> Randevular { get; set; } = new();
}