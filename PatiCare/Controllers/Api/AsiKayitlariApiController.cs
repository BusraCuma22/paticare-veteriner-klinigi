using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PatiCare.DTOs;
using PatiCare.Models;
using PatiCare.Services;

namespace PatiCare.Controllers.Api;

[ApiController]
[Route("api/asikayitlari")]
[Authorize(Roles = "Admin,Veteriner,Üye")]
public class AsiKayitlariApiController : ControllerBase
{
    private readonly IAsiKaydiService _service;
    private readonly UserManager<ApplicationUser> _userManager;

    public AsiKayitlariApiController(
        IAsiKaydiService service,
        UserManager<ApplicationUser> userManager)
    {
        _service = service;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        int? evcilHayvanId,
        bool? yaklasanDozlar)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Unauthorized();

        string role = User.IsInRole("Admin")
            ? "Admin"
            : User.IsInRole("Veteriner")
                ? "Veteriner"
                : "Üye";

        var kayitlar = await _service.GetAllAsync(
            userId, role);

        var sorgu = kayitlar.AsEnumerable();

        if (evcilHayvanId.HasValue)
        {
            sorgu = sorgu.Where(a =>
                a.EvcilHayvanId == evcilHayvanId.Value);
        }

        if (yaklasanDozlar == true)
        {
            var bugun = DateOnly.FromDateTime(
                DateTime.Today);

            sorgu = sorgu.Where(a =>
                a.SonrakiDozTarihi.HasValue &&
                a.SonrakiDozTarihi.Value >= bugun &&
                a.SonrakiDozTarihi.Value <= bugun.AddDays(7));
        }

        var sonuc = sorgu.Select(a => new AsiKaydiDto(
            a.Id,
            a.EvcilHayvanId,
            a.EvcilHayvan.Ad,
            a.AsiAdi,
            a.AsiTarihi,
            a.SonrakiDozTarihi,
            a.Veteriner.ApplicationUser.Ad + " " +
            a.Veteriner.ApplicationUser.Soyad
        )).ToList();

        return Ok(sonuc);
    }
}