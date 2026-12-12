using BankaPersonelSistemi.Enums;

namespace BankaPersonelSistemi.Entities
{
    public class Transfer
    {
        public int Id { get; set; }

        public int GonderenHesapId { get; set; }

        public int? AliciHesapId { get; set; }

        public string AliciIBAN { get; set; } = null!;

        public string AliciAdSoyad { get; set; } = null!;

        public TransferTipi TransferTipi { get; set; }

        public decimal Tutar { get; set; }

        public string Aciklama { get; set; } = null!;

        public DateTime IslemTarihi { get; set; }

        public int? PersonelId { get; set; }

        public TransferDurumu TransferDurum { get; set; }

        public DateTime RecordDate { get; set; }
        public string RecordUser { get; set; } = null!;

        // Navigation Properties
        public virtual Hesap GonderenHesap { get; set; } = null!;

        public virtual Hesap? AliciHesap { get; set; }

        public virtual Personel? Personel { get; set; }

        public virtual ICollection<HesapHareketi> HesapHareketleri { get; set; }
            = new List<HesapHareketi>();
    }
}