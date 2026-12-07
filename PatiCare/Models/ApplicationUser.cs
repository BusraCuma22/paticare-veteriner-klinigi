using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace PatiCare.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(50)]
    public string Ad { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Soyad { get; set; } = string.Empty;

    public DateTime KayitTarihi { get; set; } = DateTime.UtcNow;
}