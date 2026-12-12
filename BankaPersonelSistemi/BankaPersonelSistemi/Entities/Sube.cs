using BankaPersonelSistemi.Enums;

namespace BankaPersonelSistemi.Entities
{
    public class Sube
    {
        public int Id { get; set; }

        public string SubeKodu { get; set; } = null!;
        public string SubeAdi { get; set; } = null!;

        public string Sehir { get; set; } = null!;
        public string Ilce { get; set; } = null!;

        public bool AktifMi { get; set; }

        public DateTime RecordDate { get; set; }
        public string RecordUser { get; set; } = null!;

        // Navigation Properties
        public virtual ICollection<Personel> PersonelListesi { get; set; }
            = new List<Personel>();

        public virtual ICollection<Musteri> Musteriler { get; set; }
            = new List<Musteri>();

        public virtual ICollection<Hesap> Hesaplar { get; set; }
            = new List<Hesap>();
    }
}
