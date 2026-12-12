using BankaPersonelSistemi.Enums;

namespace BankaPersonelSistemi.Dtos
{
    public class DovizIslemDto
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

        public DateTime IslemTarihi { get; set; }

    }

    public class DovizKurDto
    {
        public decimal UsdAlis { get; set; }
        public decimal UsdSatis { get; set; }
        public decimal EurAlis { get; set; }
        public decimal EurSatis { get; set; }
    }
}
