using PatiCare.ViewModels;

namespace PatiCare.Services;

public interface IKlinikService
{
    Task<KlinikViewModel> GetKlinikAsync();

    Task<bool> UpdateKlinikAsync(
        KlinikViewModel model);

    Task<KlinikCalismaSaatiViewModel?>
        GetCalismaSaatleriAsync();

    Task<bool> UpdateCalismaSaatleriAsync(
        KlinikCalismaSaatiViewModel model);
}