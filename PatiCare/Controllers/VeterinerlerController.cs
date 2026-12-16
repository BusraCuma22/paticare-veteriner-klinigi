using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using PatiCare.Services;
using PatiCare.ViewModels;

namespace PatiCare.Controllers;

[Authorize(Roles = "Admin")]
public class VeterinerlerController : Controller
{
    private readonly IVeterinerService _veterinerService;

    public VeterinerlerController(
        IVeterinerService veterinerService)
    {
        _veterinerService = veterinerService;
    }

    // Veterinerleri listeleme
    public async Task<IActionResult> Index()
    {
        var veterinerler =
            await _veterinerService.GetAllAsync();

        return View(veterinerler);
    }

    // Veteriner detaylarını gösterme
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veteriner =
            await _veterinerService.GetByIdAsync(id.Value);

        if (veteriner == null)
        {
            return NotFound();
        }

        return View(veteriner);
    }

    // Veteriner ekleme formu
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // Yeni veteriner kaydetme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        VeterinerCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var sonuc =
                await _veterinerService.CreateAsync(model);

            if (sonuc.Succeeded)
            {
                TempData["SuccessMessage"] =
                    "Veteriner başarıyla oluşturuldu.";

                return RedirectToAction(nameof(Index));
            }

            foreach (var hata in sonuc.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    hata.Description);
            }
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(
                string.Empty,
                ex.Message);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Veteriner kaydedilemedi.");
        }

        return View(model);
    }
    // Veteriner düzenleme formu
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veteriner =
            await _veterinerService.GetByIdAsync(id.Value);

        if (veteriner == null)
        {
            return NotFound();
        }

        var model = new VeterinerEditViewModel
        {
            Id = veteriner.Id,
            Ad = veteriner.ApplicationUser.Ad,
            Soyad = veteriner.ApplicationUser.Soyad,
            UzmanlikAlani = veteriner.UzmanlikAlani,
            DeneyimYili = veteriner.DeneyimYili,
            Aciklama = veteriner.Aciklama,
            AktifMi = veteriner.AktifMi
        };

        return View(model);
    }

    // Veteriner bilgilerini güncelleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id, VeterinerEditViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var sonuc =
                await _veterinerService.UpdateAsync(model);

            if (!sonuc)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] =
                "Veteriner bilgileri başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(
                string.Empty,
                ex.Message);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Veteriner bilgileri güncellenemedi.");
        }

        return View(model);
    }
    // Veteriner silme onay sayfası
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veteriner =
            await _veterinerService.GetByIdAsync(id.Value);

        if (veteriner == null)
        {
            return NotFound();
        }

        return View(veteriner);
    }

    // Veteriner silme işlemi
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var veteriner =
            await _veterinerService.GetByIdAsync(id);

        if (veteriner == null)
        {
            return NotFound();
        }

        try
        {
            var sonuc =
                await _veterinerService.DeleteAsync(id);

            if (sonuc.Succeeded)
            {
                TempData["SuccessMessage"] =
                    "Veteriner başarıyla silindi.";

                return RedirectToAction(nameof(Index));
            }

            foreach (var hata in sonuc.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    hata.Description);
            }
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Veteriner silinemedi.");
        }

        return View("Delete", veteriner);
    }
    // Veterinerin hizmetlerini görüntüleme
    [HttpGet]
    public async Task<IActionResult> Hizmetler(int id)
    {
        var model = await _veterinerService
            .GetHizmetlerAsync(id);

        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }

    // Veterinerin hizmetlerini güncelleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Hizmetler(
        int id,
        VeterinerHizmetViewModel model)
    {
        if (id != model.VeterinerId)
        {
            return BadRequest();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var sonuc = await _veterinerService
                    .UpdateHizmetlerAsync(model);

                if (sonuc)
                {
                    TempData["SuccessMessage"] =
                        "Veteriner hizmetleri başarıyla güncellendi.";

                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(
                    string.Empty,
                    "Geçersiz veteriner veya hizmet seçimi.");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Hizmetler güncellenemedi.");
            }
        }

        var guncelModel = await _veterinerService
            .GetHizmetlerAsync(id);

        if (guncelModel == null)
        {
            return NotFound();
        }

        return View(guncelModel);
    }
    // Veterinerin çalışma saatlerini görüntüleme
    [HttpGet]
    public async Task<IActionResult> CalismaSaatleri(int id)
    {
        var model = await _veterinerService
            .GetCalismaSaatleriAsync(id);

        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }

    // Veterinerin çalışma saatlerini güncelleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CalismaSaatleri(
        int id,
        VeterinerCalismaSaatiViewModel model)
    {
        if (id != model.VeterinerId)
        {
            return BadRequest();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var sonuc = await _veterinerService
                    .UpdateCalismaSaatleriAsync(model);

                if (sonuc)
                {
                    TempData["SuccessMessage"] =
                        "Çalışma saatleri başarıyla güncellendi.";

                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(
                    string.Empty,
                    "Çalışma günü veya saat bilgileri geçersiz.");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Çalışma saatleri güncellenemedi.");
            }
        }

        var guncelModel = await _veterinerService
            .GetCalismaSaatleriAsync(id);

        if (guncelModel == null)
        {
            return NotFound();
        }

        return View(guncelModel);
    }
    // Şifre sıfırlama sayfasını açma
    [HttpGet]
    public async Task<IActionResult> SifreSifirla(int id)
    {
        var veteriner = await _veterinerService.GetByIdAsync(id);

        if (veteriner == null)
        {
            return NotFound();
        }

        var model = new VeterinerSifreViewModel
        {
            Id = id
        };

        return View(model);
    }

    // Yeni şifreyi kaydetme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SifreSifirla(
        int id, VeterinerSifreViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            var result = await _veterinerService
                .ResetPasswordAsync(model);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] =
                    "Veteriner şifresi başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    string.Empty, error.Description);
            }
        }
        catch (ValidationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
        }

        return View(model);
    }
}