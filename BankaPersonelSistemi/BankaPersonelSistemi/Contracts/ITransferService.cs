using BankaPersonelSistemi.Dtos;

namespace BankaPersonelSistemi.Contracts
{
    public interface ITransferService
    {
        Task<List<TransferDto>> GetAllAsync();

        Task<TransferDto?> GetByIdAsync(int id);

        Task<List<TransferDto>> GetByHesapIdAsync(int hesapId);

        Task<bool> TransferYapAsync(
            TransferDto dto,
            int personelId);
    }
}