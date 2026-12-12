using BankaPersonelSistemi.Enums;

namespace BankaPersonelSistemi.Entities;

public class DovizIslemi
{
    public int Id { get; set; }

    public int MusteriId { get; set; }

    public int KaynakHesapId { get; set; }
    public int HedefHesapId { get; set; }

    public DovizIslemTipi IslemTipi { get; set; }

    public DovizTipi KaynakDoviz { get; set; }
    public DovizTipi HedefDoviz { get; set; }

    public decimal Kur { get; set; }

    public decimal KaynakTutar { get; set; }
    public decimal HedefTutar { get; set; }

    public int PersonelId { get; set; }

    public DateTime IslemTarihi { get; set; }

    public DateTime RecordDate { get; set; }
    public string RecordUser { get; set; } = null!;

    // Navigation Properties
    public virtual Musteri Musteri { get; set; } = null!;

    public virtual Hesap KaynakHesap { get; set; } = null!;
    public virtual Hesap HedefHesap { get; set; } = null!;

    public virtual Personel Personel { get; set; } = null!;
}