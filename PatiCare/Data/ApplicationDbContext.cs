using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PatiCare.Models;

namespace PatiCare.Data;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Klinik> Klinikler { get; set; }
    public DbSet<KlinikCalismaSaati> KlinikCalismaSaatleri { get; set; }
    public DbSet<Hizmet> Hizmetler { get; set; }
    public DbSet<Veteriner> Veterinerler { get; set; }
    public DbSet<VeterinerCalismaSaati> VeterinerCalismaSaatleri { get; set; }
    public DbSet<VeterinerHizmet> VeterinerHizmetler { get; set; }
    public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }
    public DbSet<Randevu> Randevular { get; set; }
    public DbSet<AsiKaydi> AsiKayitlari { get; set; }
    public DbSet<MuayeneKaydi> MuayeneKayitlari { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Veteriner ve hizmet arasındaki çoktan çoğa ilişki
        modelBuilder.Entity<VeterinerHizmet>()
            .HasKey(vh => new { vh.VeterinerId, vh.HizmetId });
    }
}