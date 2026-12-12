using BankaPersonelSistemi.Dtos;

namespace BankaPersonelSistemi.Contracts
{
    public interface IHesapHareketService
    {
        Task<List<HesapHareketDto>> GetAllAsync();

        Task<List<HesapHareketDto>> GetByHesapIdAsync(int hesapId);

        Task<bool> ParaYatirAsync(
            ParaYatirDto dto,
            int personelId);

        Task<bool> ParaCekAsync(
            ParaCekDto dto,
            int personelId);

        Task<bool> VirmanAsync(
            VirmanDto dto,
            int personelId);
    }
}
