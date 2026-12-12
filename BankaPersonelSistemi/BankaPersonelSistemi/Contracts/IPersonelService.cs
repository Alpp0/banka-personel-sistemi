using BankaPersonelSistemi.Dtos;

namespace BankaPersonelSistemi.Contracts
{
    public interface IPersonelService
    {
        Task<List<PersonelDto>> GetAllAsync();

        Task<PersonelDto?> GetByIdAsync(int id);

        Task<PersonelDto?> GetBySicilNoAsync(string sicilNo);

        Task<PersonelDto?> LoginAsync(PersonelGirisDto dto);

        Task<PersonelDto> PersonelOlusturAsync(PersonelOlusturDto dto, int? islemYapanPersonelId = null);

        Task PersonelSilAsync(int id, int islemYapanPersonelId);

        Task PersonelAktifEtAsync(int id, int islemYapanPersonelId);

        Task PersonelKaliciSilAsync(int id, int islemYapanPersonelId);
    }
}
