using PatiCare.Models;
using PatiCare.ViewModels;

namespace PatiCare.Services;

public interface IEvcilHayvanService
{
    Task<List<EvcilHayvan>> GetAllAsync(string sahipId);

    Task<EvcilHayvan?> GetByIdAsync(
        int id, string sahipId);

    Task CreateAsync(
        EvcilHayvanViewModel model, string sahipId);

    Task<bool> UpdateAsync(
        EvcilHayvanViewModel model, string sahipId);

    Task<bool> DeleteAsync(
        int id, string sahipId);
}