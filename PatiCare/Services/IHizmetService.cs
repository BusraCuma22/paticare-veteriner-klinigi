using PatiCare.Models;

namespace PatiCare.Services;

public interface IHizmetService
{
    Task<List<Hizmet>> GetAllAsync();

    Task<Hizmet?> GetByIdAsync(int id);

    Task CreateAsync(Hizmet hizmet);

    Task<bool> UpdateAsync(Hizmet hizmet);

    Task<bool> DeleteAsync(int id);
}