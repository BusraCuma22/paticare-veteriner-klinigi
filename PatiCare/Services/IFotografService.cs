using Microsoft.AspNetCore.Http;

namespace PatiCare.Services;

public interface IFotografService
{
    Task<string?> KaydetAsync(IFormFile? fotograf);

    void Sil(string? dosyaAdi);

    string? DosyaYoluGetir(string? dosyaAdi);
}