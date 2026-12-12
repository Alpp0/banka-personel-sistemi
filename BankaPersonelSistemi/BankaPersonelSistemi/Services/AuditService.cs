using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Data;
using Microsoft.EntityFrameworkCore;

namespace BankaPersonelSistemi.Services;

public class AuditService : IAuditService
{
    private readonly BankaDbContext _context;

    public AuditService(BankaDbContext context)
    {
        _context = context;
    }

    public async Task<string> GetAktifPersonelKaydiAsync(int personelId)
    {
        var personel = await _context.Personel
            .AsNoTracking()
            .Where(x => x.Id == personelId && x.AktifMi)
            .Select(x => new { x.SicilNo, x.Ad, x.Soyad })
            .FirstOrDefaultAsync();

        if (personel == null)
            throw new InvalidOperationException("İşlemi yapan aktif personel bulunamadı.");

        return $"{personel.SicilNo} - {personel.Ad} {personel.Soyad}";
    }
}
