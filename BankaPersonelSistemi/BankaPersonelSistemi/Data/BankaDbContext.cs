using BankaPersonelSistemi.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaPersonelSistemi.Data;

public class BankaDbContext : DbContext
{
    public BankaDbContext(DbContextOptions<BankaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Sube> Subeler { get; set; }
    public DbSet<Unvan> Unvanlar { get; set; }
    public DbSet<Personel> Personel { get; set; }
    public DbSet<PersonelGiris> PersonelGirisleri { get; set; }

    public DbSet<Musteri> Musteriler { get; set; }
    public DbSet<MusteriTelefon> MusteriTelefonlari { get; set; }
    public DbSet<MusteriAdres> MusteriAdresleri { get; set; }

    public DbSet<Hesap> Hesaplar { get; set; }
    public DbSet<HesapHareketi> HesapHareketleri { get; set; }

    public DbSet<Transfer> Transferler { get; set; }

    public DbSet<DovizIslemi> DovizIslemleri { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Hesap>()
            .Property(x => x.Bakiye)
            .HasPrecision(18, 2);

        modelBuilder.Entity<HesapHareketi>()
            .Property(x => x.Tutar)
            .HasPrecision(18, 2);

        modelBuilder.Entity<HesapHareketi>()
            .Property(x => x.BakiyeSonrasi)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Transfer>()
            .Property(x => x.Tutar)
            .HasPrecision(18, 2);

        modelBuilder.Entity<DovizIslemi>()
            .Property(x => x.KaynakTutar)
            .HasPrecision(18, 2);

        modelBuilder.Entity<DovizIslemi>()
            .Property(x => x.HedefTutar)
            .HasPrecision(18, 2);

        modelBuilder.Entity<DovizIslemi>()
            .Property(x => x.Kur)
            .HasPrecision(18, 6);

        modelBuilder.Entity<Personel>()
            .ToTable("Personel");

        modelBuilder.Entity<Personel>()
            .HasOne(x => x.Sube)
            .WithMany(x => x.PersonelListesi)
            .HasForeignKey(x => x.SubeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Personel>()
            .HasOne(x => x.Unvan)
            .WithMany(x => x.PersonelListesi)
            .HasForeignKey(x => x.UnvanId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Musteri>()
            .HasOne(x => x.Sube)
            .WithMany(x => x.Musteriler)
            .HasForeignKey(x => x.SubeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Musteri>()
            .Property(x => x.Cinsiyet)
            .HasConversion(
                cinsiyet => cinsiyet == Enums.Cinsiyet.Kadin ? "Kadın" : cinsiyet == Enums.Cinsiyet.Erkek ? "Erkek" : string.Empty,
                deger => deger == "Kadın" || deger == "Kadin" ? Enums.Cinsiyet.Kadin : deger == "Erkek" ? Enums.Cinsiyet.Erkek : Enums.Cinsiyet.Belirtilmedi);

        modelBuilder.Entity<Musteri>()
            .HasIndex(x => x.TCKN)
            .IsUnique()
            .HasFilter("[TCKN] IS NOT NULL");

        modelBuilder.Entity<Musteri>()
            .HasIndex(x => x.VKN)
            .IsUnique()
            .HasFilter("[VKN] IS NOT NULL");

        modelBuilder.Entity<Personel>()
            .HasIndex(x => x.TCKN)
            .IsUnique();

        modelBuilder.Entity<Personel>()
            .HasIndex(x => x.SicilNo)
            .IsUnique();

        modelBuilder.Entity<Personel>()
            .HasIndex(x => x.Eposta)
            .IsUnique();

        modelBuilder.Entity<Hesap>()
            .HasIndex(x => x.HesapNo)
            .IsUnique();

        modelBuilder.Entity<Hesap>()
            .HasIndex(x => x.IBAN)
            .IsUnique();

        modelBuilder.Entity<Hesap>()
            .HasOne(x => x.Sube)
            .WithMany(x => x.Hesaplar)
            .HasForeignKey(x => x.SubeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Hesap>()
            .HasOne(x => x.Musteri)
            .WithMany(x => x.Hesaplar)
            .HasForeignKey(x => x.MusteriId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Hesap>()
            .HasOne(x => x.AcanPersonel)
            .WithMany(x => x.ActigiHesaplar)
            .HasForeignKey(x => x.AcanPersonelId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Transfer>()
            .HasOne(x => x.GonderenHesap)
            .WithMany(x => x.GonderilenTransferler)
            .HasForeignKey(x => x.GonderenHesapId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Transfer>()
            .HasOne(x => x.AliciHesap)
            .WithMany(x => x.AlinanTransferler)
            .HasForeignKey(x => x.AliciHesapId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<HesapHareketi>()
            .HasOne(x => x.Personel)
            .WithMany(x => x.YaptigiHesapHareketleri)
            .HasForeignKey(x => x.PersonelId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DovizIslemi>()
            .HasOne(x => x.KaynakHesap)
            .WithMany(x => x.KaynakDovizIslemleri)
            .HasForeignKey(x => x.KaynakHesapId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DovizIslemi>()
            .HasOne(x => x.HedefHesap)
            .WithMany(x => x.HedefDovizIslemleri)
            .HasForeignKey(x => x.HedefHesapId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
