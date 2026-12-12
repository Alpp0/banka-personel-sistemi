using BankaPersonelSistemi.Enums;

namespace BankaPersonelSistemi.Entities
{
    public class MusteriTelefon
    {
        public int Id { get; set; }

        public int MusteriId { get; set; }

        public string TelefonNo { get; set; } = null!;

        public bool BirincilMi { get; set; }

        public DateTime RecordDate { get; set; }
        public string RecordUser { get; set; } = null!;

        // Navigation Property
        public virtual Musteri Musteri { get; set; } = null!;
    }
}