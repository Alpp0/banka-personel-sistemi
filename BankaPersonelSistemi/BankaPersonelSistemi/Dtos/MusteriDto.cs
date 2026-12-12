using BankaPersonelSistemi.Enums;

namespace BankaPersonelSistemi.Dtos
{
    public class MusteriDto
    {
        public int Id { get; set; }

        public string? MusteriNo { get; set; }

        public MusteriTipi MusteriTipi { get; set; }

        public string? TCKN { get; set; }

        public string? VKN { get; set; }

        public string? Ad { get; set; }

        public string? Soyad { get; set; }

        public Cinsiyet Cinsiyet { get; set; }

        public string? FirmaUnvani { get; set; }

        public DateTime? DogumTarihi { get; set; }

        public string? Eposta { get; set; }

        public int SubeId { get; set; }

        public bool AktifMi { get; set; }
    }

    public class MusteriDetayDto : MusteriDto
    {
        public string? TelefonNo { get; set; }
        public List<MusteriTelefonDetayDto> Telefonlar { get; set; } = new();
        public string? Il { get; set; }
        public string? Ilce { get; set; }
        public string? Mahalle { get; set; }
        public string? SubeAdi { get; set; }
    }

    public class MusteriTelefonDetayDto
    {
        public string TelefonNo { get; set; } = string.Empty;
        public bool BirincilMi { get; set; }
    }


    public class MusteriOlusturDto
    {
        public MusteriTipi MusteriTipi { get; set; }

        public string? TCKN { get; set; }

        public string? VKN { get; set; }

        public string? Ad { get; set; }

        public string? Soyad { get; set; }

        public Cinsiyet? Cinsiyet { get; set; }

        public string? FirmaUnvani { get; set; }

        public DateTime? DogumTarihi { get; set; }

        public string? Eposta { get; set; }

        public int SubeId { get; set; }

        public string? TelefonNo { get; set; }

        public List<MusteriTelefonOlusturDto> Telefonlar { get; set; } = new();

        public string? Il { get; set; }

        public string? Ilce { get; set; }

        public string? Mahalle { get; set; }
    }

    public class MusteriTelefonOlusturDto
    {
        public string TelefonNo { get; set; } = string.Empty;
        public bool BirincilMi { get; set; }
    }


    public class MusteriGuncelleDto
    {
        public string? Ad { get; set; }

        public string? Soyad { get; set; }

        public Cinsiyet? Cinsiyet { get; set; }

        public string? FirmaUnvani { get; set; }

        public DateTime? DogumTarihi { get; set; }

        public string? Eposta { get; set; }

        public string? TelefonNo { get; set; }

        public List<MusteriTelefonOlusturDto> Telefonlar { get; set; } = new();

        public string? Il { get; set; }

        public string? Ilce { get; set; }

        public string? Mahalle { get; set; }
    }


    public class MusteriDurumDto
    {
        public bool AktifMi { get; set; }
    }
}
