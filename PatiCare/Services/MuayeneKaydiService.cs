using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using PatiCare.Data;
using PatiCare.Models;
using PatiCare.ViewModels;

namespace PatiCare.Services;

public class MuayeneKaydiService : IMuayeneKaydiService
{
    private readonly ApplicationDbContext _context;

    public MuayeneKaydiService(ApplicationDbContext context)
    {
        _context = context;
    }

    // 1. Yetkiye göre muayene kayıtlarını filtreleme
    private IQueryable<MuayeneKaydi> Sorgu(
        string userId, string role)
    {
        var query = _context.MuayeneKayitlari
            .Include(m => m.Randevu)
                .ThenInclude(r => r.EvcilHayvan)
            .Include(m => m.Randevu)
                .ThenInclude(r => r.Veteriner)
                    .ThenInclude(v => v.ApplicationUser)
            .Include(m => m.Randevu)
                .ThenInclude(r => r.Hizmet)
            .AsQueryable();

        return role switch
        {
            "Admin" => query,

            "Veteriner" => query.Where(m =>
                m.Randevu.Veteriner.ApplicationUserId
                    == userId),

            "Üye" => query.Where(m =>
                m.Randevu.EvcilHayvan.SahipId
                    == userId),

            _ => query.Where(m => false)
        };
    }

    // 2. Muayene kayıtlarını listeleme
    public async Task<List<MuayeneKaydi>> GetAllAsync(
        string userId, string role)
    {
        return await Sorgu(userId, role)
            .OrderByDescending(m => m.KayitTarihi)
            .ToListAsync();
    }

    // 3. Muayene detaylarını getirme
    public async Task<MuayeneKaydi?> GetByIdAsync(
        int id, string userId, string role)
    {
        return await Sorgu(userId, role)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    // 4. Yetkili ve tamamlanmış randevular
    private IQueryable<Randevu> RandevuSorgusu(
        string userId, string role)
    {
        var query = _context.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Veteriner)
                .ThenInclude(v => v.ApplicationUser)
            .Include(r => r.Hizmet)
            .Where(r =>
                r.Durum == RandevuDurumu.Tamamlandi &&
                r.BitisZamani <= DateTime.Now);

        return role switch
        {
            "Admin" => query,

            "Veteriner" => query.Where(r =>
                r.Veteriner.ApplicationUserId == userId),

            _ => query.Where(r => false)
        };
    }

    // 5. Form seçeneklerini hazırlama
    public async Task<MuayeneKaydiViewModel> GetFormAsync(
        string userId, string role,
        MuayeneKaydiViewModel? model = null)
    {
        model ??= new MuayeneKaydiViewModel();

        var randevular = await RandevuSorgusu(
                userId, role)
            .Where(r =>
                !_context.MuayeneKayitlari.Any(m =>
                    m.RandevuId == r.Id &&
                    m.Id != model.Id))
            .OrderByDescending(r => r.BaslangicZamani)
            .ToListAsync();

        model.Randevular = randevular
            .Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),

                Text = $"#{r.Id} - " +
                       $"{r.EvcilHayvan.Ad} - " +
                       $"{r.Hizmet.HizmetAdi} - " +
                       $"{r.BaslangicZamani:dd.MM.yyyy HH:mm}"
            })
            .ToList();

        return model;
    }

    // 6. Muayene oluşturma ve güncelleme
    public async Task<bool> SaveAsync(
        MuayeneKaydiViewModel model,
        string userId, string role)
    {
        if (role != "Admin" && role != "Veteriner")
            return false;

        Validator.ValidateObject(
            model,
            new ValidationContext(model),
            true);

        if (string.IsNullOrWhiteSpace(model.Teshis))
        {
            throw new ValidationException(
                "Teşhis boş olamaz.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var randevu = await RandevuSorgusu(
                userId, role)
            .FirstOrDefaultAsync(r =>
                r.Id == model.RandevuId);

        if (randevu == null)
        {
            throw new ValidationException(
                "Geçerli ve tamamlanmış randevu seçiniz.");
        }

        MuayeneKaydi kayit;

        if (model.Id == 0)
        {
            kayit = new MuayeneKaydi
            {
                RandevuId = model.RandevuId,
                KayitTarihi = DateTime.UtcNow
            };
        }
        else
        {
            var mevcut = await GetByIdAsync(
                model.Id, userId, role);

            if (mevcut == null)
                return false;

            if (mevcut.RandevuId != model.RandevuId)
            {
                throw new ValidationException(
                    "Mevcut kaydın randevusu değiştirilemez.");
            }

            kayit = mevcut;
        }

        var kayitVar = await _context.MuayeneKayitlari
            .AnyAsync(m =>
                m.RandevuId == model.RandevuId &&
                m.Id != model.Id);

        if (kayitVar)
        {
            throw new ValidationException(
                "Bu randevu için muayene kaydı zaten var.");
        }

        kayit.Teshis = model.Teshis.Trim();
        kayit.Tedavi = model.Tedavi?.Trim();
        kayit.MuayeneNotlari = model.MuayeneNotlari?.Trim();
        kayit.Oneriler = model.Oneriler?.Trim();

        if (model.Id == 0)
        {
            _context.MuayeneKayitlari.Add(kayit);
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }

    // 7. Muayene kaydını silme
    public async Task<bool> DeleteAsync(
        int id, string userId, string role)
    {
        if (role != "Admin" && role != "Veteriner")
            return false;

        var kayit = await GetByIdAsync(
            id, userId, role);

        if (kayit == null)
            return false;

        _context.MuayeneKayitlari.Remove(kayit);

        await _context.SaveChangesAsync();

        return true;
    }
}