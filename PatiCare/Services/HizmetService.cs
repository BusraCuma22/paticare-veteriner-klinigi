using Microsoft.EntityFrameworkCore;
using PatiCare.Data;
using PatiCare.Models;
using System.ComponentModel.DataAnnotations;

namespace PatiCare.Services;

public class HizmetService : IHizmetService
{
    private readonly ApplicationDbContext _context;

    public HizmetService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Tüm hizmetleri listeleme
    public async Task<List<Hizmet>> GetAllAsync()
    {
        return await _context.Hizmetler
            .OrderBy(h => h.HizmetAdi)
            .ToListAsync();
    }

    // Id değerine göre hizmet bulma
    public async Task<Hizmet?> GetByIdAsync(int id)
    {
        return await _context.Hizmetler.FindAsync(id);
    }

    // Yeni hizmet ekleme
    public async Task CreateAsync(Hizmet hizmet)
    {
        Validator.ValidateObject(
            hizmet,
            new ValidationContext(hizmet),
            true);

        _context.Hizmetler.Add(hizmet);

        await _context.SaveChangesAsync();
    }

    // Mevcut hizmeti güncelleme
    public async Task<bool> UpdateAsync(Hizmet hizmet)
    {
        Validator.ValidateObject(
            hizmet,
            new ValidationContext(hizmet),
            true);

        var mevcutHizmet = await _context.Hizmetler
            .FindAsync(hizmet.Id);

        if (mevcutHizmet == null)
        {
            return false;
        }

        mevcutHizmet.HizmetAdi = hizmet.HizmetAdi;
        mevcutHizmet.SureDakika = hizmet.SureDakika;
        mevcutHizmet.Ucret = hizmet.Ucret;
        mevcutHizmet.AktifMi = hizmet.AktifMi;

        await _context.SaveChangesAsync();

        return true;
    }

    // Hizmet silme
    public async Task<bool> DeleteAsync(int id)
    {
        var hizmet = await _context.Hizmetler.FindAsync(id);

        if (hizmet == null)
        {
            return false;
        }

        bool randevuVar = await _context.Randevular
            .AnyAsync(r => r.HizmetId == id);

        bool veterinerVar = await _context.VeterinerHizmetler
            .AnyAsync(v => v.HizmetId == id);

        if (randevuVar || veterinerVar)
        {
            return false;
        }

        _context.Hizmetler.Remove(hizmet);

        await _context.SaveChangesAsync();

        return true;
    }
}