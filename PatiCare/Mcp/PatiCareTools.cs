using System.ComponentModel;
using System.Security.Claims;
using System.Globalization;
using System.Text.Json;
using System.ComponentModel.DataAnnotations;
using ModelContextProtocol.Server;
using PatiCare.Services;
using PatiCare.ViewModels;

namespace PatiCare.Mcp;

[McpServerToolType]
public static class PatiCareTools
{
    // Kullanıcı kimliğini güvenli şekilde alma
    private static string KullaniciIdGetir(
        IHttpContextAccessor accessor)
    {
        var user = accessor.HttpContext?.User;

        if (user?.Identity?.IsAuthenticated != true ||
            !user.IsInRole("Üye"))
        {
            throw new UnauthorizedAccessException(
                "Üye girişi gereklidir.");
        }

        return user.FindFirstValue(
            ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException(
                "Kullanıcı bulunamadı.");
    }

    // TOOL 1: Uygun saatleri listeleme
    [McpServerTool(Name = "uygun_saatler")]
    [Description("Veteriner ve hizmet için uygun randevu saatlerini listeler.")]
    public static async Task<string> UygunSaatler(
        IRandevuService service,
        IHttpContextAccessor accessor,
        int veterinerId,
        int hizmetId,
        string tarih)
    {
        KullaniciIdGetir(accessor);

        if (veterinerId <= 0 || hizmetId <= 0)
            return "Geçersiz veteriner veya hizmet.";

        if (!DateOnly.TryParseExact(
            tarih,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var gun))
        {
            return "Tarih yyyy-MM-dd formatında olmalıdır.";
        }

        var saatler = await service.GetUygunSaatlerAsync(
            veterinerId,
            hizmetId,
            gun);

        return JsonSerializer.Serialize(
            saatler.Select(s => s.ToString("HH:mm")));
    }

    // TOOL 2: Aşı takvimini listeleme
    [McpServerTool(Name = "asi_takvimi")]
    [Description("Giriş yapan üyenin kendi hayvanlarına ait aşı kayıtlarını listeler.")]
    public static async Task<string> AsiTakvimi(
        IAsiKaydiService service,
        IHttpContextAccessor accessor,
        int evcilHayvanId)
    {
        var userId = KullaniciIdGetir(accessor);

        var kayitlar = await service.GetAllAsync(
            userId, "Üye");

        var sonuc = kayitlar
            .Where(a => a.EvcilHayvanId == evcilHayvanId)
            .Select(a => new
            {
                HayvanAdi = a.EvcilHayvan.Ad,
                a.AsiAdi,
                a.AsiTarihi,
                a.SonrakiDozTarihi
            })
            .ToList();

        return JsonSerializer.Serialize(sonuc);
    }

    // TOOL 3: Yeni randevu oluşturma
    [McpServerTool(Name = "randevu_olustur")]
    [Description("Üyenin kendi hayvanı için yeni randevu oluşturur.")]
    public static async Task<string> RandevuOlustur(
        IRandevuService service,
        IHttpContextAccessor accessor,
        int evcilHayvanId,
        int hizmetId,
        int veterinerId,
        string tarih,
        string saat,
        string? notlar = null)
    {
        var userId = KullaniciIdGetir(accessor);

        if (!DateOnly.TryParseExact(
            tarih,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var gun))
        {
            return "Geçersiz tarih.";
        }

        if (!TimeOnly.TryParseExact(
            saat,
            "HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var zaman))
        {
            return "Geçersiz saat.";
        }

        var model = new RandevuCreateViewModel
        {
            EvcilHayvanId = evcilHayvanId,
            HizmetId = hizmetId,
            VeterinerId = veterinerId,
            Tarih = gun,
            Saat = zaman,
            Notlar = notlar
        };

        try
        {
            var randevu = await service.CreateAsync(
                model, userId);

            return JsonSerializer.Serialize(new
            {
                Mesaj = "Randevu oluşturuldu.",
                randevu.Id,
                randevu.BaslangicZamani,
                randevu.BitisZamani,
                randevu.Ucret,
                Durum = randevu.Durum.ToString()
            });
        }
        catch (ValidationException ex)
        {
            return ex.Message;
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            return "Randevu kaydedilemedi.";
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            return "İşlem tamamlanamadı.";
        }
    }
}