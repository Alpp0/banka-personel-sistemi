using BankaPersonelSistemi.Enums;

namespace BankaPersonelSistemi.Entities
{
    public class Unvan
    {
        public int Id { get; set; }

        public string UnvanAdi { get; set; } = null!;

        // Navigation Properties
        public virtual ICollection<Personel> PersonelListesi { get; set; }
            = new List<Personel>();
    } }
