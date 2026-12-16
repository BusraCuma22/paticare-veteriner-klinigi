using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace PatiCare.Services;

public class FotografService : IFotografService
{
    private readonly string _klasorYolu;

    private const long MaksimumBoyut = 5 * 1024 * 1024;

    public FotografService(IWebHostEnvironment environment)
    {
        _klasorYolu = Path.Combine(
            environment.ContentRootPath,
            "App_Data",
            "EvcilHayvanFotograflari");
    }

    // Fotoğrafı doğrulama ve kaydetme
    public async Task<string?> KaydetAsync(
        IFormFile? fotograf)
    {
        if (fotograf == null)
        {
            return null;
        }

        if (fotograf.Length == 0 ||
            fotograf.Length > MaksimumBoyut)
        {
            throw new ValidationException(
                "Fotoğraf boyutu 5 MB'ı geçmemelidir.");
        }

        var uzanti = Path.GetExtension(
            fotograf.FileName).ToLowerInvariant();

        var izinVerilenUzantilar = new[]
        {
            ".jpg", ".jpeg", ".png"
        };

        if (!izinVerilenUzantilar.Contains(uzanti))
        {
            throw new ValidationException(
                "Sadece JPG, JPEG ve PNG dosyaları yüklenebilir.");
        }

        // Dosya imzasını kontrol etme
        using var akis = fotograf.OpenReadStream();

        byte[] baslik = new byte[8];

        int okunan = 0;

        while (okunan < baslik.Length)
        {
            int sonuc = await akis.ReadAsync(
                baslik.AsMemory(okunan));

            if (sonuc == 0)
            {
                break;
            }

            okunan += sonuc;
        }

        bool jpegMi =
            okunan >= 3 &&
            baslik[0] == 0xFF &&
            baslik[1] == 0xD8 &&
            baslik[2] == 0xFF;

        bool pngMi =
            okunan >= 8 &&
            baslik.SequenceEqual(new byte[]
            {
                0x89, 0x50, 0x4E, 0x47,
                0x0D, 0x0A, 0x1A, 0x0A
            });

        bool gecerliMi = uzanti == ".png"
            ? pngMi
            : jpegMi;

        if (!gecerliMi)
        {
            throw new ValidationException(
                "Geçersiz fotoğraf dosyası.");
        }

        Directory.CreateDirectory(_klasorYolu);

        var dosyaAdi =
            Guid.NewGuid().ToString("N") + uzanti;

        var dosyaYolu = Path.Combine(
            _klasorYolu, dosyaAdi);

        try
        {
            using var dosyaAkisi = new FileStream(
                dosyaYolu, FileMode.CreateNew);

            await fotograf.CopyToAsync(dosyaAkisi);

            return dosyaAdi;
        }
        catch
        {
            Sil(dosyaAdi);
            throw;
        }
    }

    // Fotoğrafın güvenli dosya yolunu getirme
    public string? DosyaYoluGetir(string? dosyaAdi)
    {
        if (string.IsNullOrWhiteSpace(dosyaAdi))
        {
            return null;
        }

        if (Path.GetFileName(dosyaAdi) != dosyaAdi)
        {
            return null;
        }

        var uzanti = Path.GetExtension(dosyaAdi);

        var isim = Path.GetFileNameWithoutExtension(
            dosyaAdi);

        if (!Guid.TryParseExact(isim, "N", out _) ||
            !new[] { ".jpg", ".jpeg", ".png" }
                .Contains(uzanti))
        {
            return null;
        }

        var yol = Path.Combine(
            _klasorYolu, dosyaAdi);

        return File.Exists(yol) ? yol : null;
    }

    // Fotoğrafı silme
    public void Sil(string? dosyaAdi)
    {
        var yol = DosyaYoluGetir(dosyaAdi);

        if (yol != null)
        {
            try
            {
                File.Delete(yol);
            }
            catch (IOException)
            {
                // Dosya silinemedi.
            }
            catch (UnauthorizedAccessException)
            {
                // Dosya erişim izni bulunamadı.
            }
        }
    }
}