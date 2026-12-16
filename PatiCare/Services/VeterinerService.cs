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

    // Veterinerleri listeleme
    public async Task<List<Veteriner>> GetAllAsync()
    {
        return await _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .OrderBy(v => v.ApplicationUser.Ad)
            .ToListAsync();
    }

    // ID ile veteriner bulma
    public async Task<Veteriner?> GetByIdAsync(int id)
    {
        return await _context.Veterinerler
            .Include(v => v.ApplicationUser)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    // Yeni veteriner oluşturma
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
    // Veteriner bilgilerini güncelleme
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
}