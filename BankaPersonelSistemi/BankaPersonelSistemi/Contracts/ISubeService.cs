using BankaPersonelSistemi.Dtos;

namespace BankaPersonelSistemi.Contracts
{
    public interface ISubeService
    {
        Task<List<SubeDto>> GetAllAsync();

        Task<SubeDto?> GetByIdAsync(int id);
        Task<SubeDto> SubeOlusturAsync(SubeOlusturDto dto, int? islemYapanPersonelId = null);
        Task SubePasifEtAsync(int id, int islemYapanPersonelId);
        Task SubeAktifEtAsync(int id, int islemYapanPersonelId);
        Task SubeKaliciSilAsync(int id, int islemYapanPersonelId);

    }
}
