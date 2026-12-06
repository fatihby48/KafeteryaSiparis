using KafeteryaSiparis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KafeteryaSiparis.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Ogrenci> Ogrenciler => Set<Ogrenci>();
    public DbSet<MenuUrunu> MenuUrunleri => Set<MenuUrunu>();
    public DbSet<TeslimSaati> TeslimSaatleri => Set<TeslimSaati>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<SiparisKalemi> SiparisKalemleri => Set<SiparisKalemi>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kullanici>(e =>
        {
            e.ToTable("Kullanicilar");
            e.Property(x => x.Eposta).HasMaxLength(120);
            e.Property(x => x.SifreHash).HasMaxLength(100);
            e.Property(x => x.Rol).HasMaxLength(20);
            e.HasIndex(x => x.Eposta).IsUnique();
        });

        modelBuilder.Entity<Ogrenci>(e =>
        {
            e.ToTable("Ogrenciler");
            e.Property(x => x.OgrenciNo).HasMaxLength(12);
            e.Property(x => x.Ad).HasMaxLength(50);
            e.Property(x => x.Soyad).HasMaxLength(50);
            e.Property(x => x.Bolum).HasMaxLength(100);
            e.Property(x => x.AramaMetni).HasMaxLength(200);
            e.Ignore(x => x.AdSoyad);
            e.HasIndex(x => x.OgrenciNo).IsUnique();
            e.HasOne(x => x.Kullanici).WithOne(k => k.Ogrenci)
                .HasForeignKey<Ogrenci>(x => x.KullaniciId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MenuUrunu>(e =>
        {
            e.ToTable("MenuUrunleri", t => t.HasCheckConstraint("CK_MenuUrunleri_Fiyat", "\"Fiyat\" > 0"));
            e.Property(x => x.Ad).HasMaxLength(80);
            e.Property(x => x.Aciklama).HasMaxLength(400);
            e.Property(x => x.Alerjenler).HasMaxLength(120);
            e.Property(x => x.AramaMetni).HasMaxLength(500);
            e.Property(x => x.Kategori).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Fiyat).HasPrecision(8, 2);
            e.HasIndex(x => x.Ad).IsUnique();
            e.HasIndex(x => x.Kategori);
        });

        modelBuilder.Entity<TeslimSaati>(e =>
        {
            e.ToTable("TeslimSaatleri", t =>
            {
                t.HasCheckConstraint("CK_TeslimSaatleri_Aralik", "\"Bitis\" > \"Baslangic\"");
                t.HasCheckConstraint("CK_TeslimSaatleri_Kapasite", "\"Kapasite\" > 0");
            });
            e.HasIndex(x => x.Baslangic).IsUnique();
        });

        modelBuilder.Entity<Siparis>(e =>
        {
            e.ToTable("Siparisler");
            // Öğrenci iptal ederken yönetici durumu ilerletirse ikinci yazma 409 ile reddedilir.
            e.Property(x => x.Durum).HasConversion<string>().HasMaxLength(20).IsConcurrencyToken();
            e.Property(x => x.Not).HasMaxLength(250);
            e.Property(x => x.ToplamTutar).HasPrecision(10, 2);
            e.HasIndex(x => new { x.TeslimTarihi, x.TeslimSaatiId, x.SiraNo }).IsUnique();
            e.HasOne(x => x.Ogrenci).WithMany(o => o.Siparisler)
                .HasForeignKey(x => x.OgrenciId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.TeslimSaati).WithMany(t => t.Siparisler)
                .HasForeignKey(x => x.TeslimSaatiId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SiparisKalemi>(e =>
        {
            e.ToTable("SiparisKalemleri", t => t.HasCheckConstraint("CK_SiparisKalemleri_Adet", "\"Adet\" > 0"));
            e.Property(x => x.BirimFiyat).HasPrecision(8, 2);
            e.HasIndex(x => new { x.SiparisId, x.MenuUrunuId }).IsUnique();
            e.HasOne(x => x.Siparis).WithMany(s => s.Kalemler)
                .HasForeignKey(x => x.SiparisId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.MenuUrunu).WithMany()
                .HasForeignKey(x => x.MenuUrunuId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
