namespace BankaPersonelSistemi.Dtos
{
    public class HesapHareketDto
    {
        public int Id { get; set; }

        public int HesapId { get; set; }

        public string IslemTipi { get; set; } = null!;

        public decimal Tutar { get; set; }

        public decimal BakiyeSonrasi { get; set; }

        public string? Aciklama { get; set; }

        public DateTime IslemTarihi { get; set; }
        public string? PersonelAdi { get; set; }
    }


    public class ParaYatirDto
    {
        public int HesapId { get; set; }

        public decimal Tutar { get; set; }

        public string? Aciklama { get; set; }
    }


    public class ParaCekDto
    {
        public int HesapId { get; set; }

        public decimal Tutar { get; set; }

        public string? Aciklama { get; set; }
    }


    public class VirmanDto
    {
        public int KaynakHesapId { get; set; }

        public int HedefHesapId { get; set; }

        public decimal Tutar { get; set; }

        public string? Aciklama { get; set; }
    }
}
