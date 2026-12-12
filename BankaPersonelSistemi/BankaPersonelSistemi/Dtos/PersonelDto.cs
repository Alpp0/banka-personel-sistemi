namespace BankaPersonelSistemi.Dtos
{
    public class PersonelGirisDto
    {
        public string SicilNo { get; set; } = null!;

        public string Sifre { get; set; } = null!;
    }

    public class PersonelDto
    {
        public int Id { get; set; }

        public string TCKN { get; set; } = null!;

        public string SicilNo { get; set; } = null!;

        public string Ad { get; set; } = null!;

        public string Soyad { get; set; } = null!;

        public string Telefon { get; set; } = null!;

        public string Eposta { get; set; } = null!;

        public int UnvanId { get; set; }
        public string UnvanAdi { get; set; } = null!;

        public string Cinsiyet { get; set; } = null!;

        public int SubeId { get; set; }
        public string SubeAdi { get; set; } = null!;

        public bool AktifMi { get; set; }
        public bool YonetimYetkisiVarMi { get; set; }
    }

    public class PersonelOlusturDto
    {
        public string TCKN { get; set; } = null!;

        public string SicilNo { get; set; } = null!;

        public string Ad { get; set; } = null!;

        public string Soyad { get; set; } = null!;

        public string Telefon { get; set; } = null!;

        public string Eposta { get; set; } = null!;

        public int UnvanId { get; set; }

        public string Cinsiyet { get; set; } = null!;

        public int SubeId { get; set; }

        public string Sifre { get; set; } = null!;
    }
}
