using Microsoft.EntityFrameworkCore;
using PatiCare.Data;
using PatiCare.Models;
using PatiCare.ViewModels;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace PatiCare.Services;

public class KlinikService : IKlinikService
{
    private readonly ApplicationDbContext _context;

    public KlinikService(ApplicationDbContext context)
    {
        _context = context;
    }

    // 1. Klinik bilgilerini getirme
    public async Task<KlinikViewModel> GetKlinikAsync()
    {
        var klinik = await _context.Klinikler
            .OrderBy(k => k.Id)
            .FirstOrDefaultAsync();

        if (klinik == null)
        {
            return new KlinikViewModel();
        }

        return new KlinikViewModel
        {
            Id = klinik.Id,
            KlinikAdi = klinik.KlinikAdi,
            Adres = klinik.Adres,
            Telefon = klinik.Telefon,
            Email = klinik.Email,
            Aciklama = klinik.Aciklama
        };
    }

    // 2. Klinik bilgilerini kaydetme
    public async Task<bool> UpdateKlinikAsync(
        KlinikViewModel model)
    {
        Validator.ValidateObject(
            model,
            new ValidationContext(model),
            true);

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var klinik = await _context.Klinikler
            .OrderBy(k => k.Id)
            .FirstOrDefaultAsync();

        if (klinik == null)
        {
            if (model.Id != 0)
            {
                return false;
            }

            klinik = new Klinik();

            _context.Klinikler.Add(klinik);
        }
        else if (klinik.Id != model.Id)
        {
            return false;
        }

        klinik.KlinikAdi = model.KlinikAdi;
        klinik.Adres = model.Adres;
        klinik.Telefon = model.Telefon;
        klinik.Email = model.Email;
        klinik.Aciklama = model.Aciklama;

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return true;
    }

    // 3. Klinik çalışma saatlerini getirme
    public async Task<KlinikCalismaSaatiViewModel?>
        GetCalismaSaatleriAsync()
    {
        var klinik = await _context.Klinikler
            .OrderBy(k => k.Id)
            .FirstOrDefaultAsync();

        if (klinik == null)
        {
            return null;
        }

        var mevcutSaatler =
            await _context.KlinikCalismaSaatleri
                .Where(k => k.KlinikId == klinik.Id)
                .ToListAsync();

        var gunler = new[]
        {
            DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday,
            DayOfWeek.Saturday,
            DayOfWeek.Sunday
        };

        var kultur = new CultureInfo("tr-TR");

        return new KlinikCalismaSaatiViewModel
        {
            KlinikId = klinik.Id,

            KlinikAdi = klinik.KlinikAdi,

            Gunler = gunler.Select(gun =>
            {
                var kayit = mevcutSaatler
                    .FirstOrDefault(s => s.Gun == gun);

                return new KlinikGunViewModel
                {
                    Gun = gun,

                    GunAdi = kultur.DateTimeFormat
                        .GetDayName(gun),

                    AcilisSaati = kayit == null
                        ? new TimeOnly(8, 0)
                        : kayit.AcilisSaati,

                    KapanisSaati = kayit == null
                        ? new TimeOnly(18, 0)
                        : kayit.KapanisSaati,

                    AcikMi = kayit?.AcikMi ?? false
                };

            }).ToList()
        };
    }

    // 4. Klinik çalışma saatlerini güncelleme
    public async Task<bool> UpdateCalismaSaatleriAsync(
        KlinikCalismaSaatiViewModel model)
    {
        var klinik = await _context.Klinikler
            .OrderBy(k => k.Id)
            .FirstOrDefaultAsync();

        if (klinik == null ||
            klinik.Id != model.KlinikId)
        {
            return false;
        }

        // Haftanın yedi gününü kontrol etme
        if (model.Gunler == null ||
            model.Gunler.Count != 7 ||
            model.Gunler.Select(g => g.Gun)
                .Distinct().Count() != 7)
        {
            return false;
        }

        // Gün ve saat doğrulaması
        foreach (var gun in model.Gunler)
        {
            if (!Enum.IsDefined(gun.Gun))
            {
                return false;
            }

            if (gun.AcikMi)
            {
                if (!gun.AcilisSaati.HasValue ||
                    !gun.KapanisSaati.HasValue ||
                    gun.AcilisSaati.Value >=
                    gun.KapanisSaati.Value)
                {
                    return false;
                }
            }
        }

        var mevcutSaatler =
            await _context.KlinikCalismaSaatleri
                .Where(k => k.KlinikId == klinik.Id)
                .ToListAsync();

        foreach (var gun in model.Gunler)
        {
            var kayit = mevcutSaatler
                .FirstOrDefault(s => s.Gun == gun.Gun);

            if (kayit == null)
            {
                kayit = new KlinikCalismaSaati
                {
                    KlinikId = klinik.Id,
                    Gun = gun.Gun
                };

                _context.KlinikCalismaSaatleri
                    .Add(kayit);
            }

            kayit.AcikMi = gun.AcikMi;

            kayit.AcilisSaati = gun.AcikMi
                ? gun.AcilisSaati
                : null;

            kayit.KapanisSaati = gun.AcikMi
                ? gun.KapanisSaati
                : null;
        }

        await _context.SaveChangesAsync();

        return true;
    }
}