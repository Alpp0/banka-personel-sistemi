using System.Security.Cryptography;
using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Data;
using BankaPersonelSistemi.Dtos;
using BankaPersonelSistemi.Entities;
using BankaPersonelSistemi.Security;
using Microsoft.EntityFrameworkCore;

namespace BankaPersonelSistemi.Services
{
    public class PersonelService : IPersonelService
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int IterationCount = 100000;

        private readonly BankaDbContext _context;

        public PersonelService(BankaDbContext context)
        {
            _context = context;
        }

        public async Task<List<PersonelDto>> GetAllAsync()
        {
            return await _context.Personel
                .Include(x => x.Unvan)
                .Include(x => x.Sube)
                .Select(x => new PersonelDto
                {
                    Id = x.Id,
                    TCKN = x.TCKN,
                    SicilNo = x.SicilNo,
                    Ad = x.Ad,
                    Soyad = x.Soyad,
                    Telefon = x.Telefon,
                    Eposta = x.Eposta,
                    UnvanId = x.UnvanId,
                    UnvanAdi = x.Unvan.UnvanAdi,
                    Cinsiyet = x.Cinsiyet,
                    SubeId = x.SubeId,
                    SubeAdi = x.Sube.SubeAdi,
                    AktifMi = x.AktifMi,
                    YonetimYetkisiVarMi = PersonelYetkiHelper.YonetimYetkisiVarMi(x.Unvan.UnvanAdi)
                })
                .ToListAsync();
        }

        public async Task<PersonelDto?> GetByIdAsync(int id)
        {
            return await _context.Personel
                .Include(x => x.Unvan)
                .Include(x => x.Sube)
                .Where(x => x.Id == id)
                .Select(x => new PersonelDto
                {
                    Id = x.Id,
                    TCKN = x.TCKN,
                    SicilNo = x.SicilNo,
                    Ad = x.Ad,
                    Soyad = x.Soyad,
                    Telefon = x.Telefon,
                    Eposta = x.Eposta,
                    UnvanId = x.UnvanId,
                    UnvanAdi = x.Unvan.UnvanAdi,
                    Cinsiyet = x.Cinsiyet,
                    SubeId = x.SubeId,
                    SubeAdi = x.Sube.SubeAdi,
                    AktifMi = x.AktifMi,
                    YonetimYetkisiVarMi = PersonelYetkiHelper.YonetimYetkisiVarMi(x.Unvan.UnvanAdi)
                })
                .FirstOrDefaultAsync();
        }

        public async Task<PersonelDto?> GetBySicilNoAsync(string sicilNo)
        {
            return await _context.Personel
                .Include(x => x.Unvan)
                .Include(x => x.Sube)
                .Where(x => x.SicilNo == sicilNo)
                .Select(x => new PersonelDto
                {
                    Id = x.Id,
                    TCKN = x.TCKN,
                    SicilNo = x.SicilNo,
                    Ad = x.Ad,
                    Soyad = x.Soyad,
                    Telefon = x.Telefon,
                    Eposta = x.Eposta,
                    UnvanId = x.UnvanId,
                    UnvanAdi = x.Unvan.UnvanAdi,
                    Cinsiyet = x.Cinsiyet,
                    SubeId = x.SubeId,
                    SubeAdi = x.Sube.SubeAdi,
                    AktifMi = x.AktifMi,
                    YonetimYetkisiVarMi = PersonelYetkiHelper.YonetimYetkisiVarMi(x.Unvan.UnvanAdi)
                })
                .FirstOrDefaultAsync();
        }

        public async Task<PersonelDto> PersonelOlusturAsync(PersonelOlusturDto dto, int? islemYapanPersonelId = null)
        {
            if (await _context.Personel.AnyAsync())
            {
                var unvanAdlari = await _context.Unvanlar
                    .Select(x => x.UnvanAdi)
                    .ToListAsync();

                var yonetimUnvaniVarMi = unvanAdlari.Any(PersonelYetkiHelper.YonetimYetkisiVarMi);

                var aktifPersoneller = yonetimUnvaniVarMi
                    ? await _context.Personel
                        .Include(x => x.Unvan)
                        .Where(x => x.AktifMi)
                        .ToListAsync()
                    : [];

                var aktifYoneticiVarMi = aktifPersoneller.Any(x =>
                    PersonelYetkiHelper.YonetimYetkisiVarMi(x.Unvan.UnvanAdi));

                if (!aktifYoneticiVarMi && !islemYapanPersonelId.HasValue)
                {
                    var talepEdilenUnvan = await _context.Unvanlar.FirstOrDefaultAsync(x => x.Id == dto.UnvanId);
                    if (talepEdilenUnvan == null)
                    {
                        throw new Exception("Ünvan bulunamadı.");
                    }

                    if (!PersonelYetkiHelper.YonetimYetkisiVarMi(talepEdilenUnvan.UnvanAdi))
                    {
                        throw new Exception("Sistemde henüz yönetici yok. İlk eklenen personel yönetim yetkili bir ünvana sahip olmalıdır.");
                    }
                }
                else if (!islemYapanPersonelId.HasValue)
                {
                    throw new Exception("Bu işlem yetkili personel üzerinden yapılmalıdır.");
                }
                else
                {
                    await ValidateManagerAsync(islemYapanPersonelId.Value);
                }
            }

            var recordUser = islemYapanPersonelId.HasValue
                ? $"PERSONEL:{islemYapanPersonelId.Value}"
                : "SYSTEM";

            return await PersonelOlusturCoreAsync(dto, recordUser);
        }

        public async Task<PersonelDto?> LoginAsync(PersonelGirisDto dto)
        {
            var personel = await _context.Personel
                .Include(x => x.PersonelGirisleri)
                .Include(x => x.Unvan)
                .Include(x => x.Sube)
                .FirstOrDefaultAsync(x => x.SicilNo == dto.SicilNo && x.AktifMi);

            if (personel == null)
            {
                return null;
            }

            var girisBilgisi = personel.PersonelGirisleri
                .OrderByDescending(x => x.RecordDate)
                .FirstOrDefault();

            if (girisBilgisi == null)
            {
                return null;
            }

            var sifreDogruMu = VerifyPassword(dto.Sifre, girisBilgisi.SifreHash);

            if (!sifreDogruMu)
            {
                return null;
            }

            if (IsLegacyPlainTextPassword(girisBilgisi.SifreHash))
            {
                girisBilgisi.SifreHash = HashPassword(dto.Sifre);
            }

            girisBilgisi.SonGirisTarihi = DateTime.Now;
            await _context.SaveChangesAsync();

            return new PersonelDto
            {
                Id = personel.Id,
                TCKN = personel.TCKN,
                SicilNo = personel.SicilNo,
                Ad = personel.Ad,
                Soyad = personel.Soyad,
                Telefon = personel.Telefon,
                Eposta = personel.Eposta,
                UnvanId = personel.UnvanId,
                UnvanAdi = personel.Unvan.UnvanAdi,
                Cinsiyet = personel.Cinsiyet,
                SubeId = personel.SubeId,
                SubeAdi = personel.Sube.SubeAdi,
                AktifMi = personel.AktifMi,
                YonetimYetkisiVarMi = PersonelYetkiHelper.YonetimYetkisiVarMi(personel.Unvan.UnvanAdi)
            };
        }

        public async Task PersonelSilAsync(int id, int islemYapanPersonelId)
        {
            await ValidateManagerAsync(islemYapanPersonelId);

            if (id == islemYapanPersonelId)
            {
                throw new Exception("Giriş yapan personel kendi kaydını silemez.");
            }

            var personel = await _context.Personel.FirstOrDefaultAsync(x => x.Id == id);
            if (personel == null)
            {
                throw new Exception("Personel bulunamadı.");
            }

            personel.AktifMi = false;
            personel.RecordDate = DateTime.Now;
            personel.RecordUser = $"PERSONEL:{islemYapanPersonelId}";

            await _context.SaveChangesAsync();
        }

        public async Task PersonelAktifEtAsync(int id, int islemYapanPersonelId)
        {
            await ValidateManagerAsync(islemYapanPersonelId);

            var personel = await _context.Personel.FirstOrDefaultAsync(x => x.Id == id);
            if (personel == null)
            {
                throw new Exception("Personel bulunamadı.");
            }

            personel.AktifMi = true;
            personel.RecordDate = DateTime.Now;
            personel.RecordUser = $"PERSONEL:{islemYapanPersonelId}";

            await _context.SaveChangesAsync();
        }

        public async Task PersonelKaliciSilAsync(int id, int islemYapanPersonelId)
        {
            await ValidateManagerAsync(islemYapanPersonelId);

            if (id == islemYapanPersonelId)
            {
                throw new Exception("Giriş yapan personel kendi kaydını silemez.");
            }

            var personel = await _context.Personel
                .Include(x => x.PersonelGirisleri)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (personel == null)
            {
                throw new Exception("Personel bulunamadı.");
            }

            if (personel.AktifMi)
            {
                throw new Exception("Kalıcı silme için personel önce pasif duruma alınmalıdır.");
            }

            var bakiyeliHesapVarMi = await _context.Hesaplar
                .AnyAsync(x => x.AcanPersonelId == id && x.Bakiye != 0);
            if (bakiyeliHesapVarMi)
            {
                throw new Exception("Bu personelin açtığı ve bakiyesi sıfır olmayan hesaplar bulunduğu için kalıcı silme yapılamaz.");
            }

            var actigiHesapVarMi = await _context.Hesaplar.AnyAsync(x => x.AcanPersonelId == id);
            if (actigiHesapVarMi)
            {
                throw new Exception("Bu personelin açtığı hesap kayıtları bulunduğu için kalıcı silme yapılamaz.");
            }

            var transferVarMi = await _context.Transferler.AnyAsync(x => x.PersonelId == id);
            if (transferVarMi)
            {
                throw new Exception("Bu personele bağlı transfer kayıtları bulunduğu için kalıcı silme yapılamaz.");
            }

            var hesapHareketiVarMi = await _context.HesapHareketleri.AnyAsync(x => x.PersonelId == id);
            if (hesapHareketiVarMi)
            {
                throw new Exception("Bu personele bağlı hesap hareketleri bulunduğu için kalıcı silme yapılamaz.");
            }

            var dovizIslemiVarMi = await _context.DovizIslemleri.AnyAsync(x => x.PersonelId == id);
            if (dovizIslemiVarMi)
            {
                throw new Exception("Bu personele bağlı döviz işlemleri bulunduğu için kalıcı silme yapılamaz.");
            }

            if (personel.PersonelGirisleri.Count > 0)
            {
                _context.PersonelGirisleri.RemoveRange(personel.PersonelGirisleri);
            }

            _context.Personel.Remove(personel);
            await _context.SaveChangesAsync();
        }

        private async Task<PersonelDto> PersonelOlusturCoreAsync(PersonelOlusturDto dto, string recordUser)
        {
            var sicilNo = string.IsNullOrWhiteSpace(dto.SicilNo)
                ? await GenerateNextSicilNoAsync()
                : dto.SicilNo.Trim().ToUpperInvariant();

            var tcknVarMi = await _context.Personel.AnyAsync(x => x.TCKN == dto.TCKN);
            if (tcknVarMi)
                throw new Exception("Bu TCKN ile kayıtlı bir personel zaten var.");

            var sicilNoVarMi = await _context.Personel.AnyAsync(x => x.SicilNo == sicilNo);
            if (sicilNoVarMi)
                throw new Exception("Bu sicil numarası ile kayıtlı bir personel zaten var.");

            var epostaVarMi = await _context.Personel.AnyAsync(x => x.Eposta == dto.Eposta);
            if (epostaVarMi)
                throw new Exception("Bu e-posta ile kayıtlı bir personel zaten var.");

            var sube = await _context.Subeler.FirstOrDefaultAsync(x => x.Id == dto.SubeId);
            if (sube == null)
                throw new Exception("Şube bulunamadı.");

            var unvan = await _context.Unvanlar.FirstOrDefaultAsync(x => x.Id == dto.UnvanId);
            if (unvan == null)
                throw new Exception("Ünvan bulunamadı.");

            var personel = new Personel
            {
                TCKN = dto.TCKN,
                SicilNo = sicilNo,
                Ad = dto.Ad,
                Soyad = dto.Soyad,
                Telefon = dto.Telefon,
                Eposta = dto.Eposta,
                UnvanId = dto.UnvanId,
                Cinsiyet = dto.Cinsiyet,
                SubeId = dto.SubeId,
                AktifMi = true,
                RecordDate = DateTime.Now,
                RecordUser = recordUser
            };

            _context.Personel.Add(personel);
            await _context.SaveChangesAsync();

            var giris = new PersonelGiris
            {
                PersonelId = personel.Id,
                SifreHash = HashPassword(dto.Sifre),
                SonGirisTarihi = null,
                RecordDate = DateTime.Now,
                RecordUser = recordUser
            };

            _context.PersonelGirisleri.Add(giris);
            await _context.SaveChangesAsync();

            return new PersonelDto
            {
                Id = personel.Id,
                TCKN = personel.TCKN,
                SicilNo = personel.SicilNo,
                Ad = personel.Ad,
                Soyad = personel.Soyad,
                Telefon = personel.Telefon,
                Eposta = personel.Eposta,
                UnvanId = personel.UnvanId,
                UnvanAdi = unvan.UnvanAdi,
                Cinsiyet = personel.Cinsiyet,
                SubeId = personel.SubeId,
                SubeAdi = sube.SubeAdi,
                AktifMi = personel.AktifMi,
                YonetimYetkisiVarMi = PersonelYetkiHelper.YonetimYetkisiVarMi(unvan.UnvanAdi)
            };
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

        private async Task<string> GenerateNextSicilNoAsync()
        {
            var sicilNolari = await _context.Personel
                .Select(x => x.SicilNo)
                .ToListAsync();

            var maxNo = 0;

            foreach (var existing in sicilNolari)
            {
                if (string.IsNullOrWhiteSpace(existing))
                {
                    continue;
                }

                var normalized = existing.Trim().ToUpperInvariant();
                if (!normalized.StartsWith('P'))
                {
                    continue;
                }

                var numericPart = normalized[1..];
                if (int.TryParse(numericPart, out var number) && number > maxNo)
                {
                    maxNo = number;
                }
            }

            return $"P{maxNo + 1:D3}";
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedHash))
            {
                return false;
            }

            if (IsLegacyPlainTextPassword(storedHash))
            {
                return password == storedHash;
            }

            var parts = storedHash.Split('$', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 4)
            {
                return false;
            }

            if (!int.TryParse(parts[1], out var iterations))
            {
                return false;
            }

            byte[] salt;
            byte[] expectedHash;

            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expectedHash = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            var actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                expectedHash.Length);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }

        private static bool IsLegacyPlainTextPassword(string storedHash)
        {
            return !storedHash.StartsWith("PBKDF2$", StringComparison.Ordinal);
        }

        public static string HashPassword(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                IterationCount,
                HashAlgorithmName.SHA256,
                HashSize);

            return $"PBKDF2${IterationCount}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }
    }
}
