using BankaPersonelSistemi.Dtos;

namespace BankaPersonelSistemi.Contracts
{
    public interface IMusteriService
    {
        Task<List<MusteriDto>> GetAllAsync();

        Task<MusteriDto?> GetByIdAsync(int id);
        Task<MusteriDetayDto?> GetDetayAsync(int id);

        Task<MusteriDto?> GetByTcknAsync(string tckn);

        Task<MusteriDto?> GetByVknAsync(string vkn);

        Task<MusteriDto?> GetByMusteriNoAsync(string musteriNo);

        Task<MusteriDto> MusteriOlusturAsync(
            MusteriOlusturDto dto,
            int personelId);

        Task<bool> MusteriGuncelleAsync(
            int id,
            MusteriGuncelleDto dto,
            int personelId);

        Task<bool> MusteriDurumDegistirAsync(
            int id,
            MusteriDurumDto dto);
    }
}
