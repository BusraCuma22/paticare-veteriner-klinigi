using System.ComponentModel.DataAnnotations;

namespace PatiCare.Models;

public class KlinikCalismaSaati
{
    public int Id { get; set; }

    public int KlinikId { get; set; }

    public Klinik Klinik { get; set; } = null!;

    public DayOfWeek Gun { get; set; }

    public TimeOnly? AcilisSaati { get; set; }

    public TimeOnly? KapanisSaati { get; set; }

    public bool AcikMi { get; set; } = true;
}