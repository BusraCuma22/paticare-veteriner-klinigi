using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PatiCare.Data;
using PatiCare.Models;
using PatiCare.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace PatiCare.Services;

public class VeterinerService : IVeterinerService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public VeterinerService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // 1. Veterinerleri listeleme
    public async Task<List<Veteriner>> GetAllAsync()
    {
        return await _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .OrderBy(v => v.ApplicationUser.Ad)
            .ToListAsync();
    }

    // 2. ID ile veteriner bulma
    public async Task<Veteriner?> GetByIdAsync(int id)
    {
        return await _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    // 3. Yeni veteriner oluşturma
    public async Task<IdentityResult> CreateAsync(
        VeterinerCreateViewModel model)
    {
        Validator.ValidateObject(
            model,
            new ValidationContext(model),
            true);

        var mevcutKullanici =
            await _userManager.FindByEmailAsync(model.Email);

        if (mevcutKullanici != null)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = "Bu e-posta zaten kullanılıyor."
                });
        }

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                Ad = model.Ad,
                Soyad = model.Soyad,
                EmailConfirmed = true
            };

            var sonuc = await _userManager.CreateAsync(
                user, model.Password);

            if (!sonuc.Succeeded)
            {
                await transaction.RollbackAsync();
                return sonuc;
            }

            var rolSonucu = await _userManager
                .AddToRoleAsync(user, "Veteriner");

            if (!rolSonucu.Succeeded)
            {
                await transaction.RollbackAsync();
                return rolSonucu;
            }

            var veteriner = new Veteriner
            {
                ApplicationUserId = user.Id,
                UzmanlikAlani = model.UzmanlikAlani,
                DeneyimYili = model.DeneyimYili,
                Aciklama = model.Aciklama,
                AktifMi = model.AktifMi
            };

            _context.Veterinerler.Add(veteriner);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return IdentityResult.Success;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // 4. Veteriner bilgilerini güncelleme
    public async Task<bool> UpdateAsync(
        VeterinerEditViewModel model)
    {
        Validator.ValidateObject(
            model,
            new ValidationContext(model),
            true);

        var veteriner = await _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .FirstOrDefaultAsync(v => v.Id == model.Id);

        if (veteriner == null)
        {
            return false;
        }

        // Kullanıcı bilgilerini güncelleme
        veteriner.ApplicationUser.Ad = model.Ad;
        veteriner.ApplicationUser.Soyad = model.Soyad;

        // Mesleki bilgileri güncelleme
        veteriner.UzmanlikAlani = model.UzmanlikAlani;
        veteriner.DeneyimYili = model.DeneyimYili;
        veteriner.Aciklama = model.Aciklama;
        veteriner.AktifMi = model.AktifMi;

        await _context.SaveChangesAsync();

        return true;
    }

    // 5. Veteriner silme
    public async Task<IdentityResult> DeleteAsync(int id)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            var veteriner = await _context.Veterinerler
                .Include(v => v.ApplicationUser)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (veteriner == null)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = "Veteriner bulunamadı."
                    });
            }

            // Randevu kontrolü
            bool randevuVar = await _context.Randevular
                .AnyAsync(r => r.VeterinerId == id);

            // Aşı kaydı kontrolü
            bool asiKaydiVar = await _context.AsiKayitlari
                .AnyAsync(a => a.VeterinerId == id);

            // Evcil hayvan sahipliği kontrolü
            bool evcilHayvanVar = await _context.EvcilHayvanlar
                .AnyAsync(e =>
                    e.SahipId == veteriner.ApplicationUserId);

            if (randevuVar || asiKaydiVar || evcilHayvanVar)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description =
                            "Bağlı kayıtlar nedeniyle veteriner silinemez."
                    });
            }

            // Veteriner hizmetlerini silme
            var hizmetler = await _context.VeterinerHizmetler
                .Where(v => v.VeterinerId == id)
                .ToListAsync();

            _context.VeterinerHizmetler.RemoveRange(hizmetler);

            // Çalışma saatlerini silme
            var saatler = await _context.VeterinerCalismaSaatleri
                .Where(v => v.VeterinerId == id)
                .ToListAsync();

            _context.VeterinerCalismaSaatleri.RemoveRange(saatler);

            // Veteriner kaydını silme
            var user = veteriner.ApplicationUser;

            _context.Veterinerler.Remove(veteriner);

            await _context.SaveChangesAsync();

            // Kullanıcı hesabını silme
            var sonuc = await _userManager.DeleteAsync(user);

            if (!sonuc.Succeeded)
            {
                await transaction.RollbackAsync();
                return sonuc;
            }

            await transaction.CommitAsync();

            return IdentityResult.Success;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // 6. Veterinerin hizmetlerini listeleme
    public async Task<VeterinerHizmetViewModel?>
        GetHizmetlerAsync(int id)
    {
        var veteriner = await _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veteriner == null)
        {
            return null;
        }

        var seciliHizmetler = await _context.VeterinerHizmetler
            .Where(v => v.VeterinerId == id)
            .Select(v => v.HizmetId)
            .ToListAsync();

        var hizmetler = await _context.Hizmetler
            .Where(h =>
                h.AktifMi || seciliHizmetler.Contains(h.Id))
            .OrderBy(h => h.HizmetAdi)
            .ToListAsync();

        return new VeterinerHizmetViewModel
        {
            VeterinerId = veteriner.Id,

            VeterinerAdi = veteriner.ApplicationUser.Ad
                + " " + veteriner.ApplicationUser.Soyad,

            Hizmetler = hizmetler.Select(h =>
                new HizmetSecimViewModel
                {
                    HizmetId = h.Id,

                    HizmetAdi = h.HizmetAdi
                        + (h.AktifMi ? "" : " (Pasif)"),

                    SeciliMi = seciliHizmetler.Contains(h.Id)

                }).ToList()
        };
    }

    // 7. Veterinerin hizmetlerini güncelleme
    public async Task<bool> UpdateHizmetlerAsync(
        VeterinerHizmetViewModel model)
    {
        // Veterinerin varlığını kontrol etme
        var veterinerVar = await _context.Veterinerler
            .AnyAsync(v => v.Id == model.VeterinerId);

        if (!veterinerVar)
        {
            return false;
        }

        // Mevcut hizmetleri getirme
        var mevcutHizmetler = await _context.VeterinerHizmetler
            .Where(v => v.VeterinerId == model.VeterinerId)
            .ToListAsync();

        // Seçilen hizmet ID'lerini alma
        var seciliIdler = model.Hizmetler
            .Where(h => h.SeciliMi)
            .Select(h => h.HizmetId)
            .Distinct()
            .ToList();

        // Mevcut hizmet ID'lerini alma
        var mevcutIdler = mevcutHizmetler
            .Select(h => h.HizmetId)
            .ToList();

        // Hizmetlerin geçerliliğini kontrol etme
        var gecerliIdler = await _context.Hizmetler
            .Where(h => seciliIdler.Contains(h.Id)
                && (h.AktifMi || mevcutIdler.Contains(h.Id)))
            .Select(h => h.Id)
            .ToListAsync();

        if (gecerliIdler.Count != seciliIdler.Count)
        {
            return false;
        }

        // Seçimi kaldırılan hizmetleri silme
        var silinecekler = mevcutHizmetler
            .Where(h => !seciliIdler.Contains(h.HizmetId))
            .ToList();

        _context.VeterinerHizmetler.RemoveRange(silinecekler);

        // Yeni seçilen hizmetleri ekleme
        foreach (var hizmetId in seciliIdler)
        {
            if (!mevcutIdler.Contains(hizmetId))
            {
                _context.VeterinerHizmetler.Add(
                    new VeterinerHizmet
                    {
                        VeterinerId = model.VeterinerId,
                        HizmetId = hizmetId
                    });
            }
        }

        // Değişiklikleri veritabanına kaydetme
        await _context.SaveChangesAsync();

        return true;
    }
    // 8. Veterinerin çalışma saatlerini listeleme
    public async Task<VeterinerCalismaSaatiViewModel?>
        GetCalismaSaatleriAsync(int id)
    {
        var veteriner = await _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veteriner == null)
        {
            return null;
        }

        var mevcutSaatler = await _context.VeterinerCalismaSaatleri
            .Where(v => v.VeterinerId == id)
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

        var kultur = new System.Globalization.CultureInfo("tr-TR");

        return new VeterinerCalismaSaatiViewModel
        {
            VeterinerId = veteriner.Id,

            VeterinerAdi = veteriner.ApplicationUser.Ad
                + " " + veteriner.ApplicationUser.Soyad,

            Gunler = gunler.Select(gun =>
            {
                var kayit = mevcutSaatler
                    .FirstOrDefault(s => s.Gun == gun);

                return new GunCalismaSaatiViewModel
                {
                    Gun = gun,

                    GunAdi = kultur.DateTimeFormat
                        .GetDayName(gun),

                    BaslangicSaati = kayit?.BaslangicSaati
                        ?? new TimeOnly(9, 0),

                    BitisSaati = kayit?.BitisSaati
                        ?? new TimeOnly(17, 0),

                    AktifMi = kayit?.AktifMi ?? false
                };

            }).ToList()
        };
    }

    // 9. Veterinerin çalışma saatlerini güncelleme
    public async Task<bool> UpdateCalismaSaatleriAsync(
        VeterinerCalismaSaatiViewModel model)
    {
        var veterinerVar = await _context.Veterinerler
            .AnyAsync(v => v.Id == model.VeterinerId);

        if (!veterinerVar)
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

        // Gün ve saat bilgilerinin doğrulanması
        foreach (var gun in model.Gunler)
        {
            if (!Enum.IsDefined(gun.Gun))
            {
                return false;
            }

            if (gun.AktifMi &&
                gun.BaslangicSaati >= gun.BitisSaati)
            {
                return false;
            }
        }

        var mevcutSaatler = await _context.VeterinerCalismaSaatleri
            .Where(v => v.VeterinerId == model.VeterinerId)
            .ToListAsync();

        foreach (var gun in model.Gunler)
        {
            var kayit = mevcutSaatler
                .FirstOrDefault(s => s.Gun == gun.Gun);

            if (kayit == null)
            {
                // Yeni çalışma saati oluşturma
                kayit = new VeterinerCalismaSaati
                {
                    VeterinerId = model.VeterinerId,
                    Gun = gun.Gun
                };

                _context.VeterinerCalismaSaatleri.Add(kayit);
            }

            // Çalışma saatlerini güncelleme
            kayit.BaslangicSaati = gun.BaslangicSaati;
            kayit.BitisSaati = gun.BitisSaati;
            kayit.AktifMi = gun.AktifMi;
        }

        await _context.SaveChangesAsync();

        return true;
    }
    // Veteriner şifresini güvenli şekilde sıfırlama
    public async Task<IdentityResult> ResetPasswordAsync(
        VeterinerSifreViewModel model)
    {
        Validator.ValidateObject(
            model,
            new ValidationContext(model),
            true);

        var veteriner = await _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .FirstOrDefaultAsync(v => v.Id == model.Id);

        if (veteriner == null)
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = "Veteriner bulunamadı."
                });
        }

        var user = veteriner.ApplicationUser;

        if (!await _userManager.IsInRoleAsync(user, "Veteriner"))
        {
            return IdentityResult.Failed(
                new IdentityError
                {
                    Description = "Geçersiz veteriner hesabı."
                });
        }

        var token = await _userManager
            .GeneratePasswordResetTokenAsync(user);

        return await _userManager.ResetPasswordAsync(
            user,
            token,
            model.YeniSifre);
    }
}