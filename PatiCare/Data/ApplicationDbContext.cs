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

        // Veteriner ve hizmet bileşik anahtarı
        modelBuilder.Entity<VeterinerHizmet>()
            .HasKey(vh => new { vh.VeterinerId, vh.HizmetId });

        // Klinik ve çalışma saatleri ilişkisi
        modelBuilder.Entity<KlinikCalismaSaati>()
            .HasOne(kcs => kcs.Klinik)
            .WithMany()
            .HasForeignKey(kcs => kcs.KlinikId)
            .OnDelete(DeleteBehavior.Restrict);
        // Kullanıcı ve veteriner ilişkisi
        modelBuilder.Entity<Veteriner>()
            .HasOne(v => v.ApplicationUser)
            .WithOne()
            .HasForeignKey<Veteriner>(v => v.ApplicationUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Kullanıcı ve evcil hayvan ilişkisi
        modelBuilder.Entity<EvcilHayvan>()
            .HasOne(e => e.Sahip)
            .WithMany()
            .HasForeignKey(e => e.SahipId)
            .OnDelete(DeleteBehavior.Restrict);
        // Veteriner ve çalışma saatleri ilişkisi
        modelBuilder.Entity<VeterinerCalismaSaati>()
            .HasOne(vcs => vcs.Veteriner)
            .WithMany()
            .HasForeignKey(vcs => vcs.VeterinerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Veteriner ve VeterinerHizmet ilişkisi
        modelBuilder.Entity<VeterinerHizmet>()
            .HasOne(vh => vh.Veteriner)
            .WithMany()
            .HasForeignKey(vh => vh.VeterinerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Hizmet ve VeterinerHizmet ilişkisi
        modelBuilder.Entity<VeterinerHizmet>()
            .HasOne(vh => vh.Hizmet)
            .WithMany()
            .HasForeignKey(vh => vh.HizmetId)
            .OnDelete(DeleteBehavior.Restrict);

        // Randevu ve evcil hayvan ilişkisi
        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.EvcilHayvan)
            .WithMany()
            .HasForeignKey(r => r.EvcilHayvanId)
            .OnDelete(DeleteBehavior.Restrict);

        // Randevu ve veteriner ilişkisi
        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.Veteriner)
            .WithMany()
            .HasForeignKey(r => r.VeterinerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Randevu ve hizmet ilişkisi
        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.Hizmet)
            .WithMany()
            .HasForeignKey(r => r.HizmetId)
            .OnDelete(DeleteBehavior.Restrict);
        // Aşı kaydı ve evcil hayvan ilişkisi
        modelBuilder.Entity<AsiKaydi>()
            .HasOne(a => a.EvcilHayvan)
            .WithMany()
            .HasForeignKey(a => a.EvcilHayvanId)
            .OnDelete(DeleteBehavior.Restrict);

        // Aşı kaydı ve veteriner ilişkisi
        modelBuilder.Entity<AsiKaydi>()
            .HasOne(a => a.Veteriner)
            .WithMany()
            .HasForeignKey(a => a.VeterinerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Randevu ve muayene kaydı ilişkisi

        modelBuilder.Entity<MuayeneKaydi>()
            .HasOne(m => m.Randevu)
            .WithOne()
            .HasForeignKey<MuayeneKaydi>(m => m.RandevuId)
            .OnDelete(DeleteBehavior.Restrict);

        // Aynı klinik için aynı gün tekrar eklenemez
        modelBuilder.Entity<KlinikCalismaSaati>()
            .HasIndex(kcs => new { kcs.KlinikId, kcs.Gun })
            .IsUnique();

        // Aynı çalışma saati tekrar eklenemez
        modelBuilder.Entity<VeterinerCalismaSaati>()
            .HasIndex(vcs => new
            {
                vcs.VeterinerId,
                vcs.Gun,
                vcs.BaslangicSaati,
                vcs.BitisSaati
            })
            .IsUnique();

        // Randevu sorgularını hızlandırmak için indeks
        modelBuilder.Entity<Randevu>()
            .HasIndex(r => new
            {
                r.VeterinerId,
                r.BaslangicZamani
            });
    }
}