using BankaPersonelSistemi.Dtos;

namespace BankaPersonelSistemi.Contracts
{
    public interface IDovizIslemService
    {
        Task<List<DovizIslemDto>> GetAllAsync();
        DovizKurDto GetKurlar();

        Task<DovizIslemDto?> GetByIdAsync(int id);

        Task<List<DovizIslemDto>> GetByMusteriIdAsync(int musteriId);

        Task<List<DovizIslemDto>> GetByHesapIdAsync(int hesapId);

        Task<bool> DovizAlAsync(
            DovizIslemDto dto,
            int personelId);

        Task<bool> DovizSatAsync(
            DovizIslemDto dto,
            int personelId);
    }
}
