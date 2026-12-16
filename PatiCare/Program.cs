using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PatiCare.Data;
using PatiCare.Models;
using PatiCare.Services;

var builder = WebApplication.CreateBuilder(args);

// Veritabanı bağlantısı
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Kullanıcı kimlik doğrulama ve rol yönetimi
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// MVC servislerinin eklenmesi
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IHizmetService, HizmetService>();
builder.Services.AddScoped<IVeterinerService, VeterinerService>();
builder.Services.AddScoped<IKlinikService, KlinikService>();
builder.Services.AddScoped<IEvcilHayvanService, EvcilHayvanService>();
builder.Services.AddScoped<IFotografService, FotografService>();
builder.Services.AddScoped<IRandevuService, RandevuService>();
builder.Services.AddScoped<IAsiKaydiService, AsiKaydiService>();
builder.Services.AddScoped<IMuayeneKaydiService, MuayeneKaydiService>();
var app = builder.Build();

// HTTP istek işlem hattının yapılandırılması
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

// Kimlik doğrulama
app.UseAuthentication();

// Yetkilendirme
app.UseAuthorization();

app.MapStaticAssets();

// Varsayılan MVC yönlendirmesi
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Identity Razor sayfaları
app.MapRazorPages()
    .WithStaticAssets();
// Başlangıç rollerinin oluşturulması
using (var scope = app.Services.CreateScope())
{
    await DbInitializer.InitializeAsync(
        scope.ServiceProvider);
}
// Uygulamanın başlatılması
app.Run();