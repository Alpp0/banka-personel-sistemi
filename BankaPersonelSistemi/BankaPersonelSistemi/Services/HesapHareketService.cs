using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Data;
using BankaPersonelSistemi.Dtos;
using BankaPersonelSistemi.Entities;
using BankaPersonelSistemi.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankaPersonelSistemi.Services
{
    public class HesapHareketService : IHesapHareketService
    {
        private readonly BankaDbContext _context;
        private readonly IAuditService _auditService;

        public HesapHareketService(BankaDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        public async Task<List<HesapHareketDto>> GetAllAsync()
        {
            return await _context.HesapHareketleri
                .OrderByDescending(x => x.IslemTarihi)
                .Select(x => new HesapHareketDto
                {
                    Id = x.Id,
                    HesapId = x.HesapId,
                    IslemTipi = x.IslemTipi.ToString(),
                    Tutar = x.Tutar,
                    BakiyeSonrasi = x.BakiyeSonrasi,
                    Aciklama = x.Aciklama,
                    IslemTarihi = x.IslemTarihi,
                    PersonelAdi = x.Personel.Ad + " " + x.Personel.Soyad
                })
                .ToListAsync();
        }

        public async Task<List<HesapHareketDto>> GetByHesapIdAsync(int hesapId)
        {
            return await _context.HesapHareketleri
                .Where(x => x.HesapId == hesapId)
                .OrderByDescending(x => x.IslemTarihi)
                .Select(x => new HesapHareketDto
                {
                    Id = x.Id,
                    HesapId = x.HesapId,
                    IslemTipi = x.IslemTipi.ToString(),
                    Tutar = x.Tutar,
                    BakiyeSonrasi = x.BakiyeSonrasi,
                    Aciklama = x.Aciklama,
                    IslemTarihi = x.IslemTarihi,
                    PersonelAdi = x.Personel.Ad + " " + x.Personel.Soyad
                })
                .ToListAsync();
        }

        public async Task<bool> ParaYatirAsync(
            ParaYatirDto dto,
            int personelId)
        {
            var recordUser = await _auditService.GetAktifPersonelKaydiAsync(personelId);

            if (dto.Tutar <= 0)
            {
                throw new Exception("Yatırılacak tutar sıfırdan büyük olmalıdır.");
            }

            var hesap = await _context.Hesaplar
                .FirstOrDefaultAsync(x => x.Id == dto.HesapId);

            if (hesap == null)
            {
                return false;
            }

            if (hesap.HesapDurumu != HesapDurumu.Aktif)
                throw new InvalidOperationException("Pasif hesapta para yatırma işlemi yapılamaz.");

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                hesap.Bakiye += dto.Tutar;

                _context.HesapHareketleri.Add(new HesapHareketi
                {
                    HesapId = hesap.Id,
                    IslemTipi = IslemTipi.ParaYatirma,
                    PersonelId = personelId,
                    Tutar = dto.Tutar,
                    BakiyeSonrasi = hesap.Bakiye,
                    Aciklama = dto.Aciklama ?? "Para yatırma işlemi",
                    IslemTarihi = DateTime.Now,
                    RecordDate = DateTime.Now,
                    RecordUser = recordUser
                });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> ParaCekAsync(
            ParaCekDto dto,
            int personelId)
        {
            var recordUser = await _auditService.GetAktifPersonelKaydiAsync(personelId);

            if (dto.Tutar <= 0)
            {
                throw new Exception("Çekilecek tutar sıfırdan büyük olmalıdır.");
            }

            var hesap = await _context.Hesaplar
                .FirstOrDefaultAsync(x => x.Id == dto.HesapId);

            if (hesap == null)
            {
                return false;
            }

            if (hesap.HesapDurumu != HesapDurumu.Aktif)
                throw new InvalidOperationException("Pasif hesapta para çekme işlemi yapılamaz.");

            if (hesap.Bakiye < dto.Tutar)
            {
                throw new Exception("Hesap bakiyesi yetersiz.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                hesap.Bakiye -= dto.Tutar;

                _context.HesapHareketleri.Add(new HesapHareketi
                {
                    HesapId = hesap.Id,
                    IslemTipi = IslemTipi.ParaCekme,
                    PersonelId = personelId,
                    Tutar = dto.Tutar,
                    BakiyeSonrasi = hesap.Bakiye,
                    Aciklama = dto.Aciklama ?? "Para çekme işlemi",
                    IslemTarihi = DateTime.Now,
                    RecordDate = DateTime.Now,
                    RecordUser = recordUser
                });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> VirmanAsync(
            VirmanDto dto,
            int personelId)
        {
            var recordUser = await _auditService.GetAktifPersonelKaydiAsync(personelId);

            if (dto.KaynakHesapId == dto.HedefHesapId)
            {
                throw new Exception("Kaynak ve hedef hesap aynı olamaz.");
            }

            if (dto.Tutar <= 0)
            {
                throw new Exception("Virman tutarı sıfırdan büyük olmalıdır.");
            }

            var kaynakHesap = await _context.Hesaplar
                .FirstOrDefaultAsync(x => x.Id == dto.KaynakHesapId);

            var hedefHesap = await _context.Hesaplar
                .FirstOrDefaultAsync(x => x.Id == dto.HedefHesapId);

            if (kaynakHesap == null || hedefHesap == null)
            {
                return false;
            }

            if (kaynakHesap.HesapDurumu != HesapDurumu.Aktif || hedefHesap.HesapDurumu != HesapDurumu.Aktif)
                throw new InvalidOperationException("Pasif hesaplar arasında virman yapılamaz.");

            if (kaynakHesap.MusteriId != hedefHesap.MusteriId)
            {
                throw new Exception("Virman yalnızca aynı müşterinin hesapları arasında yapılabilir.");
            }

            if (kaynakHesap.Doviz != hedefHesap.Doviz)
            {
                throw new Exception("Virman yapılacak hesapların döviz türleri aynı olmalıdır.");
            }

            if (kaynakHesap.Bakiye < dto.Tutar)
            {
                throw new Exception("Kaynak hesap bakiyesi yetersiz.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                kaynakHesap.Bakiye -= dto.Tutar;
                hedefHesap.Bakiye += dto.Tutar;

                var aciklama = dto.Aciklama ?? "Virman işlemi";

                _context.HesapHareketleri.Add(new HesapHareketi
                {
                    HesapId = kaynakHesap.Id,
                    IslemTipi = IslemTipi.TransferGiden,
                    PersonelId = personelId,
                    Tutar = dto.Tutar,
                    BakiyeSonrasi = kaynakHesap.Bakiye,
                    Aciklama = $"{aciklama} - Çıkış",
                    IslemTarihi = DateTime.Now,
                    RecordDate = DateTime.Now,
                    RecordUser = recordUser
                });

                _context.HesapHareketleri.Add(new HesapHareketi
                {
                    HesapId = hedefHesap.Id,
                    IslemTipi = IslemTipi.TransferGelen,
                    PersonelId = personelId,
                    Tutar = dto.Tutar,
                    BakiyeSonrasi = hedefHesap.Bakiye,
                    Aciklama = $"{aciklama} - Giriş",
                    IslemTarihi = DateTime.Now,
                    RecordDate = DateTime.Now,
                    RecordUser = recordUser
                });

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
