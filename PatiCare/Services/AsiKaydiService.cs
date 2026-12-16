using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using PatiCare.Data;
using PatiCare.Models;
using PatiCare.ViewModels;

namespace PatiCare.Services;

public class AsiKaydiService : IAsiKaydiService
{
    private readonly ApplicationDbContext _context;

    public AsiKaydiService(ApplicationDbContext context)
    {
        _context = context;
    }

    // 1. Yetkiye göre kayıtları filtreleme
    private IQueryable<AsiKaydi> Sorgu(
        string userId, string role)
    {
        var query = _context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .Include(a => a.Veteriner)
            .ThenInclude(v => v.ApplicationUser)
            .AsQueryable();

        return role switch
        {
            "Admin" => query,

            "Veteriner" => query.Where(a =>
                a.Veteriner.ApplicationUserId == userId),

            "Üye" => query.Where(a =>
                a.EvcilHayvan.SahipId == userId),

            _ => query.Where(a => false)
        };
    }

    // 2. Aşı kayıtlarını listeleme
    public async Task<List<AsiKaydi>> GetAllAsync(
        string userId, string role)
    {
        return await Sorgu(userId, role)
            .OrderByDescending(a => a.AsiTarihi)
            .ToListAsync();
    }

    // 3. Tek kayıt getirme
    public async Task<AsiKaydi?> GetByIdAsync(
        int id, string userId, string role)
    {
        return await Sorgu(userId, role)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    // 4. Form seçeneklerini hazırlama
    public async Task<AsiKaydiViewModel> GetFormAsync(
        string userId, string role,
        AsiKaydiViewModel? model = null)
    {
        model ??= new AsiKaydiViewModel
        {
            AsiTarihi = DateOnly.FromDateTime(DateTime.Today)
        };

        var hayvanlar = _context.EvcilHayvanlar
            .AsQueryable();

        var veterinerler = _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .AsQueryable();

        if (role == "Veteriner")
        {
            veterinerler = veterinerler.Where(v =>
                v.ApplicationUserId == userId);

            hayvanlar = hayvanlar.Where(e =>
                _context.Randevular.Any(r =>
                    r.EvcilHayvanId == e.Id &&
                    r.Veteriner.ApplicationUserId == userId &&
                    r.Durum == RandevuDurumu.Tamamlandi)
                ||
                _context.AsiKayitlari.Any(a =>
                    a.EvcilHayvanId == e.Id &&
                    a.Veteriner.ApplicationUserId == userId));
        }
        else if (role != "Admin")
        {
            hayvanlar = hayvanlar.Where(e => false);
            veterinerler = veterinerler.Where(v => false);
        }

        model.Hayvanlar = (await hayvanlar
            .OrderBy(e => e.Ad)
            .ToListAsync())
            .Select(e => new SelectListItem
            {
                Value = e.Id.ToString(),
                Text = e.Ad + " - " + e.Tur
            }).ToList();

        model.Veterinerler = (await veterinerler
            .OrderBy(v => v.ApplicationUser.Ad)
            .ToListAsync())
            .Select(v => new SelectListItem
            {
                Value = v.Id.ToString(),
                Text = v.ApplicationUser.Ad + " " +
                       v.ApplicationUser.Soyad
            }).ToList();

        if (role == "Veteriner" &&
            model.Veterinerler.Count == 1)
        {
            model.VeterinerId =
                int.Parse(model.Veterinerler[0].Value);
        }

        return model;
    }

    // 5. Aşı kaydı oluşturma ve güncelleme
    public async Task<bool> SaveAsync(
        AsiKaydiViewModel model,
        string userId, string role)
    {
        if (role != "Admin" && role != "Veteriner")
            return false;

        Validator.ValidateObject(
            model, new ValidationContext(model), true);

        if (string.IsNullOrWhiteSpace(model.AsiAdi))
        {
            throw new ValidationException(
                "Aşı adı boş olamaz.");
        }

        if (model.AsiTarihi!.Value >
            DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ValidationException(
                "Aşı tarihi gelecekte olamaz.");
        }

        if (model.SonrakiDozTarihi.HasValue &&
            model.SonrakiDozTarihi.Value <=
            model.AsiTarihi.Value)
        {
            throw new ValidationException(
                "Sonraki doz tarihi aşı tarihinden sonra olmalıdır.");
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var veteriner = await _context.Veterinerler
            .FirstOrDefaultAsync(v =>
                v.Id == model.VeterinerId);

        if (veteriner == null)
        {
            throw new ValidationException(
                "Veteriner bulunamadı.");
        }

        if (role == "Veteriner" &&
            veteriner.ApplicationUserId != userId)
        {
            return false;
        }

        var hayvanVar = await _context.EvcilHayvanlar
            .AnyAsync(e => e.Id == model.EvcilHayvanId);

        if (!hayvanVar)
        {
            throw new ValidationException(
                "Evcil hayvan bulunamadı.");
        }

        AsiKaydi kayit;

        if (model.Id == 0)
        {
            kayit = new AsiKaydi();
        }
        else
        {
            var mevcut = await GetByIdAsync(
                model.Id, userId, role);

            if (mevcut == null)
                return false;

            kayit = mevcut;
        }

        if (role == "Veteriner")
        {
            bool tamamlananRandevu =
                await _context.Randevular.AnyAsync(r =>
                    r.EvcilHayvanId == model.EvcilHayvanId &&
                    r.VeterinerId == model.VeterinerId &&
                    r.Durum == RandevuDurumu.Tamamlandi);

            bool mevcutHayvan =
                model.Id != 0 &&
                kayit.EvcilHayvanId == model.EvcilHayvanId;

            if (!tamamlananRandevu && !mevcutHayvan)
            {
                throw new ValidationException(
                    "Bu hayvan için tamamlanmış randevu bulunamadı.");
            }
        }

        kayit.EvcilHayvanId = model.EvcilHayvanId;
        kayit.VeterinerId = model.VeterinerId;
        kayit.AsiAdi = model.AsiAdi.Trim();
        kayit.AsiTarihi = model.AsiTarihi.Value;
        kayit.SonrakiDozTarihi = model.SonrakiDozTarihi;
        kayit.Notlar = model.Notlar?.Trim();

        if (model.Id == 0)
        {
            _context.AsiKayitlari.Add(kayit);
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }

    // 6. Aşı kaydını silme
    public async Task<bool> DeleteAsync(
        int id, string userId, string role)
    {
        if (role != "Admin" && role != "Veteriner")
            return false;

        var kayit = await GetByIdAsync(
            id, userId, role);

        if (kayit == null)
            return false;

        _context.AsiKayitlari.Remove(kayit);

        await _context.SaveChangesAsync();

        return true;
    }
}