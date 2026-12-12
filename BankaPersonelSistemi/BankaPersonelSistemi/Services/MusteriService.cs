using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Data;
using BankaPersonelSistemi.Dtos;
using BankaPersonelSistemi.Entities;
using BankaPersonelSistemi.Enums;
using BankaPersonelSistemi.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace BankaPersonelSistemi.Services
{
    public class MusteriService : IMusteriService
    {
        private readonly BankaDbContext _context;

        public MusteriService(BankaDbContext context)
        {
            _context = context;
        }


        // Tüm müşterileri getir
        public async Task<List<MusteriDto>> GetAllAsync()
        {
            return await _context.Musteriler
                .Select(m => new MusteriDto
                {
                    Id = m.Id,
                    MusteriNo = m.MusteriNo,
                    MusteriTipi = m.MusteriTipi,
                    TCKN = m.TCKN,
                    VKN = m.VKN,
                    Ad = m.Ad,
                    Soyad = m.Soyad,
                    Cinsiyet = m.Cinsiyet,
                    FirmaUnvani = m.FirmaUnvani,
                    DogumTarihi = m.DogumTarihi,
                    Eposta = m.Eposta,
                    SubeId = m.SubeId,
                    AktifMi = m.AktifMi
                })
                .ToListAsync();
        }


        // ID ile müşteri getir
        public async Task<MusteriDto?> GetByIdAsync(int id)
        {
            return await _context.Musteriler
                .Where(m => m.Id == id)
                .Select(m => new MusteriDto
                {
                    Id = m.Id,
                    MusteriNo = m.MusteriNo,
                    MusteriTipi = m.MusteriTipi,
                    TCKN = m.TCKN,
                    VKN = m.VKN,
                    Ad = m.Ad,
                    Soyad = m.Soyad,
                    Cinsiyet = m.Cinsiyet,
                    FirmaUnvani = m.FirmaUnvani,
                    DogumTarihi = m.DogumTarihi,
                    Eposta = m.Eposta,
                    SubeId = m.SubeId,
                    AktifMi = m.AktifMi
                })
                .FirstOrDefaultAsync();
        }

        public async Task<MusteriDetayDto?> GetDetayAsync(int id)
        {
            var detay = await _context.Musteriler
                .Where(m => m.Id == id)
                .Select(m => new MusteriDetayDto
                {
                    Id = m.Id, MusteriNo = m.MusteriNo, MusteriTipi = m.MusteriTipi,
                    TCKN = m.TCKN, VKN = m.VKN, Ad = m.Ad, Soyad = m.Soyad,
                    Cinsiyet = m.Cinsiyet, FirmaUnvani = m.FirmaUnvani,
                    DogumTarihi = m.DogumTarihi, Eposta = m.Eposta, SubeId = m.SubeId,
                    AktifMi = m.AktifMi,
                    SubeAdi = _context.Subeler.Where(s => s.Id == m.SubeId).Select(s => s.SubeAdi).FirstOrDefault(),
                    TelefonNo = _context.MusteriTelefonlari.Where(t => t.MusteriId == m.Id).OrderByDescending(t => t.BirincilMi).Select(t => t.TelefonNo).FirstOrDefault(),
                    Il = _context.MusteriAdresleri.Where(a => a.MusteriId == m.Id).OrderByDescending(a => a.RecordDate).Select(a => a.Il).FirstOrDefault(),
                    Ilce = _context.MusteriAdresleri.Where(a => a.MusteriId == m.Id).OrderByDescending(a => a.RecordDate).Select(a => a.Ilce).FirstOrDefault(),
                    Mahalle = _context.MusteriAdresleri.Where(a => a.MusteriId == m.Id).OrderByDescending(a => a.RecordDate).Select(a => a.Mahalle).FirstOrDefault()
                })
                .FirstOrDefaultAsync();

            if (detay == null)
                return null;

            detay.Telefonlar = await _context.MusteriTelefonlari
                .Where(t => t.MusteriId == id)
                .OrderByDescending(t => t.BirincilMi)
                .ThenBy(t => t.Id)
                .Select(t => new MusteriTelefonDetayDto
                {
                    TelefonNo = t.TelefonNo,
                    BirincilMi = t.BirincilMi
                })
                .ToListAsync();

            return detay;
        }


        // TCKN ile müşteri ara
        public async Task<MusteriDto?> GetByTcknAsync(string tckn)
        {
            return await _context.Musteriler
                .Where(m => m.TCKN == tckn)
                .Select(m => new MusteriDto
                {
                    Id = m.Id,
                    MusteriNo = m.MusteriNo,
                    MusteriTipi = m.MusteriTipi,
                    TCKN = m.TCKN,
                    VKN = m.VKN,
                    Ad = m.Ad,
                    Soyad = m.Soyad,
                    Cinsiyet = m.Cinsiyet,
                    FirmaUnvani = m.FirmaUnvani,
                    DogumTarihi = m.DogumTarihi,
                    Eposta = m.Eposta,
                    SubeId = m.SubeId,
                    AktifMi = m.AktifMi
                })
                .FirstOrDefaultAsync();
        }


        // VKN ile müşteri ara
        public async Task<MusteriDto?> GetByVknAsync(string vkn)
        {
            return await _context.Musteriler
                .Where(m => m.VKN == vkn)
                .Select(m => new MusteriDto
                {
                    Id = m.Id,
                    MusteriNo = m.MusteriNo,
                    MusteriTipi = m.MusteriTipi,
                    TCKN = m.TCKN,
                    VKN = m.VKN,
                    Ad = m.Ad,
                    Soyad = m.Soyad,
                    Cinsiyet = m.Cinsiyet,
                    FirmaUnvani = m.FirmaUnvani,
                    DogumTarihi = m.DogumTarihi,
                    Eposta = m.Eposta,
                    SubeId = m.SubeId,
                    AktifMi = m.AktifMi
                })
                .FirstOrDefaultAsync();
        }


        // Müşteri numarası ile ara
        public async Task<MusteriDto?> GetByMusteriNoAsync(string musteriNo)
        {
            return await _context.Musteriler
                .Where(m => m.MusteriNo == musteriNo)
                .Select(m => new MusteriDto
                {
                    Id = m.Id,
                    MusteriNo = m.MusteriNo,
                    MusteriTipi = m.MusteriTipi,
                    TCKN = m.TCKN,
                    VKN = m.VKN,
                    Ad = m.Ad,
                    Soyad = m.Soyad,
                    Cinsiyet = m.Cinsiyet,
                    FirmaUnvani = m.FirmaUnvani,
                    DogumTarihi = m.DogumTarihi,
                    Eposta = m.Eposta,
                    SubeId = m.SubeId,
                    AktifMi = m.AktifMi
                })
                .FirstOrDefaultAsync();
        }


        public async Task<MusteriDto> MusteriOlusturAsync(MusteriOlusturDto dto, int personelId)
        {
            var personel = await _context.Personel.FirstOrDefaultAsync(p => p.Id == personelId && p.AktifMi);
            if (personel == null)
                throw new ApiException("İşlemi yapan aktif personel bulunamadı.", StatusCodes.Status400BadRequest);

            var recordUser = $"{personel.SicilNo} - {personel.Ad} {personel.Soyad}";
            if (!string.IsNullOrWhiteSpace(dto.TCKN))
            {
                bool tcknVarMi = await _context.Musteriler
                    .AnyAsync(m => m.TCKN == dto.TCKN);

                if (tcknVarMi)
                    throw new ApiException("Bu T.C. kimlik numarası ile kayıtlı bir müşteri zaten var.", StatusCodes.Status409Conflict);
            }

            if (!string.IsNullOrWhiteSpace(dto.VKN))
            {
                bool vknVarMi = await _context.Musteriler
                    .AnyAsync(m => m.VKN == dto.VKN);

                if (vknVarMi)
                    throw new ApiException("Bu VKN ile kayıtlı bir müşteri zaten var.", StatusCodes.Status409Conflict);
            }

            var subeVarMi = await _context.Subeler
                .AnyAsync(s => s.Id == dto.SubeId);

            if (!subeVarMi)
                throw new ApiException("Şube bulunamadı.", StatusCodes.Status400BadRequest);

            var musteri = new Musteri
            {
                MusteriNo = await MusteriNoOlusturAsync(),
                MusteriTipi = dto.MusteriTipi,
                TCKN = dto.TCKN,
                VKN = dto.VKN,
                Ad = dto.Ad,
                Soyad = dto.Soyad,
                Cinsiyet = dto.Cinsiyet ?? Cinsiyet.Belirtilmedi,
                FirmaUnvani = dto.FirmaUnvani,
                DogumTarihi = dto.DogumTarihi,
                Eposta = dto.Eposta ?? string.Empty,
                SubeId = dto.SubeId,
                AktifMi = true,
                RecordDate = DateTime.Now,
                RecordUser = recordUser
            };

            _context.Musteriler.Add(musteri);

            await _context.SaveChangesAsync();

            var telefonlar = dto.Telefonlar
                .Where(t => !string.IsNullOrWhiteSpace(t.TelefonNo))
                .Select(t => new MusteriTelefonOlusturDto { TelefonNo = t.TelefonNo.Trim(), BirincilMi = t.BirincilMi })
                .ToList();

            if (telefonlar.Count == 0 && !string.IsNullOrWhiteSpace(dto.TelefonNo))
                telefonlar.Add(new MusteriTelefonOlusturDto { TelefonNo = dto.TelefonNo.Trim(), BirincilMi = true });

            var birincilTelefonIndex = telefonlar.FindIndex(t => t.BirincilMi);
            if (telefonlar.Count > 0 && birincilTelefonIndex < 0)
                birincilTelefonIndex = 0;

            for (var i = 0; i < telefonlar.Count; i++)
            {
                _context.MusteriTelefonlari.Add(new MusteriTelefon
                {
                    MusteriId = musteri.Id,
                    TelefonNo = telefonlar[i].TelefonNo,
                    BirincilMi = i == birincilTelefonIndex,
                    RecordDate = DateTime.Now,
                    RecordUser = recordUser
                });
            }

            if (!string.IsNullOrWhiteSpace(dto.Il)
                && !string.IsNullOrWhiteSpace(dto.Ilce)
                && !string.IsNullOrWhiteSpace(dto.Mahalle))
            {
                var adres = new MusteriAdres
                {
                    MusteriId = musteri.Id,
                    Il = dto.Il,
                    Ilce = dto.Ilce,
                    Mahalle = dto.Mahalle,
                    RecordDate = DateTime.Now,
                    RecordUser = recordUser
                };

                _context.MusteriAdresleri.Add(adres);
            }

            await _context.SaveChangesAsync();

            return new MusteriDto
            {
                Id = musteri.Id,
                MusteriNo = musteri.MusteriNo,
                MusteriTipi = musteri.MusteriTipi,
                TCKN = musteri.TCKN,
                VKN = musteri.VKN,
                Ad = musteri.Ad,
                Soyad = musteri.Soyad,
                Cinsiyet = musteri.Cinsiyet,
                FirmaUnvani = musteri.FirmaUnvani,
                DogumTarihi = musteri.DogumTarihi,
                Eposta = musteri.Eposta,
                SubeId = musteri.SubeId,
                AktifMi = musteri.AktifMi
            };
        }


        public async Task<bool> MusteriGuncelleAsync(
         int id,
         MusteriGuncelleDto dto,
         int personelId)
        {
            var musteri = await _context.Musteriler
                .FirstOrDefaultAsync(m => m.Id == id);

            if (musteri == null)
            {
                return false;
            }

            var personel = await _context.Personel
                .FirstOrDefaultAsync(p => p.Id == personelId && p.AktifMi);

            if (personel == null)
                throw new Exception("İşlemi yapan aktif personel bulunamadı.");

            var recordUser = $"{personel.SicilNo} - {personel.Ad} {personel.Soyad}";

            if (dto.Ad != null)
                musteri.Ad = dto.Ad;

            if (dto.Soyad != null)
                musteri.Soyad = dto.Soyad;

            if (dto.Cinsiyet != null)
                musteri.Cinsiyet = dto.Cinsiyet.Value;

            if (dto.FirmaUnvani != null)
                musteri.FirmaUnvani = dto.FirmaUnvani;

            if (dto.DogumTarihi.HasValue)
                musteri.DogumTarihi = dto.DogumTarihi.Value;

            if (dto.Eposta != null)
                musteri.Eposta = dto.Eposta;

            musteri.RecordDate = DateTime.Now;
            musteri.RecordUser = recordUser;

            var telefonlar = dto.Telefonlar
                .Where(t => !string.IsNullOrWhiteSpace(t.TelefonNo))
                .Select(t => new MusteriTelefonOlusturDto
                {
                    TelefonNo = t.TelefonNo.Trim(),
                    BirincilMi = t.BirincilMi
                })
                .ToList();

            if (telefonlar.Count == 0 && !string.IsNullOrWhiteSpace(dto.TelefonNo))
            {
                telefonlar.Add(new MusteriTelefonOlusturDto
                {
                    TelefonNo = dto.TelefonNo.Trim(),
                    BirincilMi = true
                });
            }

            if (telefonlar.Count > 0)
            {
                var birincilTelefonIndex = telefonlar.FindIndex(t => t.BirincilMi);
                if (birincilTelefonIndex < 0)
                    birincilTelefonIndex = 0;

                var mevcutTelefonlar = await _context.MusteriTelefonlari
                    .Where(t => t.MusteriId == id)
                    .ToListAsync();

                if (mevcutTelefonlar.Count > 0)
                    _context.MusteriTelefonlari.RemoveRange(mevcutTelefonlar);

                for (var i = 0; i < telefonlar.Count; i++)
                {
                    _context.MusteriTelefonlari.Add(new MusteriTelefon
                    {
                        MusteriId = id,
                        TelefonNo = telefonlar[i].TelefonNo,
                        BirincilMi = i == birincilTelefonIndex,
                        RecordDate = DateTime.Now,
                        RecordUser = recordUser
                    });
                }
            }

            if (dto.Il != null || dto.Ilce != null || dto.Mahalle != null)
            {
                var mevcutAdres = await _context.MusteriAdresleri
                    .Where(a => a.MusteriId == id)
                    .OrderByDescending(a => a.RecordDate)
                    .FirstOrDefaultAsync();

                var il = dto.Il?.Trim() ?? string.Empty;
                var ilce = dto.Ilce?.Trim() ?? string.Empty;
                var mahalle = dto.Mahalle?.Trim() ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(il)
                    && !string.IsNullOrWhiteSpace(ilce)
                    && !string.IsNullOrWhiteSpace(mahalle))
                {
                    if (mevcutAdres == null)
                    {
                        _context.MusteriAdresleri.Add(new MusteriAdres
                        {
                            MusteriId = id,
                            Il = il,
                            Ilce = ilce,
                            Mahalle = mahalle,
                            RecordDate = DateTime.Now,
                            RecordUser = recordUser
                        });
                    }
                    else
                    {
                        mevcutAdres.Il = il;
                        mevcutAdres.Ilce = ilce;
                        mevcutAdres.Mahalle = mahalle;
                        mevcutAdres.RecordDate = DateTime.Now;
                        mevcutAdres.RecordUser = recordUser;
                    }
                }
            }

            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<bool> MusteriDurumDegistirAsync(
            int id,
            MusteriDurumDto dto)
        {
            var musteri = await _context.Musteriler
                .FirstOrDefaultAsync(m => m.Id == id);

            if (musteri == null)
                return false;

            musteri.AktifMi = dto.AktifMi;

            await _context.SaveChangesAsync();

            return true;
        }

        private async Task<string> MusteriNoOlusturAsync()
        {
            string musteriNo;

            do
            {
                musteriNo = Random.Shared.Next(10000000, 100000000).ToString();
            }
            while (await _context.Musteriler.AnyAsync(m => m.MusteriNo == musteriNo));

            return musteriNo;
        }
    }
}
