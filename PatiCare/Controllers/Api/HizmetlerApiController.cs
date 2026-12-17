using Microsoft.AspNetCore.Mvc;
using PatiCare.DTOs;
using PatiCare.Services;

namespace PatiCare.Controllers.Api;

[ApiController]
[Route("api/hizmetler")]
public class HizmetlerApiController : ControllerBase
{
    private readonly IHizmetService _service;

    public HizmetlerApiController(IHizmetService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        string? arama,
        decimal? minUcret,
        decimal? maxUcret)
    {
        if (minUcret < 0 || maxUcret < 0 ||
            minUcret > maxUcret)
        {
            return BadRequest("Geçersiz ücret aralığı.");
        }

        var hizmetler = await _service.GetAllAsync();

        var sorgu = hizmetler
            .Where(h => h.AktifMi);

        if (!string.IsNullOrWhiteSpace(arama))
        {
            sorgu = sorgu.Where(h =>
                h.HizmetAdi.Contains(
                    arama,
                    StringComparison.OrdinalIgnoreCase));
        }

        if (minUcret.HasValue)
        {
            sorgu = sorgu.Where(h =>
                h.Ucret >= minUcret.Value);
        }

        if (maxUcret.HasValue)
        {
            sorgu = sorgu.Where(h =>
                h.Ucret <= maxUcret.Value);
        }

        var sonuc = sorgu.Select(h => new HizmetDto(
            h.Id,
            h.HizmetAdi,
            h.SureDakika,
            h.Ucret,
            h.AktifMi
        )).ToList();

        return Ok(sonuc);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var hizmet = await _service.GetByIdAsync(id);

        if (hizmet == null || !hizmet.AktifMi)
            return NotFound();

        return Ok(new HizmetDto(
            hizmet.Id,
            hizmet.HizmetAdi,
            hizmet.SureDakika,
            hizmet.Ucret,
            hizmet.AktifMi));
    }
}