using PatiCare.Models;
using PatiCare.ViewModels;

namespace PatiCare.Services;

public interface IRandevuService
{
    Task<List<Randevu>> GetAllAsync();

    Task<List<Randevu>> GetBySahipAsync(
        string sahipId);

    Task<List<Randevu>> GetByVeterinerAsync(
        string userId);

    Task<Randevu?> GetByIdAsync(
        int id, string sahipId);

    Task<RandevuCreateViewModel> GetCreateModelAsync(
        string sahipId,
        RandevuCreateViewModel? model = null);

    Task<List<TimeOnly>> GetUygunSaatlerAsync(
    int veterinerId,
    int hizmetId,
    DateOnly tarih,
    int? haricRandevuId = null);

    Task<Randevu> CreateAsync(
        RandevuCreateViewModel model,
        string sahipId);

    Task<bool> CancelAsync(
        int id, string sahipId);

    Task<bool> UpdateDurumAsync(
        int id,
        RandevuDurumu yeniDurum,
        string userId,
        bool isAdmin);
    Task<bool> UpdateAsync(
    RandevuEditViewModel model,
    string sahipId);
}