using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using PatiCare.Models;
using PatiCare.Services;
using PatiCare.ViewModels;

namespace PatiCare.Controllers;

[Authorize(Roles = "Admin,Veteriner,Üye")]
public class AsiKayitlariController : Controller
{
    private readonly IAsiKaydiService _service;
    private readonly UserManager<ApplicationUser> _userManager;

    public AsiKayitlariController(
        IAsiKaydiService service,
        UserManager<ApplicationUser> userManager)
    {
        _service = service;
        _userManager = userManager;
    }

    private string RolGetir()
    {
        if (User.IsInRole("Admin"))
            return "Admin";

        if (User.IsInRole("Veteriner"))
            return "Veteriner";

        return "Üye";
    }

    // GET: Aşı kayıtları
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        return View(await _service.GetAllAsync(
            userId, RolGetir()));
    }

    // GET: Aşı detayları
    public async Task<IActionResult> Details(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        var kayit = await _service.GetByIdAsync(
            id, userId, RolGetir());

        if (kayit == null)
            return NotFound();

        return View(kayit);
    }

    // GET: Yeni aşı kaydı
    [HttpGet]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Create()
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        var model = await _service.GetFormAsync(
            userId, RolGetir());

        return View("Form", model);
    }

    // POST: Yeni aşı kaydı
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Create(
        [Bind("EvcilHayvanId,VeterinerId,AsiAdi,AsiTarihi,SonrakiDozTarihi,Notlar")]
        AsiKaydiViewModel model)
    {
        model.Id = 0;

        return await Kaydet(model);
    }

    // GET: Aşı düzenleme
    [HttpGet]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        var kayit = await _service.GetByIdAsync(
            id, userId, RolGetir());

        if (kayit == null)
            return NotFound();

        var model = new AsiKaydiViewModel
        {
            Id = kayit.Id,
            EvcilHayvanId = kayit.EvcilHayvanId,
            VeterinerId = kayit.VeterinerId,
            AsiAdi = kayit.AsiAdi,
            AsiTarihi = kayit.AsiTarihi,
            SonrakiDozTarihi = kayit.SonrakiDozTarihi,
            Notlar = kayit.Notlar
        };

        await _service.GetFormAsync(
            userId, RolGetir(), model);

        return View("Form", model);
    }

    // POST: Aşı güncelleme
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,EvcilHayvanId,VeterinerId,AsiAdi,AsiTarihi,SonrakiDozTarihi,Notlar")]
        AsiKaydiViewModel model)
    {
        if (id <= 0 || id != model.Id)
            return BadRequest();

        return await Kaydet(model);
    }

    // Ortak kayıt işlemi
    private async Task<IActionResult> Kaydet(
        AsiKaydiViewModel model)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        if (ModelState.IsValid)
        {
            try
            {
                var sonuc = await _service.SaveAsync(
                    model, userId, RolGetir());

                if (!sonuc)
                    return NotFound();

                TempData["SuccessMessage"] =
                    "Aşı kaydı başarıyla kaydedildi.";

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
                    "Veritabanı hatası oluştu.");
            }
            catch (Microsoft.Data.Sqlite.SqliteException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "İşlem tamamlanamadı. Tekrar deneyiniz.");
            }
        }

        await _service.GetFormAsync(
            userId, RolGetir(), model);

        return View("Form", model);
    }

    // POST: Aşı kaydını silme
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Veteriner")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Challenge();

        try
        {
            var sonuc = await _service.DeleteAsync(
                id, userId, RolGetir());

            if (!sonuc)
                return NotFound();

            TempData["SuccessMessage"] =
                "Aşı kaydı silindi.";
        }
        catch (DbUpdateException)
        {
            TempData["ErrorMessage"] =
                "Aşı kaydı silinemedi.";
        }

        return RedirectToAction(nameof(Index));
    }
}