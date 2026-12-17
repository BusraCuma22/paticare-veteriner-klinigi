using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using PatiCare.DTOs;
using PatiCare.Models;
using PatiCare.Services;
using PatiCare.ViewModels;

namespace PatiCare.Controllers.Api;

[ApiController]
[Route("api/randevular")]
[Authorize(Roles = "Admin,Veteriner,Üye")]
public class RandevularApiController : ControllerBase
{
    private readonly IRandevuService _service;
    private readonly UserManager<ApplicationUser> _userManager;

    public RandevularApiController(
        IRandevuService service,
        UserManager<ApplicationUser> userManager)
    {
        _service = service;
        _userManager = userManager;
    }

    private static RandevuDto DtoOlustur(Randevu r)
    {
        return new RandevuDto(
            r.Id,
            r.EvcilHayvanId,
            r.EvcilHayvan.Ad,
            r.VeterinerId,
            r.Veteriner.ApplicationUser.Ad + " " +
            r.Veteriner.ApplicationUser.Soyad,
            r.HizmetId,
            r.Hizmet.HizmetAdi,
            r.BaslangicZamani,
            r.BitisZamani,
            r.SureDakika,
            r.Ucret,
            r.Durum.ToString(),
            r.Notlar);
    }

    private async Task<List<Randevu>> YetkiliRandevular(
        string userId)
    {
        if (User.IsInRole("Admin"))
            return await _service.GetAllAsync();

        if (User.IsInRole("Veteriner"))
            return await _service.GetByVeterinerAsync(userId);

        return await _service.GetBySahipAsync(userId);
    }

    // GET: api/randevular
    [HttpGet]
    public async Task<IActionResult> GetAll(
        DateOnly? tarih,
        RandevuDurumu? durum)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Unauthorized();

        if (durum.HasValue &&
            !Enum.IsDefined(durum.Value))
        {
            return BadRequest("Geçersiz randevu durumu.");
        }

        var randevular = await YetkiliRandevular(userId);

        var sorgu = randevular.AsEnumerable();

        if (tarih.HasValue)
        {
            sorgu = sorgu.Where(r =>
                DateOnly.FromDateTime(r.BaslangicZamani)
                    == tarih.Value);
        }

        if (durum.HasValue)
        {
            sorgu = sorgu.Where(r =>
                r.Durum == durum.Value);
        }

        return Ok(sorgu.Select(DtoOlustur).ToList());
    }

    // GET: api/randevular/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Unauthorized();

        var randevular = await YetkiliRandevular(userId);

        var randevu = randevular
            .FirstOrDefault(r => r.Id == id);

        if (randevu == null)
            return NotFound();

        return Ok(DtoOlustur(randevu));
    }

    // GET: api/randevular/uygun-saatler
    [HttpGet("uygun-saatler")]
    [Authorize(Roles = "Üye")]
    public async Task<IActionResult> UygunSaatler(
        int veterinerId,
        int hizmetId,
        DateOnly? tarih)
    {
        if (veterinerId <= 0 ||
            hizmetId <= 0 ||
            !tarih.HasValue)
        {
            return BadRequest("Geçersiz parametreler.");
        }

        var saatler = await _service.GetUygunSaatlerAsync(
            veterinerId,
            hizmetId,
            tarih.Value);

        return Ok(saatler.Select(
            s => s.ToString("HH:mm")));
    }

    // POST: api/randevular
    [HttpPost]
    [Authorize(Roles = "Üye")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [FromBody] RandevuRequestDto dto)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Unauthorized();

        var model = new RandevuCreateViewModel
        {
            EvcilHayvanId = dto.EvcilHayvanId,
            HizmetId = dto.HizmetId,
            VeterinerId = dto.VeterinerId,
            Tarih = dto.Tarih,
            Saat = dto.Saat,
            Notlar = dto.Notlar
        };

        try
        {
            var randevu = await _service.CreateAsync(
                model, userId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = randevu.Id },
                new
                {
                    randevu.Id,
                    randevu.BaslangicZamani,
                    randevu.BitisZamani,
                    randevu.Ucret,
                    Durum = randevu.Durum.ToString()
                });
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { mesaj = ex.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict("Randevu kaydedilemedi.");
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            return Conflict("İşlem tamamlanamadı.");
        }
    }

    // PUT: api/randevular/1
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Üye")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] RandevuRequestDto dto)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Unauthorized();

        var mevcut = await _service.GetByIdAsync(
            id, userId);

        if (mevcut == null)
            return NotFound();

        var model = new RandevuEditViewModel
        {
            Id = id,
            EvcilHayvanId = dto.EvcilHayvanId,
            HizmetId = dto.HizmetId,
            VeterinerId = dto.VeterinerId,
            Tarih = dto.Tarih,
            Saat = dto.Saat,
            Notlar = dto.Notlar
        };

        try
        {
            var sonuc = await _service.UpdateAsync(
                model, userId);

            if (!sonuc)
                return Conflict("Randevu güncellenemedi.");

            return NoContent();
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { mesaj = ex.Message });
        }
        catch (DbUpdateException)
        {
            return Conflict("Veritabanı hatası.");
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            return Conflict("İşlem tamamlanamadı.");
        }
    }

    // DELETE: api/randevular/1
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Üye")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User);

        if (userId == null)
            return Unauthorized();

        var mevcut = await _service.GetByIdAsync(
            id, userId);

        if (mevcut == null)
            return NotFound();

        try
        {
            var sonuc = await _service.CancelAsync(
                id, userId);

            if (!sonuc)
                return Conflict("Randevu iptal edilemedi.");

            return NoContent();
        }
        catch (DbUpdateException)
        {
            return Conflict("Veritabanı hatası.");
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            return Conflict("İşlem tamamlanamadı.");
        }
    }
}