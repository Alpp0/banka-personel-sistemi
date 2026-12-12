using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Data;
using BankaPersonelSistemi.Dtos;
using BankaPersonelSistemi.Entities;
using BankaPersonelSistemi.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankaPersonelSistemi.Services
{
    public class DovizIslemService : IDovizIslemService
    {
        private readonly BankaDbContext _context;
        private readonly DovizKurDto _kurlar;
        private readonly IAuditService _auditService;

        public DovizIslemService(BankaDbContext context, IConfiguration configuration, IAuditService auditService)
        {
            _context = context;
            _kurlar = configuration.GetSection("DovizKurlari").Get<DovizKurDto>() ?? throw new InvalidOperationException("Döviz kuru ayarları bulunamadı.");
            _auditService = auditService;
        }

        public DovizKurDto GetKurlar() => _kurlar;

        public async Task<List<DovizIslemDto>> GetAllAsync()
        {
            return await _context.DovizIslemleri
                .Select(x => new DovizIslemDto
                {
                    Id = x.Id,
                    MusteriId = x.MusteriId,
                    KaynakHesapId = x.KaynakHesapId,
                    HedefHesapId = x.HedefHesapId,
                    IslemTipi = x.IslemTipi,
                    KaynakDoviz = x.KaynakDoviz,
                    HedefDoviz = x.HedefDoviz,
                    Kur = x.Kur,
                    KaynakTutar = x.KaynakTutar,
                    HedefTutar = x.HedefTutar,
                    IslemTarihi = x.IslemTarihi
                })
                .ToListAsync();
        }

        public async Task<DovizIslemDto?> GetByIdAsync(int id)
        {
            return await _context.DovizIslemleri
                .Where(x => x.Id == id)
                .Select(x => new DovizIslemDto
                {
                    Id = x.Id,
                    MusteriId = x.MusteriId,
                    KaynakHesapId = x.KaynakHesapId,
                    HedefHesapId = x.HedefHesapId,
                    IslemTipi = x.IslemTipi,
                    KaynakDoviz = x.KaynakDoviz,
                    HedefDoviz = x.HedefDoviz,
                    Kur = x.Kur,
                    KaynakTutar = x.KaynakTutar,
                    HedefTutar = x.HedefTutar,
                    IslemTarihi = x.IslemTarihi
                })
                .FirstOrDefaultAsync();
        }

        public async Task<List<DovizIslemDto>> GetByMusteriIdAsync(int musteriId)
        {
            return await _context.DovizIslemleri
                .Where(x => x.MusteriId == musteriId)
                .Select(x => new DovizIslemDto
                {
                    Id = x.Id,
                    MusteriId = x.MusteriId,
                    KaynakHesapId = x.KaynakHesapId,
                    HedefHesapId = x.HedefHesapId,
                    IslemTipi = x.IslemTipi,
                    KaynakDoviz = x.KaynakDoviz,
                    HedefDoviz = x.HedefDoviz,
                    Kur = x.Kur,
                    KaynakTutar = x.KaynakTutar,
                    HedefTutar = x.HedefTutar,
                    IslemTarihi = x.IslemTarihi
                })
                .ToListAsync();
        }

        public async Task<List<DovizIslemDto>> GetByHesapIdAsync(int hesapId)
        {
            return await _context.DovizIslemleri
                .Where(x => x.KaynakHesapId == hesapId || x.HedefHesapId == hesapId)
                .Select(x => new DovizIslemDto
                {
                    Id = x.Id,
                    MusteriId = x.MusteriId,
                    KaynakHesapId = x.KaynakHesapId,
                    HedefHesapId = x.HedefHesapId,
                    IslemTipi = x.IslemTipi,
                    KaynakDoviz = x.KaynakDoviz,
                    HedefDoviz = x.HedefDoviz,
                    Kur = x.Kur,
                    KaynakTutar = x.KaynakTutar,
                    HedefTutar = x.HedefTutar,
                    IslemTarihi = x.IslemTarihi
                })
                .ToListAsync();
        }

        public async Task<bool> DovizAlAsync(DovizIslemDto dto, int personelId)
        {
            dto.IslemTipi = DovizIslemTipi.Alis;
            return await DovizIslemYapAsync(dto, personelId);
        }

        public async Task<bool> DovizSatAsync(DovizIslemDto dto, int personelId)
        {
            dto.IslemTipi = DovizIslemTipi.Satis;
            return await DovizIslemYapAsync(dto, personelId);
        }

        private async Task<bool> DovizIslemYapAsync(DovizIslemDto dto, int personelId)
        {
            var recordUser = await _auditService.GetAktifPersonelKaydiAsync(personelId);

            var kaynak = await _context.Hesaplar
                .FirstOrDefaultAsync(x => x.Id == dto.KaynakHesapId);

            var hedef = await _context.Hesaplar
                .FirstOrDefaultAsync(x => x.Id == dto.HedefHesapId);

            if (kaynak == null || hedef == null)
            {
                return false;
            }

            if (kaynak.HesapDurumu != HesapDurumu.Aktif || hedef.HesapDurumu != HesapDurumu.Aktif)
                throw new InvalidOperationException("Pasif hesapla döviz işlemi yapılamaz.");

            if (kaynak.MusteriId != hedef.MusteriId || kaynak.MusteriId != dto.MusteriId)
            {
                throw new Exception("Döviz işlemi aynı müşteriye ait hesaplar arasında yapılmalıdır.");
            }

            if (dto.KaynakHesapId == dto.HedefHesapId)
            {
                throw new Exception("Kaynak ve hedef hesap aynı olamaz.");
            }

            if (dto.KaynakTutar <= 0)
            {
                throw new Exception("Kaynak tutar sıfırdan büyük olmalıdır.");
            }

            if (dto.IslemTipi == DovizIslemTipi.Alis)
            {
                if (kaynak.Doviz != DovizTipi.TRY || hedef.Doviz is not (DovizTipi.USD or DovizTipi.EUR))
                    throw new Exception("Döviz alımında kaynak hesap TL, hedef hesap USD veya EUR olmalıdır.");

                dto.KaynakDoviz = DovizTipi.TRY;
                dto.HedefDoviz = hedef.Doviz;
                dto.Kur = SatisKuruGetir(hedef.Doviz);
                dto.HedefTutar = Math.Round(dto.KaynakTutar / dto.Kur, 2);
            }
            else
            {
                if (kaynak.Doviz is not (DovizTipi.USD or DovizTipi.EUR) || hedef.Doviz != DovizTipi.TRY)
                    throw new Exception("Döviz satımında kaynak hesap USD veya EUR, hedef hesap TL olmalıdır.");

                dto.KaynakDoviz = kaynak.Doviz;
                dto.HedefDoviz = DovizTipi.TRY;
                dto.Kur = AlisKuruGetir(kaynak.Doviz);
                dto.HedefTutar = Math.Round(dto.KaynakTutar * dto.Kur, 2);
            }

            if (kaynak.Bakiye < dto.KaynakTutar)
            {
                throw new Exception("Kaynak hesap bakiyesi yetersiz.");
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                kaynak.Bakiye -= dto.KaynakTutar;
                hedef.Bakiye += dto.HedefTutar;

                var dovizIslemi = new DovizIslemi
                {
                    MusteriId = dto.MusteriId,
                    KaynakHesapId = dto.KaynakHesapId,
                    HedefHesapId = dto.HedefHesapId,
                    IslemTipi = dto.IslemTipi,
                    KaynakDoviz = dto.KaynakDoviz,
                    HedefDoviz = dto.HedefDoviz,
                    Kur = dto.Kur,
                    KaynakTutar = dto.KaynakTutar,
                    HedefTutar = dto.HedefTutar,
                    PersonelId = personelId,
                    IslemTarihi = DateTime.Now,
                    RecordDate = DateTime.Now,
                    RecordUser = recordUser
                };

                _context.DovizIslemleri.Add(dovizIslemi);

                _context.HesapHareketleri.Add(new HesapHareketi
                {
                    HesapId = kaynak.Id,
                    IslemTipi = IslemTipi.DovizSatis,
                    PersonelId = personelId,
                    Tutar = dto.KaynakTutar,
                    BakiyeSonrasi = kaynak.Bakiye,
                    Aciklama = $"Döviz işlemi - {dto.KaynakDoviz} çıkış",
                    IslemTarihi = dovizIslemi.IslemTarihi,
                    RecordDate = DateTime.Now,
                    RecordUser = recordUser
                });

                _context.HesapHareketleri.Add(new HesapHareketi
                {
                    HesapId = hedef.Id,
                    IslemTipi = IslemTipi.DovizAlis,
                    PersonelId = personelId,
                    Tutar = dto.HedefTutar,
                    BakiyeSonrasi = hedef.Bakiye,
                    Aciklama = $"Döviz işlemi - {dto.HedefDoviz} giriş",
                    IslemTarihi = dovizIslemi.IslemTarihi,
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

        private decimal AlisKuruGetir(DovizTipi doviz) => doviz switch
        {
            DovizTipi.USD => _kurlar.UsdAlis,
            DovizTipi.EUR => _kurlar.EurAlis,
            _ => throw new Exception("Bu döviz türü için tanımlı kur bulunmuyor.")
        };

        private decimal SatisKuruGetir(DovizTipi doviz) => doviz switch
        {
            DovizTipi.USD => _kurlar.UsdSatis,
            DovizTipi.EUR => _kurlar.EurSatis,
            _ => throw new Exception("Bu döviz türü için tanımlı kur bulunmuyor.")
        };
    }
}
