using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatiCare.Services;
using PatiCare.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace PatiCare.Controllers;

[Authorize(Roles = "Admin")]
public class KlinikController : Controller
{
    private readonly IKlinikService _klinikService;

    public KlinikController(IKlinikService klinikService)
    {
        _klinikService = klinikService;
    }

    // 1. Klinik bilgilerini görüntüleme
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = await _klinikService.GetKlinikAsync();

        return View(model);
    }

    // 2. Klinik bilgilerini kaydetme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        KlinikViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var sonuc = await _klinikService
                    .UpdateKlinikAsync(model);

                if (sonuc)
                {
                    TempData["SuccessMessage"] =
                        "Klinik bilgileri başarıyla kaydedildi.";

                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(
                    string.Empty,
                    "Geçersiz klinik bilgileri.");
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
                    "Klinik bilgileri kaydedilemedi.");
            }
        }

        return View(model);
    }

    // 3. Klinik çalışma saatlerini görüntüleme
    [HttpGet]
    public async Task<IActionResult> CalismaSaatleri()
    {
        var model = await _klinikService
            .GetCalismaSaatleriAsync();

        if (model == null)
        {
            TempData["ErrorMessage"] =
                "Önce klinik bilgilerini kaydediniz.";

            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }

    // 4. Klinik çalışma saatlerini kaydetme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CalismaSaatleri(
        KlinikCalismaSaatiViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var sonuc = await _klinikService
                    .UpdateCalismaSaatleriAsync(model);

                if (sonuc)
                {
                    TempData["SuccessMessage"] =
                        "Klinik çalışma saatleri güncellendi.";

                    return RedirectToAction(
                        nameof(CalismaSaatleri));
                }

                ModelState.AddModelError(
                    string.Empty,
                    "Çalışma günü veya saat bilgileri geçersiz.");
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Çalışma saatleri kaydedilemedi.");
            }
        }

        var guncelModel = await _klinikService
            .GetCalismaSaatleriAsync();

        if (guncelModel == null)
        {
            return RedirectToAction(nameof(Index));
        }

        // Hatalı gönderimden sonra güvenli verileri gösterme
        ModelState.Clear();

        ModelState.AddModelError(
            string.Empty,
            "Bilgiler kaydedilemedi. Gün ve saatleri kontrol ediniz.");

        return View(guncelModel);
    }
}