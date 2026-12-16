using Microsoft.AspNetCore.Identity;
using PatiCare.Models;
using PatiCare.ViewModels;

namespace PatiCare.Services;

public interface IVeterinerService
{
    // Veterinerleri listeleme
    Task<List<Veteriner>> GetAllAsync();

    // ID ile veteriner bulma
    Task<Veteriner?> GetByIdAsync(int id);

    // Yeni veteriner oluşturma
    Task<IdentityResult> CreateAsync(
        VeterinerCreateViewModel model);

    // Veteriner bilgilerini güncelleme
    Task<bool> UpdateAsync(
        VeterinerEditViewModel model);
    // Veteriner silme
    Task<IdentityResult> DeleteAsync(int id);
    Task<VeterinerHizmetViewModel?> GetHizmetlerAsync(int id);

    Task<bool> UpdateHizmetlerAsync(VeterinerHizmetViewModel model);
    Task<VeterinerCalismaSaatiViewModel?> GetCalismaSaatleriAsync(int id);

    Task<bool> UpdateCalismaSaatleriAsync(VeterinerCalismaSaatiViewModel model);
    Task<IdentityResult> ResetPasswordAsync(
    VeterinerSifreViewModel model);
}