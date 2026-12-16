using Microsoft.EntityFrameworkCore;
using PatiCare.Data;
using PatiCare.Models;
using PatiCare.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace PatiCare.Services;

public class EvcilHayvanService : IEvcilHayvanService
{
    private readonly ApplicationDbContext _context;
    private readonly IFotografService _fotografService;

    public EvcilHayvanService(
        ApplicationDbContext context,
        IFotografService fotografService)
    {
        _context = context;
        _fotografService = fotografService;
    }

    // 1. Evcil hayvanları listeleme
    public async Task<List<EvcilHayvan>> GetAllAsync(
        string sahipId)
    {
        return await _context.EvcilHayvanlar
            .Where(e => e.SahipId == sahipId)
            .OrderBy(e => e.Ad)
            .ToListAsync();
    }

    // 2. Evcil hayvan bilgilerini getirme
    public async Task<EvcilHayvan?> GetByIdAsync(
        int id, string sahipId)
    {
        return await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(e =>
                e.Id == id &&
                e.SahipId == sahipId);
    }

    // 3. Yeni evcil hayvan oluşturma
    public async Task CreateAsync(
        EvcilHayvanViewModel model, string sahipId)
    {
        VerileriDogrula(model);

        var fotografYolu = await _fotografService
            .KaydetAsync(model.Fotograf);

        try
        {
            var evcilHayvan = new EvcilHayvan
            {
                SahipId = sahipId,
                Ad = model.Ad.Trim(),
                Tur = model.Tur.Trim(),
                Irk = model.Irk?.Trim(),
                DogumTarihi = model.DogumTarihi!.Value,
                Kilo = model.Kilo,
                FotografYolu = fotografYolu
            };

            _context.EvcilHayvanlar.Add(evcilHayvan);

            await _context.SaveChangesAsync();
        }
        catch
        {
            _fotografService.Sil(fotografYolu);
            throw;
        }
    }

    // 4. Evcil hayvan bilgilerini güncelleme
    public async Task<bool> UpdateAsync(
        EvcilHayvanViewModel model, string sahipId)
    {
        var evcilHayvan = await GetByIdAsync(
            model.Id, sahipId);

        if (evcilHayvan == null)
        {
            return false;
        }

        VerileriDogrula(model);

        var eskiFotograf = evcilHayvan.FotografYolu;

        var yeniFotograf = await _fotografService
            .KaydetAsync(model.Fotograf);

        try
        {
            evcilHayvan.Ad = model.Ad.Trim();
            evcilHayvan.Tur = model.Tur.Trim();
            evcilHayvan.Irk = model.Irk?.Trim();

            evcilHayvan.DogumTarihi =
                model.DogumTarihi!.Value;

            evcilHayvan.Kilo = model.Kilo;

            if (yeniFotograf != null)
            {
                evcilHayvan.FotografYolu = yeniFotograf;
            }

            await _context.SaveChangesAsync();
        }
        catch
        {
            _fotografService.Sil(yeniFotograf);
            evcilHayvan.FotografYolu = eskiFotograf;
            throw;
        }

        if (yeniFotograf != null)
        {
            _fotografService.Sil(eskiFotograf);
        }

        return true;
    }

    // 5. Evcil hayvan silme
    public async Task<bool> DeleteAsync(
        int id, string sahipId)
    {
        var evcilHayvan = await GetByIdAsync(
            id, sahipId);

        if (evcilHayvan == null)
        {
            return false;
        }

        var randevuVar = await _context.Randevular
            .AnyAsync(r => r.EvcilHayvanId == id);

        var asiKaydiVar = await _context.AsiKayitlari
            .AnyAsync(a => a.EvcilHayvanId == id);

        if (randevuVar || asiKaydiVar)
        {
            return false;
        }

        var fotografYolu = evcilHayvan.FotografYolu;

        _context.EvcilHayvanlar.Remove(evcilHayvan);

        await _context.SaveChangesAsync();

        _fotografService.Sil(fotografYolu);

        return true;
    }

    // 6. Veri doğrulama
    private static void VerileriDogrula(
        EvcilHayvanViewModel model)
    {
        Validator.ValidateObject(
            model,
            new ValidationContext(model),
            true);

        if (!model.DogumTarihi.HasValue ||
            model.DogumTarihi.Value >
            DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ValidationException(
                "Doğum tarihi gelecekte olamaz.");
        }
    }
}