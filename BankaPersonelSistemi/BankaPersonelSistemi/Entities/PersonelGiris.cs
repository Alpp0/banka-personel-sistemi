using BankaPersonelSistemi.Enums;

namespace BankaPersonelSistemi.Entities
{
    public class PersonelGiris
    {
        public int Id { get; set; }

        public int PersonelId { get; set; }

        public string SifreHash { get; set; } = null!;

        public DateTime? SonGirisTarihi { get; set; }

        public DateTime RecordDate { get; set; }
        public string RecordUser { get; set; } = null!;

        // Navigation Property
        public virtual Personel Personel { get; set; } = null!;
    }
}