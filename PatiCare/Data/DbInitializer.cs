using Microsoft.AspNetCore.Identity;
using PatiCare.Models;

namespace PatiCare.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        string[] roller = { "Admin", "Veteriner", "Üye" };

        foreach (var rol in roller)
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                var sonuc = await roleManager.CreateAsync(
                    new IdentityRole(rol));

                if (!sonuc.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"{rol} rolü oluşturulamadı.");
                }
            }
        }
        // Kullanıcı yöneticisi
        var userManager = serviceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        // Admin ayarlarının okunması
        var configuration = serviceProvider
            .GetRequiredService<IConfiguration>();
       

        var adminEmail = configuration["AdminSettings:Email"];
        var adminPassword = configuration["AdminSettings:Password"];

        // Admin bilgilerinin kontrol edilmesi
        if (string.IsNullOrWhiteSpace(adminEmail) ||
            string.IsNullOrWhiteSpace(adminPassword))
        {
            return;
        }

        // Admin hesabının kontrol edilmesi
        var admin = await userManager.FindByEmailAsync(adminEmail);
        // Admin hesabı yoksa oluştur
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                Ad = configuration["AdminSettings:Ad"] ?? "Sistem",
                Soyad = configuration["AdminSettings:Soyad"] ?? "Yöneticisi"
            };

            // Sadece geliştirme ortamında admin hesabı oluşturulur
            var environment = serviceProvider
                .GetRequiredService<IWebHostEnvironment>();

            if (!environment.IsDevelopment())
            {
                return;
            }

            // Admin şifresinin hash değerini oluştur
            admin.PasswordHash = userManager.PasswordHasher
                .HashPassword(admin, adminPassword);

            var sonuc = await userManager.CreateAsync(admin);

            if (!sonuc.Succeeded)
            {
                throw new InvalidOperationException(
                    "Admin hesabı oluşturulamadı.");
            }
            
            // Admin rolünü kullanıcıya ata
            var rolSonucu = await userManager.AddToRoleAsync(
                admin, "Admin");

            if (!rolSonucu.Succeeded)
            {
                throw new InvalidOperationException(
                    "Admin rolü atanamadı.");
            }
        }
    }
}