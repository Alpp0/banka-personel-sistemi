using BankaPersonelSistemi.Enums;

namespace BankaPersonelSistemi.Entities { 
public class Hesap
{
    public int Id { get; set; }

    public int MusteriId { get; set; }
    public int SubeId { get; set; }

    public string HesapNo { get; set; } = null!;
    public string IBAN { get; set; } = null!;

    public HesapTipi HesapTipi { get; set; }
    public DovizTipi Doviz { get; set; }
    public HesapDurumu HesapDurumu { get; set; }

    public decimal Bakiye { get; set; }

    public DateTime AcilisTarihi { get; set; }
    public DateTime? KapanisTarihi { get; set; }

    public int AcanPersonelId { get; set; }

    public DateTime RecordDate { get; set; }
    public string RecordUser { get; set; } = null!;

    // Navigation Properties
    public virtual Musteri Musteri { get; set; } = null!;
    public virtual Sube Sube { get; set; } = null!;

    public virtual Personel AcanPersonel { get; set; } = null!;

    public virtual ICollection<HesapHareketi> HesapHareketleri { get; set; }
        = new List<HesapHareketi>();

    public virtual ICollection<Transfer> GonderilenTransferler { get; set; }
        = new List<Transfer>();

    public virtual ICollection<Transfer> AlinanTransferler { get; set; }
        = new List<Transfer>();
        public virtual ICollection<DovizIslemi> KaynakDovizIslemleri { get; set; }
    = new List<DovizIslemi>();

        public virtual ICollection<DovizIslemi> HedefDovizIslemleri { get; set; }
            = new List<DovizIslemi>();
    }
}
