using PatiCare.Models;
using PatiCare.ViewModels;

namespace PatiCare.Services;

public interface IAsiKaydiService
{
    Task<List<AsiKaydi>> GetAllAsync(
        string userId, string role);

    Task<AsiKaydi?> GetByIdAsync(
        int id, string userId, string role);

    Task<AsiKaydiViewModel> GetFormAsync(
        string userId, string role,
        AsiKaydiViewModel? model = null);

    Task<bool> SaveAsync(
        AsiKaydiViewModel model,
        string userId, string role);

    Task<bool> DeleteAsync(
        int id, string userId, string role);
}