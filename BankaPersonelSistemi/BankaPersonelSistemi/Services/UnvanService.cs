using BankaPersonelSistemi.Contracts;
using BankaPersonelSistemi.Data;
using BankaPersonelSistemi.Dtos;
using BankaPersonelSistemi.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankaPersonelSistemi.Services
{
    public class UnvanService : IUnvanService
    {
        private readonly BankaDbContext _context;

        public UnvanService(BankaDbContext context)
        {
            _context = context;
        }

        public async Task<List<UnvanDto>> GetAllAsync()
        {
            return await _context.Unvanlar
                .Select(x => new UnvanDto
                {
                    Id = x.Id,
                    UnvanAdi = x.UnvanAdi
                })
                .ToListAsync();
        }

        public async Task<UnvanDto?> GetByIdAsync(int id)
        {
            return await _context.Unvanlar
                .Where(x => x.Id == id)
                .Select(x => new UnvanDto
                {
                    Id = x.Id,
                    UnvanAdi = x.UnvanAdi
                })
                .FirstOrDefaultAsync();
        }

        public async Task<UnvanDto> OlusturAsync(UnvanOlusturDto dto)
        {
            var unvanAdi = dto.UnvanAdi.Trim();

            if (string.IsNullOrWhiteSpace(unvanAdi))
            {
                throw new Exception("Ünvan adı zorunludur.");
            }

            var varMi = await _context.Unvanlar
                .AnyAsync(x => x.UnvanAdi == unvanAdi);

            if (varMi)
            {
                throw new Exception("Bu ünvan zaten kayıtlı.");
            }

            var unvan = new Unvan
            {
                UnvanAdi = unvanAdi
            };

            _context.Unvanlar.Add(unvan);
            await _context.SaveChangesAsync();

            return new UnvanDto
            {
                Id = unvan.Id,
                UnvanAdi = unvan.UnvanAdi
            };
        }
    }
}
