namespace BankaPersonelSistemi.Entities
{
    public class Personel
    {
        public int Id { get; set; }

        public string TCKN { get; set; } = null!;
        public string SicilNo { get; set; } = null!;

        public string Ad { get; set; } = null!;
        public string Soyad { get; set; } = null!;

        public string Telefon { get; set; } = null!;
        public string Eposta { get; set; } = null!;

        public int UnvanId { get; set; }

        public string Cinsiyet { get; set; } = null!;

        public int SubeId { get; set; }

        public bool AktifMi { get; set; }

        public DateTime RecordDate { get; set; }
        public string RecordUser { get; set; } = null!;

        public virtual Unvan Unvan { get; set; } = null!;
        public virtual Sube Sube { get; set; } = null!;

        public virtual ICollection<PersonelGiris> PersonelGirisleri { get; set; }
            = new List<PersonelGiris>();

        public virtual ICollection<Hesap> ActigiHesaplar { get; set; }
            = new List<Hesap>();

        public virtual ICollection<Transfer> YaptigiTransferler { get; set; }
            = new List<Transfer>();

        public virtual ICollection<HesapHareketi> YaptigiHesapHareketleri { get; set; }
            = new List<HesapHareketi>();

        public virtual ICollection<DovizIslemi> YaptigiDovizIslemleri { get; set; }
            = new List<DovizIslemi>();
    }
}
