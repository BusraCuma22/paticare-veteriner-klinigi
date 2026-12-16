using System.ComponentModel.DataAnnotations;

namespace PatiCare.ViewModels;

public class RandevuEditViewModel : RandevuCreateViewModel
{
    [Range(1, int.MaxValue)]
    public int Id { get; set; }
}