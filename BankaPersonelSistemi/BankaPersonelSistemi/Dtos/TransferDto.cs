using BankaPersonelSistemi.Enums;

namespace BankaPersonelSistemi.Dtos
{
    public class TransferDto
    {
        public int Id { get; set; }

        public int GonderenHesapId { get; set; }

        public string? GonderenHesapNo { get; set; }

        public string? GonderenHesapSahibi { get; set; }

        public int? AliciHesapId { get; set; }

        public string? AliciIBAN { get; set; }

        public string? AliciAdSoyad { get; set; }

        public TransferTipi TransferTipi { get; set; }

        public decimal Tutar { get; set; }

        public string? Aciklama { get; set; }

        public DateTime IslemTarihi { get; set; }

        public TransferDurumu TransferDurum { get; set; }
    }
}
