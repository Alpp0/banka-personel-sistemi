using BankaPersonelSistemi.Enums;

namespace BankaPersonelSistemi.Entities
{
    public class Musteri
    {
        public int Id { get; set; }

        public string MusteriNo { get; set; } = null!;

        public MusteriTipi MusteriTipi { get; set; }

        public string? TCKN { get; set; }
        public string? VKN { get; set; }

        public string? Ad { get; set; }
        public string? Soyad { get; set; }

        public Cinsiyet Cinsiyet { get; set; } = Cinsiyet.Belirtilmedi;

        public string? FirmaUnvani { get; set; }

        public DateTime? DogumTarihi { get; set; }

        public string Eposta { get; set; } = null!;

        public bool AktifMi { get; set; }

        public int SubeId { get; set; }

        public DateTime RecordDate { get; set; }
        public string RecordUser { get; set; } = null!;

        // Navigation Properties
        public virtual Sube Sube { get; set; } = null!;

        public virtual ICollection<MusteriTelefon> Telefonlar { get; set; }
            = new List<MusteriTelefon>();

        public virtual ICollection<MusteriAdres> Adresler { get; set; }
            = new List<MusteriAdres>();

        public virtual ICollection<Hesap> Hesaplar { get; set; }
            = new List<Hesap>();
        public virtual ICollection<DovizIslemi> YaptigiDovizIslemleri { get; set; }
    = new List<DovizIslemi>();
    }
}
