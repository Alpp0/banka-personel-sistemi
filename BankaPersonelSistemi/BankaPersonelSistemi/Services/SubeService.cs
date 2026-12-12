using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Data;
using BankaPersonelSistemi.Dtos;
using BankaPersonelSistemi.Entities;
using BankaPersonelSistemi.Security;
using Microsoft.EntityFrameworkCore;

namespace BankaPersonelSistemi.Services
{
    public class SubeService : ISubeService
    {
        private readonly BankaDbContext _context;

        public SubeService(BankaDbContext context)
        {
            _context = context;
        }

        public async Task<List<SubeDto>> GetAllAsync()
        {
            return await _context.Subeler
                .Select(x => new SubeDto
                {
                    Id = x.Id,
                    SubeKodu = x.SubeKodu,
                    SubeAdi = x.SubeAdi,
                    Sehir = x.Sehir,
                    Ilce = x.Ilce,
                    AktifMi = x.AktifMi
                })
                .ToListAsync();
        }

        public async Task<SubeDto?> GetByIdAsync(int id)
        {
            return await _context.Subeler
                .Where(x => x.Id == id)
                .Select(x => new SubeDto
                {
                    Id = x.Id,
                    SubeKodu = x.SubeKodu,
                    SubeAdi = x.SubeAdi,
                    Sehir = x.Sehir,
                    Ilce = x.Ilce,
                    AktifMi = x.AktifMi
                })
                .FirstOrDefaultAsync();
        }

        public async Task<SubeDto> SubeOlusturAsync(SubeOlusturDto dto, int? islemYapanPersonelId = null)
        {
            if (await _context.Personel.AnyAsync())
            {
                if (!islemYapanPersonelId.HasValue)
                {
                    throw new Exception("Bu işlem yetkili personel üzerinden yapılmalıdır.");
                }

                await ValidateManagerAsync(islemYapanPersonelId.Value);
            }

            var yeniNumara = await GenerateNextSubeNoAsync();
            var yeniSubeKodu = $"S{yeniNumara:D4}";

            var sube = new Sube
            {
                SubeKodu = yeniSubeKodu,
                SubeAdi = dto.SubeAdi,
                Sehir = dto.Sehir,
                Ilce = dto.Ilce,
                AktifMi = true,
                RecordDate = DateTime.Now,
                RecordUser = islemYapanPersonelId.HasValue
                    ? $"PERSONEL:{islemYapanPersonelId.Value}"
                    : "SYSTEM"
            };

            _context.Subeler.Add(sube);
            await _context.SaveChangesAsync();

            return new SubeDto
            {
                Id = sube.Id,
                SubeKodu = sube.SubeKodu,
                SubeAdi = sube.SubeAdi,
                Sehir = sube.Sehir,
                Ilce = sube.Ilce,
                AktifMi = sube.AktifMi
            };
        }

        public async Task SubePasifEtAsync(int id, int islemYapanPersonelId)
        {
            await ValidateManagerAsync(islemYapanPersonelId);

            var sube = await _context.Subeler.FirstOrDefaultAsync(x => x.Id == id);
            if (sube == null)
            {
                throw new Exception("Şube bulunamadı.");
            }

            var aktifMusteriVarMi = await _context.Musteriler.AnyAsync(x => x.SubeId == id && x.AktifMi);
            if (aktifMusteriVarMi)
            {
                throw new Exception("Bu şubede aktif müşteri bulunduğu için şube pasife alınamaz.");
            }

            var aktifPersonelVarMi = await _context.Personel.AnyAsync(x => x.SubeId == id && x.AktifMi);
            if (aktifPersonelVarMi)
            {
                throw new Exception("Bu şubede aktif personel bulunduğu için şube pasife alınamaz.");
            }

            sube.AktifMi = false;
            sube.RecordDate = DateTime.Now;
            sube.RecordUser = $"PERSONEL:{islemYapanPersonelId}";

            await _context.SaveChangesAsync();
        }

        public async Task SubeAktifEtAsync(int id, int islemYapanPersonelId)
        {
            await ValidateManagerAsync(islemYapanPersonelId);

            var sube = await _context.Subeler.FirstOrDefaultAsync(x => x.Id == id);
            if (sube == null)
            {
                throw new Exception("Şube bulunamadı.");
            }

            sube.AktifMi = true;
            sube.RecordDate = DateTime.Now;
            sube.RecordUser = $"PERSONEL:{islemYapanPersonelId}";

            await _context.SaveChangesAsync();
        }

        public async Task SubeKaliciSilAsync(int id, int islemYapanPersonelId)
        {
            await ValidateManagerAsync(islemYapanPersonelId);

            var sube = await _context.Subeler.FirstOrDefaultAsync(x => x.Id == id);
            if (sube == null)
            {
                throw new Exception("Şube bulunamadı.");
            }

            if (sube.AktifMi)
            {
                throw new Exception("Kalıcı silme için şube önce pasif duruma alınmalıdır.");
            }

            var bagliMusteriVarMi = await _context.Musteriler.AnyAsync(x => x.SubeId == id);
            if (bagliMusteriVarMi)
            {
                throw new Exception("Bu şubeye bağlı müşteri kayıtları bulunduğu için kalıcı silme yapılamaz.");
            }

            var bagliPersonelVarMi = await _context.Personel.AnyAsync(x => x.SubeId == id);
            if (bagliPersonelVarMi)
            {
                throw new Exception("Bu şubeye bağlı personel kayıtları bulunduğu için kalıcı silme yapılamaz.");
            }

            _context.Subeler.Remove(sube);
            await _context.SaveChangesAsync();
        }

        private async Task ValidateManagerAsync(int personelId)
        {
            var personel = await _context.Personel
                .Include(x => x.Unvan)
                .FirstOrDefaultAsync(x => x.Id == personelId && x.AktifMi);

            if (personel == null)
            {
                throw new Exception("İşlemi yapan personel bulunamadı.");
            }

            if (!PersonelYetkiHelper.YonetimYetkisiVarMi(personel.Unvan.UnvanAdi))
            {
                throw new Exception("Bu işlem için yönetim yetkiniz bulunmuyor.");
            }
        }

        private async Task<int> GenerateNextSubeNoAsync()
        {
            var subeKodlari = await _context.Subeler
                .Select(x => x.SubeKodu)
                .ToListAsync();

            var maxNo = 0;

            foreach (var existing in subeKodlari)
            {
                if (string.IsNullOrWhiteSpace(existing))
                {
                    continue;
                }

                var normalized = existing.Trim().ToUpperInvariant();
                if (!normalized.StartsWith('S'))
                {
                    continue;
                }

                var numericPart = normalized[1..];
                if (int.TryParse(numericPart, out var number) && number > maxNo)
                {
                    maxNo = number;
                }
            }

            return maxNo + 1;
        }
    }
}
