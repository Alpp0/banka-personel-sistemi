using BankaPersonelSistemi.Dtos;

namespace BankaPersonelSistemi.Contracts
{
    public interface IUnvanService
    {
        Task<List<UnvanDto>> GetAllAsync();

        Task<UnvanDto?> GetByIdAsync(int id);

        Task<UnvanDto> OlusturAsync(UnvanOlusturDto dto);
    }
}
