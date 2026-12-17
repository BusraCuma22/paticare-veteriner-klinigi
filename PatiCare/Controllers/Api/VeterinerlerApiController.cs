using Microsoft.AspNetCore.Mvc;
using PatiCare.DTOs;
using PatiCare.Services;

namespace PatiCare.Controllers.Api;

[ApiController]
[Route("api/veterinerler")]
public class VeterinerlerApiController : ControllerBase
{
    private readonly IVeterinerService _service;

    public VeterinerlerApiController(
        IVeterinerService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        string? uzmanlik,
        int? minDeneyim)
    {
        if (minDeneyim < 0)
            return BadRequest("Geçersiz deneyim yılı.");

        var veterinerler = await _service.GetAllAsync();

        var sorgu = veterinerler
            .Where(v => v.AktifMi);

        if (!string.IsNullOrWhiteSpace(uzmanlik))
        {
            sorgu = sorgu.Where(v =>
                v.UzmanlikAlani.Contains(
                    uzmanlik,
                    StringComparison.OrdinalIgnoreCase));
        }

        if (minDeneyim.HasValue)
        {
            sorgu = sorgu.Where(v =>
                v.DeneyimYili >= minDeneyim.Value);
        }

        var sonuc = sorgu.Select(v => new VeterinerDto(
            v.Id,
            v.ApplicationUser.Ad + " " +
            v.ApplicationUser.Soyad,
            v.UzmanlikAlani,
            v.DeneyimYili
        )).ToList();

        return Ok(sonuc);
    }
}