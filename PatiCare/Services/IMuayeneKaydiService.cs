using PatiCare.Models;
using PatiCare.ViewModels;

namespace PatiCare.Services;

public interface IMuayeneKaydiService
{
    Task<List<MuayeneKaydi>> GetAllAsync(
        string userId, string role);

    Task<MuayeneKaydi?> GetByIdAsync(
        int id, string userId, string role);

    Task<MuayeneKaydiViewModel> GetFormAsync(
        string userId, string role,
        MuayeneKaydiViewModel? model = null);

    Task<bool> SaveAsync(
        MuayeneKaydiViewModel model,
        string userId, string role);

    Task<bool> DeleteAsync(
        int id, string userId, string role);
}