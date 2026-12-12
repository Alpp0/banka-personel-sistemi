using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Data;
using BankaPersonelSistemi.Dtos;
using BankaPersonelSistemi.Entities;
using BankaPersonelSistemi.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankaPersonelSistemi.Services
{
    public class HesapService : IHesapService
    {
        private readonly BankaDbContext _context;
        private readonly IAuditService _auditService;

        public HesapService(BankaDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        public async Task<List<HesapDto>> GetAllAsync()
        {
            return await _context.Hesaplar
                .Select(h => new HesapDto
                {
                    Id = h.Id,
                    MusteriId = h.MusteriId,
                    SubeId = h.SubeId,
                    HesapNo = h.HesapNo,
                    IBAN = h.IBAN,
                    HesapTipi = h.HesapTipi,
                    Doviz = h.Doviz,
                    HesapDurumu = h.HesapDurumu,
                    Bakiye = h.Bakiye,
                    AcilisTarihi = h.AcilisTarihi,
                    KapanisTarihi = h.KapanisTarihi,
                    AcanPersonelId = h.AcanPersonelId
                })
                .ToListAsync();
        }

        public async Task<HesapDto?> GetByIdAsync(int id)
        {
            return await _context.Hesaplar
                .Where(h => h.Id == id)
                .Select(h => new HesapDto
                {
                    Id = h.Id,
                    MusteriId = h.MusteriId,
                    SubeId = h.SubeId,
                    HesapNo = h.HesapNo,
                    IBAN = h.IBAN,
                    HesapTipi = h.HesapTipi,
                    Doviz = h.Doviz,
                    HesapDurumu = h.HesapDurumu,
                    Bakiye = h.Bakiye,
                    AcilisTarihi = h.AcilisTarihi,
                    KapanisTarihi = h.KapanisTarihi,
                    AcanPersonelId = h.AcanPersonelId
                })
                .FirstOrDefaultAsync();
        }

        public async Task<HesapDto?> GetByHesapNoAsync(string hesapNo)
        {
            return await _context.Hesaplar
                .Where(h => h.HesapNo == hesapNo)
                .Select(h => new HesapDto
                {
                    Id = h.Id,
                    MusteriId = h.MusteriId,
                    SubeId = h.SubeId,
                    HesapNo = h.HesapNo,
                    IBAN = h.IBAN,
                    HesapTipi = h.HesapTipi,
                    Doviz = h.Doviz,
                    HesapDurumu = h.HesapDurumu,
                    Bakiye = h.Bakiye,
                    AcilisTarihi = h.AcilisTarihi,
                    KapanisTarihi = h.KapanisTarihi,
                    AcanPersonelId = h.AcanPersonelId
                })
                .FirstOrDefaultAsync();
        }

        public async Task<HesapDto?> GetByIbanAsync(string iban)
        {
            return await _context.Hesaplar
                .Where(h => h.IBAN == iban)
                .Select(h => new HesapDto
                {
                    Id = h.Id,
                    MusteriId = h.MusteriId,
                    SubeId = h.SubeId,
                    HesapNo = h.HesapNo,
                    IBAN = h.IBAN,
                    HesapTipi = h.HesapTipi,
                    Doviz = h.Doviz,
                    HesapDurumu = h.HesapDurumu,
                    Bakiye = h.Bakiye,
                    AcilisTarihi = h.AcilisTarihi,
                    KapanisTarihi = h.KapanisTarihi,
                    AcanPersonelId = h.AcanPersonelId
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<HesapDto>> GetByMusteriIdAsync(int musteriId)
        {
            return await _context.Hesaplar
                .Where(h => h.MusteriId == musteriId)
                .Select(h => new HesapDto
                {
                    Id = h.Id,
                    MusteriId = h.MusteriId,
                    SubeId = h.SubeId,
                    HesapNo = h.HesapNo,
                    IBAN = h.IBAN,
                    HesapTipi = h.HesapTipi,
                    Doviz = h.Doviz,
                    HesapDurumu = h.HesapDurumu,
                    Bakiye = h.Bakiye,
                    AcilisTarihi = h.AcilisTarihi,
                    KapanisTarihi = h.KapanisTarihi,
                    AcanPersonelId = h.AcanPersonelId
                })
                .ToListAsync();
        }

        public async Task<HesapDto> HesapOlusturAsync(
            HesapOlusturDto dto,
            int personelId)
        {
            var recordUser = await _auditService.GetAktifPersonelKaydiAsync(personelId);

            var musteriVarMi = await _context.Musteriler
                .AnyAsync(m => m.Id == dto.MusteriId);

            if (!musteriVarMi)
            {
                throw new Exception("Müşteri bulunamadı.");
            }

            var subeVarMi = await _context.Subeler
                .AnyAsync(s => s.Id == dto.SubeId);

            if (!subeVarMi)
            {
                throw new Exception("Şube bulunamadı.");
            }

            var personelVarMi = await _context.Personel
                .AnyAsync(p => p.Id == personelId && p.AktifMi);

            if (!personelVarMi)
            {
                throw new Exception("İşlemi yapan aktif personel bulunamadı.");
            }

            var hesap = new Hesap
            {
                MusteriId = dto.MusteriId,
                SubeId = dto.SubeId,
                HesapNo = HesapNoOlustur(),
                IBAN = IbanOlustur(),
                HesapTipi = dto.HesapTipi,
                Doviz = dto.Doviz,
                HesapDurumu = HesapDurumu.Aktif,
                Bakiye = 0,
                AcilisTarihi = DateTime.Now,
                KapanisTarihi = null,
                AcanPersonelId = personelId,
                RecordDate = DateTime.Now,
                RecordUser = recordUser
            };

            _context.Hesaplar.Add(hesap);

            await _context.SaveChangesAsync();

            return new HesapDto
            {
                Id = hesap.Id,
                MusteriId = hesap.MusteriId,
                SubeId = hesap.SubeId,
                HesapNo = hesap.HesapNo,
                IBAN = hesap.IBAN,
                HesapTipi = hesap.HesapTipi,
                Doviz = hesap.Doviz,
                HesapDurumu = hesap.HesapDurumu,
                Bakiye = hesap.Bakiye,
                AcilisTarihi = hesap.AcilisTarihi,
                KapanisTarihi = hesap.KapanisTarihi,
                AcanPersonelId = hesap.AcanPersonelId
            };
        }

        public async Task<bool> HesapGuncelleAsync(
            int id,
            HesapGuncelleDto dto)
        {
            var hesap = await _context.Hesaplar
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hesap == null)
            {
                return false;
            }

            if (dto.HesapTipi.HasValue)
            {
                hesap.HesapTipi = dto.HesapTipi.Value;
            }

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> HesapDurumDegistirAsync(
            int id,
            HesapDurumDto dto)
        {
            var hesap = await _context.Hesaplar
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hesap == null)
            {
                return false;
            }

            if (dto.HesapDurumu == HesapDurumu.Pasif && hesap.Bakiye != 0)
                throw new Exception("Bakiyesi sıfır olmayan hesap pasife alınamaz.");

            hesap.HesapDurumu = dto.HesapDurumu;
            hesap.KapanisTarihi = dto.HesapDurumu == HesapDurumu.Pasif
                ? DateTime.Now
                : null;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> HesapPasifeAlAsync(int id)
        {
            var hesap = await _context.Hesaplar
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hesap == null)
            {
                return false;
            }

            if (hesap.Bakiye != 0)
                throw new Exception("Bakiyesi sıfır olmayan hesap pasife alınamaz.");

            hesap.HesapDurumu = HesapDurumu.Pasif;
            hesap.KapanisTarihi = DateTime.Now;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<HesapSilmeSonucu> HesapSilAsync(int id)
        {
            var hesap = await _context.Hesaplar
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hesap == null)
            {
                return HesapSilmeSonucu.Bulunamadi;
            }

            if (hesap.Bakiye != 0)
            {
                return HesapSilmeSonucu.BakiyeVar;
            }

            var islemGecmisiVar = await _context.HesapHareketleri
                .AnyAsync(h => h.HesapId == id)
                || await _context.Transferler.AnyAsync(t =>
                    t.GonderenHesapId == id || t.AliciHesapId == id)
                || await _context.DovizIslemleri.AnyAsync(d =>
                    d.KaynakHesapId == id || d.HedefHesapId == id);

            if (islemGecmisiVar)
            {
                return HesapSilmeSonucu.IslemGecmisiVar;
            }

            _context.Hesaplar.Remove(hesap);
            await _context.SaveChangesAsync();

            return HesapSilmeSonucu.Basarili;
        }

        private string HesapNoOlustur()
        {
            return DateTime.Now.ToString("yyyyMMddHHmmssfff");
        }

        private string IbanOlustur()
        {
            const int ibanNumericLength = 24;
            var digits = new char[ibanNumericLength];

            for (int i = 0; i < ibanNumericLength; i++)
            {
                digits[i] = (char)('0' + Random.Shared.Next(0, 10));
            }

            return "TR" + new string(digits);
        }
    }
}
