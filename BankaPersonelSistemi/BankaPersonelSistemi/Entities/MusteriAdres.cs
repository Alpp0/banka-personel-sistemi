using BankaPersonelSistemi.Enums;

namespace BankaPersonelSistemi.Entities
{
    public class MusteriAdres
    {
        public int Id { get; set; }

        public int MusteriId { get; set; }

        public string Il { get; set; } = null!;
        public string Ilce { get; set; } = null!;
        public string Mahalle { get; set; } = null!;

        public DateTime RecordDate { get; set; }
        public string RecordUser { get; set; } = null!;

        // Navigation Property
        public virtual Musteri Musteri { get; set; } = null!;
    }
}