using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PatiCare.Models;
using PatiCare.Services;
using PatiCare.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace PatiCare.Controllers;

[Authorize(Roles = "Üye")]
public class EvcilHayvanlarController : Controller
{
    private readonly IEvcilHayvanService _evcilHayvanService;

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IFotografService _fotografService;

    public EvcilHayvanlarController(
     IEvcilHayvanService evcilHayvanService,
     UserManager<ApplicationUser> userManager,
     IFotografService fotografService)
    {
        _evcilHayvanService = evcilHayvanService;
        _userManager = userManager;
        _fotografService = fotografService;
    }

    // 1. Kullanıcının evcil hayvanlarını listeleme
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId == null)
        {
            return Challenge();
        }

        var hayvanlar = await _evcilHayvanService
            .GetAllAsync(sahipId);

        return View(hayvanlar);
    }

    // 2. Evcil hayvan detaylarını görüntüleme
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId == null)
        {
            return Challenge();
        }

        var hayvan = await _evcilHayvanService
            .GetByIdAsync(id, sahipId);

        if (hayvan == null)
        {
            return NotFound();
        }

        return View(hayvan);
    }

    // 3. Yeni evcil hayvan formu
    [HttpGet]
    public IActionResult Create()
    {
        return View(new EvcilHayvanViewModel());
    }

    // 4. Yeni evcil hayvan kaydetme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        EvcilHayvanViewModel model)
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId == null)
        {
            return Challenge();
        }

        if (ModelState.IsValid)
        {
            try
            {
                await _evcilHayvanService
                    .CreateAsync(model, sahipId);

                TempData["SuccessMessage"] =
                    "Evcil hayvan başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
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
                    "Evcil hayvan kaydedilemedi.");
            }
        }

        return View(model);
    }

    // 5. Evcil hayvan düzenleme formu
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId == null)
        {
            return Challenge();
        }

        var hayvan = await _evcilHayvanService
            .GetByIdAsync(id, sahipId);

        if (hayvan == null)
        {
            return NotFound();
        }

        var model = new EvcilHayvanViewModel
        {
            Id = hayvan.Id,
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo,
            MevcutFotografYolu = hayvan.FotografYolu
        };

        return View(model);
    }

    // 6. Evcil hayvan bilgilerini güncelleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id, EvcilHayvanViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var sahipId = _userManager.GetUserId(User);

        if (sahipId == null)
        {
            return Challenge();
        }

        var hayvan = await _evcilHayvanService
            .GetByIdAsync(id, sahipId);

        if (hayvan == null)
        {
            return NotFound();
        }

        model.MevcutFotografYolu = hayvan.FotografYolu;

        ModelState.Remove(nameof(model.MevcutFotografYolu));

        if (ModelState.IsValid)
        {
            try
            {
                var sonuc = await _evcilHayvanService
                    .UpdateAsync(model, sahipId);

                if (!sonuc)
                {
                    return NotFound();
                }

                TempData["SuccessMessage"] =
                    "Evcil hayvan bilgileri güncellendi.";

                return RedirectToAction(nameof(Index));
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
                    "Evcil hayvan güncellenemedi.");
            }
            catch (IOException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Fotoğraf kaydedilemedi.");
            }
            catch (UnauthorizedAccessException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Fotoğraf klasörüne erişilemedi.");
            }
        }

        return View(model);
    }

    // 7. Evcil hayvan silme onay sayfası
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId == null)
        {
            return Challenge();
        }

        var hayvan = await _evcilHayvanService
            .GetByIdAsync(id, sahipId);

        if (hayvan == null)
        {
            return NotFound();
        }

        return View(hayvan);
    }

    // 8. Evcil hayvan silme işlemi
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId == null)
        {
            return Challenge();
        }

        var hayvan = await _evcilHayvanService
            .GetByIdAsync(id, sahipId);

        if (hayvan == null)
        {
            return NotFound();
        }

        try
        {
            var sonuc = await _evcilHayvanService
                .DeleteAsync(id, sahipId);

            if (sonuc)
            {
                TempData["SuccessMessage"] =
                    "Evcil hayvan başarıyla silindi.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                string.Empty,
                "Bağlı kayıtlar nedeniyle evcil hayvan silinemedi.");
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Evcil hayvan silinemedi.");
        }

        return View("Delete", hayvan);
    }
    // Evcil hayvan fotoğrafını güvenli şekilde görüntüleme
    [HttpGet]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Fotograf(int id)
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId == null)
        {
            return Challenge();
        }

        var hayvan = await _evcilHayvanService
            .GetByIdAsync(id, sahipId);

        if (hayvan == null)
        {
            return NotFound();
        }

        var dosyaYolu = _fotografService
            .DosyaYoluGetir(hayvan.FotografYolu);

        if (dosyaYolu == null)
        {
            return NotFound();
        }

        var contentType =
            Path.GetExtension(dosyaYolu) == ".png"
                ? "image/png"
                : "image/jpeg";

        Response.Headers["X-Content-Type-Options"] = "nosniff";

        return PhysicalFile(dosyaYolu, contentType);
    }
}