using System.ComponentModel.DataAnnotations;

namespace PatiCare.DTOs;

public record HizmetDto(
    int Id,
    string HizmetAdi,
    int SureDakika,
    decimal Ucret,
    bool AktifMi);

public record VeterinerDto(
    int Id,
    string AdSoyad,
    string UzmanlikAlani,
    int DeneyimYili);

public record RandevuDto(
    int Id,
    int EvcilHayvanId,
    string HayvanAdi,
    int VeterinerId,
    string VeterinerAdi,
    int HizmetId,
    string HizmetAdi,
    DateTime BaslangicZamani,
    DateTime BitisZamani,
    int SureDakika,
    decimal Ucret,
    string Durum,
    string? Notlar);

public record AsiKaydiDto(
    int Id,
    int EvcilHayvanId,
    string HayvanAdi,
    string AsiAdi,
    DateOnly AsiTarihi,
    DateOnly? SonrakiDozTarihi,
    string VeterinerAdi);

public class RandevuRequestDto
{
    [Range(1, int.MaxValue)]
    public int EvcilHayvanId { get; set; }

    [Range(1, int.MaxValue)]
    public int HizmetId { get; set; }

    [Range(1, int.MaxValue)]
    public int VeterinerId { get; set; }

    [Required]
    public DateOnly? Tarih { get; set; }

    [Required]
    public TimeOnly? Saat { get; set; }

    [StringLength(500)]
    public string? Notlar { get; set; }
}