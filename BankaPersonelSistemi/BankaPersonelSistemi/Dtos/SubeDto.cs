namespace BankaPersonelSistemi.Dtos
{
    public class SubeDto
    {
        public int Id { get; set; }

        public string SubeKodu { get; set; }

        public string SubeAdi { get; set; }

        public string Sehir { get; set; }

        public string Ilce { get; set; }

        public bool AktifMi { get; set; }
    }
    public class SubeOlusturDto
    {
        public string SubeAdi { get; set; } = null!;

        public string Sehir { get; set; } = null!;

        public string Ilce { get; set; } = null!;
    }
}