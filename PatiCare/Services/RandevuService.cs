using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using PatiCare.Data;
using PatiCare.Models;
using PatiCare.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace PatiCare.Services;

public class RandevuService : IRandevuService
{
    private readonly ApplicationDbContext _context;

    public RandevuService(ApplicationDbContext context)
    {
        _context = context;
    }

    // 1. Randevu sorgusu
    private IQueryable<Randevu> RandevuSorgusu()
    {
        return _context.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .Include(r => r.Veteriner)
                .ThenInclude(v => v.ApplicationUser);
    }

    // 2. Tüm randevuları listeleme
    public async Task<List<Randevu>> GetAllAsync()
    {
        return await RandevuSorgusu()
            .OrderByDescending(r => r.BaslangicZamani)
            .ToListAsync();
    }

    // 3. Hayvan sahibinin randevuları
    public async Task<List<Randevu>> GetBySahipAsync(
        string sahipId)
    {
        return await RandevuSorgusu()
            .Where(r => r.EvcilHayvan.SahipId == sahipId)
            .OrderByDescending(r => r.BaslangicZamani)
            .ToListAsync();
    }

    // 4. Veterinerin randevuları
    public async Task<List<Randevu>> GetByVeterinerAsync(
        string userId)
    {
        return await RandevuSorgusu()
            .Where(r =>
                r.Veteriner.ApplicationUserId == userId)
            .OrderBy(r => r.BaslangicZamani)
            .ToListAsync();
    }

    // 5. Randevu detaylarını getirme
    public async Task<Randevu?> GetByIdAsync(
        int id, string sahipId)
    {
        return await RandevuSorgusu()
            .FirstOrDefaultAsync(r =>
                r.Id == id &&
                r.EvcilHayvan.SahipId == sahipId);
    }

    // 6. Randevu formunu hazırlama
    public async Task<RandevuCreateViewModel>
        GetCreateModelAsync(
            string sahipId,
            RandevuCreateViewModel? model = null)
    {
        model ??= new RandevuCreateViewModel
        {
            Tarih = DateOnly.FromDateTime(DateTime.Today)
        };

        var hayvanlar = await _context.EvcilHayvanlar
            .Where(e => e.SahipId == sahipId)
            .OrderBy(e => e.Ad)
            .ToListAsync();

        model.EvcilHayvanlar = hayvanlar
            .Select(e => new SelectListItem
            {
                Text = e.Ad,
                Value = e.Id.ToString()
            })
            .ToList();

        var hizmetler = await _context.Hizmetler
            .Where(h => h.AktifMi)
            .OrderBy(h => h.HizmetAdi)
            .ToListAsync();

        model.Hizmetler = hizmetler
            .Select(h => new SelectListItem
            {
                Text = $"{h.HizmetAdi} - " +
                       $"{h.SureDakika} dk - {h.Ucret:N2} TL",

                Value = h.Id.ToString()
            })
            .ToList();

        var veterinerler = await _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .Where(v => v.AktifMi &&
                _context.VeterinerHizmetler.Any(vh =>
                    vh.VeterinerId == v.Id &&
                    vh.HizmetId == model.HizmetId))
            .OrderBy(v => v.ApplicationUser.Ad)
            .ToListAsync();

        model.Veterinerler = veterinerler
            .Select(v => new SelectListItem
            {
                Text = v.ApplicationUser.Ad + " " +
                       v.ApplicationUser.Soyad,

                Value = v.Id.ToString()
            })
            .ToList();

        return model;
    }

    // 7. Uygun randevu saatlerini hesaplama
    public async Task<List<TimeOnly>> GetUygunSaatlerAsync(
     int veterinerId,
     int hizmetId,
     DateOnly tarih,
     int? haricRandevuId = null)
    {
        var saatler = new List<TimeOnly>();

        if (tarih < DateOnly.FromDateTime(DateTime.Today))
        {
            return saatler;
        }

        var hizmet = await _context.Hizmetler
            .FirstOrDefaultAsync(h =>
                h.Id == hizmetId && h.AktifMi);

        var veteriner = await _context.Veterinerler
            .FirstOrDefaultAsync(v =>
                v.Id == veterinerId && v.AktifMi);

        if (hizmet == null || veteriner == null ||
            hizmet.SureDakika < 1 ||
            hizmet.SureDakika > 1440)
        {
            return saatler;
        }

        var hizmetVar = await _context.VeterinerHizmetler
            .AnyAsync(vh =>
                vh.VeterinerId == veterinerId &&
                vh.HizmetId == hizmetId);

        if (!hizmetVar)
        {
            return saatler;
        }

        var klinik = await _context.Klinikler
            .OrderBy(k => k.Id)
            .FirstOrDefaultAsync();

        if (klinik == null)
        {
            return saatler;
        }

        var klinikSaati = await _context.KlinikCalismaSaatleri
            .FirstOrDefaultAsync(k =>
                k.KlinikId == klinik.Id &&
                k.Gun == tarih.DayOfWeek &&
                k.AcikMi);

        var veterinerSaati =
            await _context.VeterinerCalismaSaatleri
                .FirstOrDefaultAsync(v =>
                    v.VeterinerId == veterinerId &&
                    v.Gun == tarih.DayOfWeek &&
                    v.AktifMi);

        if (klinikSaati == null ||
            veterinerSaati == null ||
            !klinikSaati.AcilisSaati.HasValue ||
            !klinikSaati.KapanisSaati.HasValue)
        {
            return saatler;
        }

        var baslangic =
            klinikSaati.AcilisSaati.Value >
            veterinerSaati.BaslangicSaati

            ? klinikSaati.AcilisSaati.Value
            : veterinerSaati.BaslangicSaati;

        var bitis =
            klinikSaati.KapanisSaati.Value <
            veterinerSaati.BitisSaati

            ? klinikSaati.KapanisSaati.Value
            : veterinerSaati.BitisSaati;

        var ilkSaat = tarih.ToDateTime(baslangic);
        var sonSaat = tarih.ToDateTime(bitis);

        var mevcutRandevular = await _context.Randevular
    .Where(r =>
        r.VeterinerId == veterinerId &&
        (!haricRandevuId.HasValue ||
         r.Id != haricRandevuId.Value) &&
        r.BaslangicZamani < sonSaat &&
        r.BitisZamani > ilkSaat &&
        (r.Durum == RandevuDurumu.OnayBekliyor ||
         r.Durum == RandevuDurumu.Onaylandi ||
         r.Durum == RandevuDurumu.Tamamlandi))
    .ToListAsync();

        for (var saat = ilkSaat;
             saat.AddMinutes(hizmet.SureDakika) <= sonSaat;
             saat = saat.AddMinutes(15))
        {
            if (saat <= DateTime.Now)
            {
                continue;
            }

            var randevuBitis =
                saat.AddMinutes(hizmet.SureDakika);

            var cakisma = mevcutRandevular.Any(r =>
                r.BaslangicZamani < randevuBitis &&
                r.BitisZamani > saat);

            if (!cakisma)
            {
                saatler.Add(TimeOnly.FromDateTime(saat));
            }
        }

        return saatler;
    }

    // 8. Yeni randevu oluşturma
    public async Task<Randevu> CreateAsync(
        RandevuCreateViewModel model,
        string sahipId)
    {
        Validator.ValidateObject(
            model,
            new ValidationContext(model),
            true);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var hayvanVar = await _context.EvcilHayvanlar
            .AnyAsync(e =>
                e.Id == model.EvcilHayvanId &&
                e.SahipId == sahipId);

        if (!hayvanVar)
        {
            throw new ValidationException(
                "Geçersiz evcil hayvan seçimi.");
        }

        var uygunSaatler = await GetUygunSaatlerAsync(
            model.VeterinerId,
            model.HizmetId,
            model.Tarih!.Value);

        if (!uygunSaatler.Contains(model.Saat!.Value))
        {
            throw new ValidationException(
                "Seçilen randevu saati uygun değildir.");
        }

        var hizmet = await _context.Hizmetler
            .FirstAsync(h => h.Id == model.HizmetId);

        var baslangic = model.Tarih.Value
            .ToDateTime(model.Saat.Value);

        var bitis = baslangic.AddMinutes(
            hizmet.SureDakika);

        var hayvanCakismasi = await _context.Randevular
            .AnyAsync(r =>
                r.EvcilHayvanId == model.EvcilHayvanId &&
                r.BaslangicZamani < bitis &&
                r.BitisZamani > baslangic &&
                (r.Durum == RandevuDurumu.OnayBekliyor ||
                 r.Durum == RandevuDurumu.Onaylandi ||
                 r.Durum == RandevuDurumu.Tamamlandi));

        if (hayvanCakismasi)
        {
            throw new ValidationException(
                "Evcil hayvanın bu saatte başka randevusu var.");
        }

        var randevu = new Randevu
        {
            EvcilHayvanId = model.EvcilHayvanId,
            VeterinerId = model.VeterinerId,
            HizmetId = model.HizmetId,

            BaslangicZamani = baslangic,
            BitisZamani = bitis,

            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret,

            Durum = RandevuDurumu.OnayBekliyor,

            Notlar = model.Notlar?.Trim(),
            OlusturmaTarihi = DateTime.UtcNow
        };

        _context.Randevular.Add(randevu);

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return randevu;
    }

    // 9. Randevu iptal etme
    public async Task<bool> CancelAsync(
        int id, string sahipId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var randevu = await GetByIdAsync(id, sahipId);

        if (randevu == null ||
            randevu.BaslangicZamani <= DateTime.Now)
        {
            return false;
        }

        if (randevu.Durum != RandevuDurumu.OnayBekliyor &&
            randevu.Durum != RandevuDurumu.Onaylandi)
        {
            return false;
        }

        randevu.Durum = RandevuDurumu.IptalEdildi;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }

    // 10. Randevu durumunu güncelleme
    public async Task<bool> UpdateDurumAsync(
        int id,
        RandevuDurumu yeniDurum,
        string userId,
        bool isAdmin)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var randevu = await RandevuSorgusu()
            .FirstOrDefaultAsync(r => r.Id == id);

        if (randevu == null)
        {
            return false;
        }

        if (!isAdmin &&
            randevu.Veteriner.ApplicationUserId != userId)
        {
            return false;
        }

        bool gecerliGecis = randevu.Durum switch
        {
            RandevuDurumu.OnayBekliyor =>
                (yeniDurum == RandevuDurumu.Onaylandi &&
                 randevu.BaslangicZamani > DateTime.Now) ||
                yeniDurum == RandevuDurumu.Reddedildi,

            RandevuDurumu.Onaylandi =>
                (yeniDurum == RandevuDurumu.Tamamlandi &&
                 randevu.BitisZamani <= DateTime.Now) ||
                (yeniDurum == RandevuDurumu.IptalEdildi &&
                 randevu.BaslangicZamani > DateTime.Now),

            _ => false
        };

        if (!gecerliGecis)
        {
            return false;
        }

        randevu.Durum = yeniDurum;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }
    // Mevcut randevuyu güncelleme
    public async Task<bool> UpdateAsync(
        RandevuEditViewModel model,
        string sahipId)
    {
        Validator.ValidateObject(
            model,
            new ValidationContext(model),
            true);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable);

        var randevu = await GetByIdAsync(
            model.Id, sahipId);

        if (randevu == null ||
            randevu.BaslangicZamani <= DateTime.Now)
        {
            return false;
        }

        if (randevu.Durum != RandevuDurumu.OnayBekliyor &&
            randevu.Durum != RandevuDurumu.Onaylandi)
        {
            return false;
        }

        var hayvanVar = await _context.EvcilHayvanlar
            .AnyAsync(e =>
                e.Id == model.EvcilHayvanId &&
                e.SahipId == sahipId);

        if (!hayvanVar)
        {
            throw new ValidationException(
                "Geçersiz evcil hayvan seçimi.");
        }

        var uygunSaatler = await GetUygunSaatlerAsync(
            model.VeterinerId,
            model.HizmetId,
            model.Tarih!.Value,
            model.Id);

        if (!uygunSaatler.Contains(model.Saat!.Value))
        {
            throw new ValidationException(
                "Seçilen randevu saati uygun değildir.");
        }

        var hizmet = await _context.Hizmetler
            .FirstAsync(h => h.Id == model.HizmetId);

        var baslangic = model.Tarih.Value
            .ToDateTime(model.Saat.Value);

        var bitis = baslangic.AddMinutes(
            hizmet.SureDakika);

        var hayvanCakismasi = await _context.Randevular
            .AnyAsync(r =>
                r.Id != model.Id &&
                r.EvcilHayvanId == model.EvcilHayvanId &&
                r.BaslangicZamani < bitis &&
                r.BitisZamani > baslangic &&
                (r.Durum == RandevuDurumu.OnayBekliyor ||
                 r.Durum == RandevuDurumu.Onaylandi ||
                 r.Durum == RandevuDurumu.Tamamlandi));

        if (hayvanCakismasi)
        {
            throw new ValidationException(
                "Evcil hayvanın bu saatte başka randevusu var.");
        }

        randevu.EvcilHayvanId = model.EvcilHayvanId;
        randevu.VeterinerId = model.VeterinerId;
        randevu.HizmetId = model.HizmetId;
        randevu.BaslangicZamani = baslangic;
        randevu.BitisZamani = bitis;
        randevu.SureDakika = hizmet.SureDakika;
        randevu.Ucret = hizmet.Ucret;
        randevu.Notlar = model.Notlar?.Trim();

        randevu.Durum = RandevuDurumu.OnayBekliyor;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return true;
    }
}