using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using PatiCare.Data;
using PatiCare.Models;
using PatiCare.ViewModels;

namespace PatiCare.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        // Üye rolüne sahip kullanıcılar
        var uyeler = await _userManager.GetUsersInRoleAsync("Üye");

        // Yönetim paneli istatistikleri
        var model = new AdminDashboardViewModel
        {
            ToplamRandevu = await _context.Randevular
                .CountAsync(),

            AktifVeteriner = await _context.Veterinerler
                .CountAsync(v => v.AktifMi),

            KayitliHayvan = await _context.EvcilHayvanlar
                .CountAsync(),

            OnayBekleyenRandevu = await _context.Randevular
                .CountAsync(r =>
                    r.Durum == RandevuDurumu.OnayBekliyor),

            AktifHizmet = await _context.Hizmetler
                .CountAsync(h => h.AktifMi),

            TamamlananRandevu = await _context.Randevular
                .CountAsync(r =>
                    r.Durum == RandevuDurumu.Tamamlandi),

            ToplamUye = uyeler.Count,

            SonRandevular = await _context.Randevular
                .AsNoTracking()
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Veteriner)
                    .ThenInclude(v => v.ApplicationUser)
                .Include(r => r.Hizmet)
                .OrderByDescending(r => r.OlusturmaTarihi)
                .ThenByDescending(r => r.Id)
                .Take(5)
                .ToListAsync()
        };

        return View(model);
    }
}