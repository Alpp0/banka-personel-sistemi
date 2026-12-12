using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Data;
using BankaPersonelSistemi.Dtos;
using BankaPersonelSistemi.Entities;
using BankaPersonelSistemi.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankaPersonelSistemi.Services
{
    public class TransferService : ITransferService
    {
        private const decimal GunlukTransferLimiti = 50000m;
        private readonly BankaDbContext _context;
        private readonly IAuditService _auditService;

        public TransferService(BankaDbContext context, IAuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        public async Task<List<TransferDto>> GetAllAsync()
        {
            return await _context.Transferler
                .Select(x => new TransferDto
                {
                    Id = x.Id,
                    GonderenHesapId = x.GonderenHesapId,
                    GonderenHesapNo = x.GonderenHesap.HesapNo,
                    GonderenHesapSahibi = (x.GonderenHesap.Musteri.Ad ?? "") + " " + (x.GonderenHesap.Musteri.Soyad ?? ""),
                    AliciHesapId = x.AliciHesapId,
                    AliciIBAN = x.AliciIBAN,
                    AliciAdSoyad = x.AliciAdSoyad,
                    TransferTipi = x.TransferTipi,
                    Tutar = x.Tutar,
                    Aciklama = x.Aciklama,
                    IslemTarihi = x.IslemTarihi,
                    TransferDurum = x.TransferDurum
                })
                .ToListAsync();
        }

        public async Task<TransferDto?> GetByIdAsync(int id)
        {
            return await _context.Transferler
                .Where(x => x.Id == id)
                .Select(x => new TransferDto
                {
                    Id = x.Id,
                    GonderenHesapId = x.GonderenHesapId,
                    GonderenHesapNo = x.GonderenHesap.HesapNo,
                    GonderenHesapSahibi = (x.GonderenHesap.Musteri.Ad ?? "") + " " + (x.GonderenHesap.Musteri.Soyad ?? ""),
                    AliciHesapId = x.AliciHesapId,
                    AliciIBAN = x.AliciIBAN,
                    AliciAdSoyad = x.AliciAdSoyad,
                    TransferTipi = x.TransferTipi,
                    Tutar = x.Tutar,
                    Aciklama = x.Aciklama,
                    IslemTarihi = x.IslemTarihi,
                    TransferDurum = x.TransferDurum
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<TransferDto>> GetByHesapIdAsync(int hesapId)
        {
            return await _context.Transferler
                .Where(x => x.GonderenHesapId == hesapId || x.AliciHesapId == hesapId)
                .Select(x => new TransferDto
                {
                    Id = x.Id,
                    GonderenHesapId = x.GonderenHesapId,
                    GonderenHesapNo = x.GonderenHesap.HesapNo,
                    GonderenHesapSahibi = (x.GonderenHesap.Musteri.Ad ?? "") + " " + (x.GonderenHesap.Musteri.Soyad ?? ""),
                    AliciHesapId = x.AliciHesapId,
                    AliciIBAN = x.AliciIBAN,
                    AliciAdSoyad = x.AliciAdSoyad,
                    TransferTipi = x.TransferTipi,
                    Tutar = x.Tutar,
                    Aciklama = x.Aciklama,
                    IslemTarihi = x.IslemTarihi,
                    TransferDurum = x.TransferDurum
                })
                .ToListAsync();
        }

        public async Task<bool> TransferYapAsync(
            TransferDto dto,
            int personelId)
        {
            var recordUser = await _auditService.GetAktifPersonelKaydiAsync(personelId);

            if (dto.Tutar <= 0)
            {
                throw new Exception("Transfer tutarı sıfırdan büyük olmalıdır.");
            }

            if (!dto.AliciHesapId.HasValue)
            {
                throw new Exception("Alıcı hesap bilgisi zorunludur.");
            }

            if (dto.GonderenHesapId == dto.AliciHesapId.Value)
            {
                throw new Exception("Gönderen ve alıcı hesap aynı olamaz.");
            }

            var gonderen = await _context.Hesaplar
                .FirstOrDefaultAsync(x => x.Id == dto.GonderenHesapId);

            var alici = await _context.Hesaplar
                .FirstOrDefaultAsync(x => x.Id == dto.AliciHesapId.Value);

            if (gonderen == null || alici == null)
            {
                return false;
            }

            if (gonderen.HesapDurumu != HesapDurumu.Aktif || alici.HesapDurumu != HesapDurumu.Aktif)
                throw new InvalidOperationException("Pasif hesaptan transfer yapılamaz veya pasif hesaba transfer gönderilemez.");

            if (gonderen.Doviz != alici.Doviz)
            {
                throw new Exception("Farklı döviz türündeki hesaplar arasında doğrudan transfer yapılamaz.");
            }

            if (gonderen.Bakiye < dto.Tutar)
            {
                throw new Exception("Gönderen hesap bakiyesi yetersiz.");
            }

            var bugun = DateTime.Today;
            var yarin = bugun.AddDays(1);
            var bugunkuToplam = await _context.Transferler
                .Where(x => x.GonderenHesapId == dto.GonderenHesapId
                    && x.TransferDurum == TransferDurumu.Basarili
                    && x.IslemTarihi >= bugun
                    && x.IslemTarihi < yarin)
                .SumAsync(x => (decimal?)x.Tutar) ?? 0m;

            if (bugunkuToplam + dto.Tutar > GunlukTransferLimiti)
            {
                var kalanLimit = GunlukTransferLimiti - bugunkuToplam;
                throw new Exception($"Günlük transfer limiti 50.000 TL'dir. Kalan limit: {kalanLimit:N2} TL.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                gonderen.Bakiye -= dto.Tutar;
                alici.Bakiye += dto.Tutar;

                var transfer = new Transfer
                {
                    GonderenHesapId = dto.GonderenHesapId,
                    AliciHesapId = dto.AliciHesapId.Value,
                    AliciIBAN = dto.AliciIBAN ?? alici.IBAN,
                    AliciAdSoyad = dto.AliciAdSoyad ?? string.Empty,
                    TransferTipi = dto.TransferTipi,
                    Tutar = dto.Tutar,
                    Aciklama = dto.Aciklama ?? "Transfer işlemi",
                    PersonelId = personelId,
                    IslemTarihi = DateTime.Now,
                    TransferDurum = TransferDurumu.Basarili,
                    RecordDate = DateTime.Now,
                    RecordUser = recordUser
                };

                _context.Transferler.Add(transfer);
                await _context.SaveChangesAsync();

                _context.HesapHareketleri.Add(new HesapHareketi
                {
                    HesapId = gonderen.Id,
                    IslemTipi = IslemTipi.TransferGiden,
                    TransferId = transfer.Id,
                    PersonelId = personelId,
                    Tutar = dto.Tutar,
                    BakiyeSonrasi = gonderen.Bakiye,
                    Aciklama = $"{transfer.Aciklama} - Çıkış",
                    IslemTarihi = transfer.IslemTarihi,
                    RecordDate = DateTime.Now,
                    RecordUser = recordUser
                });

                _context.HesapHareketleri.Add(new HesapHareketi
                {
                    HesapId = alici.Id,
                    IslemTipi = IslemTipi.TransferGelen,
                    TransferId = transfer.Id,
                    PersonelId = personelId,
                    Tutar = dto.Tutar,
                    BakiyeSonrasi = alici.Bakiye,
                    Aciklama = $"{transfer.Aciklama} - Giriş",
                    IslemTarihi = transfer.IslemTarihi,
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
