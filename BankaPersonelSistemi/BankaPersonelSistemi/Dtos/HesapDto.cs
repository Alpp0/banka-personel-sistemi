using BankaPersonelSistemi.Enums;

namespace BankaPersonelSistemi.Dtos
{
    // Hesap bilgilerini frontend'e göndermek için
    public class HesapDto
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
    }


    // Yeni hesap oluşturmak için
    public class HesapOlusturDto
    {
        public int MusteriId { get; set; }

        public int SubeId { get; set; }

        public HesapTipi HesapTipi { get; set; }

        public DovizTipi Doviz { get; set; }
    }


    // Hesap bilgilerini güncellemek için
    public class HesapGuncelleDto
    {
        public HesapTipi? HesapTipi { get; set; }
    }


    // Hesabın durumunu değiştirmek için
    public class HesapDurumDto
    {
        public HesapDurumu HesapDurumu { get; set; }
    }
}