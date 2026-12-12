using BankaPersonelSistemi.Enums;

namespace BankaPersonelSistemi.Entities
{
    public class HesapHareketi
    {
        public int Id { get; set; }

        public int HesapId { get; set; }

        public IslemTipi IslemTipi { get; set; }

        public int? TransferId { get; set; }

        // İşlemi şube personeli yaptıysa personel burada tutulur.
        public int? PersonelId { get; set; }

        public decimal Tutar { get; set; }

        public decimal BakiyeSonrasi { get; set; }

        public string Aciklama { get; set; } = null!;

        public DateTime IslemTarihi { get; set; }

        public DateTime RecordDate { get; set; }
        public string RecordUser { get; set; } = null!;

        // Navigation Properties
        public virtual Hesap Hesap { get; set; } = null!;

        public virtual Transfer? Transfer { get; set; }

        public virtual Personel? Personel { get; set; }
    }
}