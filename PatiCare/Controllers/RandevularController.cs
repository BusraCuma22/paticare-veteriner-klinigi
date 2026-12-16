using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using PatiCare.Models;
using PatiCare.Services;
using PatiCare.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace PatiCare.Controllers;

[Authorize(Roles = "Admin,Veteriner,Üye")]
public class RandevularController : Controller
{
    private readonly IRandevuService _randevuService;
    private readonly UserManager<ApplicationUser> _userManager;

    public RandevularController(
        IRandevuService randevuService,
        UserManager<ApplicationUser> userManager)
    {
        _randevuService = randevuService;
        _userManager = userManager;
    }

    // 1. Randevuları listeleme
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
        {
            return Challenge();
        }

        if (User.IsInRole("Admin"))
        {
            return View(
                await _randevuService.GetAllAsync());
        }

        if (User.IsInRole("Veteriner"))
        {
            return View(
                await _randevuService
                    .GetByVeterinerAsync(userId));
        }

        return View(
            await _randevuService.GetBySahipAsync(userId));
    }

    // 2. Randevu oluşturma formu
    [HttpGet]
    [Authorize(Roles = "Üye")]
    public async Task<IActionResult> Create()
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
        {
            return Challenge();
        }

        var model = await _randevuService
            .GetCreateModelAsync(userId);

        return View(model);
    }

    // 3. Yeni randevu kaydetme
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Üye")]
    public async Task<IActionResult> Create(
        [Bind("EvcilHayvanId,HizmetId,VeterinerId,Tarih,Saat,Notlar")]
        RandevuCreateViewModel model)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
        {
            return Challenge();
        }

        if (ModelState.IsValid)
        {
            try
            {
                await _randevuService
                    .CreateAsync(model, userId);

                TempData["SuccessMessage"] =
                    "Randevunuz başarıyla oluşturuldu. " +
                    "Onay bekleniyor.";

                return RedirectToAction(nameof(Index));
            }
            catch (ValidationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("",
                    "Randevu kaydedilemedi. " +
                    "Lütfen tekrar deneyiniz.");
            }
            catch (SqliteException)
            {
                ModelState.AddModelError("",
                    "Veritabanı işlemi tamamlanamadı. " +
                    "Lütfen tekrar deneyiniz.");
            }
        }

        model = await _randevuService
            .GetCreateModelAsync(userId, model);

        return View(model);
    }

    // 4. Hizmete uygun veterinerleri getirme
    [HttpGet]
    [Authorize(Roles = "Üye")]
    public async Task<IActionResult> UygunVeterinerler(
        int hizmetId)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
        {
            return Challenge();
        }

        if (hizmetId <= 0)
        {
            return BadRequest();
        }

        var model = await _randevuService
            .GetCreateModelAsync(
                userId,
                new RandevuCreateViewModel
                {
                    HizmetId = hizmetId
                });

        if (!model.Hizmetler.Any(h =>
            h.Value == hizmetId.ToString()))
        {
            return NotFound();
        }

        return Json(model.Veterinerler.Select(v => new
        {
            id = v.Value,
            ad = v.Text
        }));
    }

    // 5. Uygun randevu saatlerini getirme
    [HttpGet]
    [Authorize(Roles = "Üye")]
    public async Task<IActionResult> UygunSaatler(
        int veterinerId,
        int hizmetId,
        DateOnly? tarih)
    {
        if (!ModelState.IsValid ||
            veterinerId <= 0 ||
            hizmetId <= 0 ||
            !tarih.HasValue)
        {
            return BadRequest();
        }

        var saatler = await _randevuService
            .GetUygunSaatlerAsync(
                veterinerId,
                hizmetId,
                tarih.Value);

        return Json(saatler.Select(s =>
            s.ToString("HH:mm")));
    }

    // 6. Randevu detayları
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
        {
            return Challenge();
        }

        Randevu? randevu;

        if (User.IsInRole("Admin"))
        {
            var randevular = await _randevuService
                .GetAllAsync();

            randevu = randevular
                .FirstOrDefault(r => r.Id == id);
        }
        else if (User.IsInRole("Veteriner"))
        {
            var randevular = await _randevuService
                .GetByVeterinerAsync(userId);

            randevu = randevular
                .FirstOrDefault(r => r.Id == id);
        }
        else
        {
            randevu = await _randevuService
                .GetByIdAsync(id, userId);
        }

        if (randevu == null)
        {
            return NotFound();
        }

        return View(randevu);
    }

    // 7. Randevu iptal etme
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Üye")]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
        {
            return Challenge();
        }

        var randevu = await _randevuService
            .GetByIdAsync(id, userId);

        if (randevu == null)
        {
            return NotFound();
        }

        try
        {
            var sonuc = await _randevuService
                .CancelAsync(id, userId);

            if (sonuc)
            {
                TempData["SuccessMessage"] =
                    "Randevu başarıyla iptal edildi.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Bu randevu iptal edilemez.";
            }
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] =
                "Randevu iptal edilemedi.";
        }
        catch (SqliteException)
        {
            TempData["ErrorMessage"] =
                "Veritabanı işlemi tamamlanamadı.";
        }

        return RedirectToAction(nameof(Index));
    }

    // 8. Randevu durumunu güncelleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> UpdateDurum(
        int id,
        RandevuDurumu yeniDurum)
    {
        if (!ModelState.IsValid ||
            !Enum.IsDefined(yeniDurum))
        {
            return BadRequest();
        }

        var userId = _userManager.GetUserId(User);

        if (userId == null)
        {
            return Challenge();
        }

        var isAdmin = User.IsInRole("Admin");

        try
        {
            var sonuc = await _randevuService
                .UpdateDurumAsync(
                    id,
                    yeniDurum,
                    userId,
                    isAdmin);

            if (sonuc)
            {
                TempData["SuccessMessage"] =
                    "Randevu durumu güncellendi.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Randevu durumu güncellenemedi.";
            }
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] =
                "Randevu durumu kaydedilemedi.";
        }
        catch (SqliteException)
        {
            TempData["ErrorMessage"] =
                "Veritabanı işlemi tamamlanamadı.";
        }

        return RedirectToAction(nameof(Index));
    }
    // Randevu düzenleme sayfası
    [HttpGet]
    [Authorize(Roles = "Üye")]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        var randevu = await _randevuService
            .GetByIdAsync(id, userId);

        if (randevu == null)
            return NotFound();

        if (randevu.BaslangicZamani <= DateTime.Now ||
            (randevu.Durum != RandevuDurumu.OnayBekliyor &&
             randevu.Durum != RandevuDurumu.Onaylandi))
        {
            return BadRequest();
        }

        var model = new RandevuEditViewModel
        {
            Id = randevu.Id,
            EvcilHayvanId = randevu.EvcilHayvanId,
            HizmetId = randevu.HizmetId,
            VeterinerId = randevu.VeterinerId,

            Tarih = DateOnly.FromDateTime(
                randevu.BaslangicZamani),

            Saat = TimeOnly.FromDateTime(
                randevu.BaslangicZamani),

            Notlar = randevu.Notlar
        };

        await _randevuService
            .GetCreateModelAsync(userId, model);

        return View(model);
    }

    // Randevu güncelleme
    [HttpPost]
    [Authorize(Roles = "Üye")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,EvcilHayvanId,HizmetId,VeterinerId,Tarih,Saat,Notlar")]
    RandevuEditViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        var randevu = await _randevuService
            .GetByIdAsync(id, userId);

        if (randevu == null)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var result = await _randevuService
                    .UpdateAsync(model, userId);

                if (result)
                {
                    TempData["SuccessMessage"] =
                        "Randevu güncellendi. Onay bekleniyor.";

                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(
                    string.Empty,
                    "Randevu güncellenemedi.");
            }
            catch (ValidationException ex)
            {
                ModelState.AddModelError(
                    string.Empty, ex.Message);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Veritabanı hatası oluştu.");
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "İşlem tamamlanamadı. Tekrar deneyiniz.");
            }
        }

        await _randevuService
            .GetCreateModelAsync(userId, model);

        return View(model);
    }

    // Düzenleme için uygun saatleri getirme
    [HttpGet]
    [Authorize(Roles = "Üye")]
    public async Task<IActionResult> DuzenlemeUygunSaatler(
        int id,
        int veterinerId,
        int hizmetId,
        DateOnly? tarih)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        var randevu = await _randevuService
            .GetByIdAsync(id, userId);

        if (randevu == null)
            return NotFound();

        if (randevu.BaslangicZamani <= DateTime.Now ||
            (randevu.Durum != RandevuDurumu.OnayBekliyor &&
             randevu.Durum != RandevuDurumu.Onaylandi))
        {
            return BadRequest();
        }

        if (!tarih.HasValue ||
            veterinerId <= 0 ||
            hizmetId <= 0)
        {
            return BadRequest();
        }

        var saatler = await _randevuService
            .GetUygunSaatlerAsync(
                veterinerId,
                hizmetId,
                tarih.Value,
                id);

        return Json(saatler.Select(
            s => s.ToString("HH:mm")));
    }
}