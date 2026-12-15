using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using PatiCare.Models;
using PatiCare.Services;

namespace PatiCare.Controllers;

[Authorize(Roles = "Admin")]
public class HizmetlerController : Controller
{
    private readonly IHizmetService _hizmetService;

    // Dependency Injection
    public HizmetlerController(IHizmetService hizmetService)
    {
        _hizmetService = hizmetService;
    }

    // Tüm hizmetleri listeleme
    public async Task<IActionResult> Index()
    {
        var hizmetler = await _hizmetService.GetAllAsync();

        return View(hizmetler);
    }

    // Hizmet detaylarını görüntüleme
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hizmet = await _hizmetService.GetByIdAsync(id.Value);

        if (hizmet == null)
        {
            return NotFound();
        }

        return View(hizmet);
    }

    // Hizmet ekleme formunu görüntüleme
    public IActionResult Create()
    {
        return View();
    }

    // Yeni hizmet ekleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("HizmetAdi,SureDakika,Ucret,AktifMi")] Hizmet hizmet)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _hizmetService.CreateAsync(hizmet);

                return RedirectToAction(nameof(Index));
            }
            catch (ValidationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Hizmet kaydedilemedi.");
            }
        }

        return View(hizmet);
    }

    // Hizmet düzenleme formunu görüntüleme
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hizmet = await _hizmetService.GetByIdAsync(id.Value);

        if (hizmet == null)
        {
            return NotFound();
        }

        return View(hizmet);
    }

    // Mevcut hizmeti güncelleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("Id,HizmetAdi,SureDakika,Ucret,AktifMi")] Hizmet hizmet)
    {
        if (id != hizmet.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                bool sonuc = await _hizmetService.UpdateAsync(hizmet);

                if (!sonuc)
                {
                    return NotFound();
                }

                return RedirectToAction(nameof(Index));
            }
            catch (ValidationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (DbUpdateConcurrencyException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Hizmet başka bir işlem tarafından değiştirilmiş olabilir.");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Hizmet güncellenemedi.");
            }
        }

        return View(hizmet);
    }

    // Silme onay sayfasını görüntüleme
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hizmet = await _hizmetService.GetByIdAsync(id.Value);

        if (hizmet == null)
        {
            return NotFound();
        }

        return View(hizmet);
    }

    // Hizmet silme işlemi
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hizmet = await _hizmetService.GetByIdAsync(id.Value);

        if (hizmet == null)
        {
            return NotFound();
        }

        try
        {
            bool sonuc = await _hizmetService.DeleteAsync(id.Value);

            if (!sonuc)
            {
                ViewData["ErrorMessage"] =
                    "Hizmet silinemedi. Hizmet bir randevuya veya veterinere bağlı olabilir.";

                return View("Delete", hizmet);
            }

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            ViewData["ErrorMessage"] =
                "Veritabanı nedeniyle hizmet silinemedi.";

            return View("Delete", hizmet);
        }
    }
}