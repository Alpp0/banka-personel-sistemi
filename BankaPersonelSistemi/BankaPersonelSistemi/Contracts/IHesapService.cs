using BankaPersonelSistemi.Dtos;

namespace BankaPersonelSistemi.Contracts
{
    public interface IHesapService
    {
        Task<List<HesapDto>> GetAllAsync();

        Task<HesapDto?> GetByIdAsync(int id);

        Task<HesapDto?> GetByHesapNoAsync(string hesapNo);

        Task<HesapDto?> GetByIbanAsync(string iban);

        Task<List<HesapDto>> GetByMusteriIdAsync(int musteriId);

        Task<HesapDto> HesapOlusturAsync(
            HesapOlusturDto dto,
            int personelId);

        Task<bool> HesapGuncelleAsync(
            int id,
            HesapGuncelleDto dto);

        Task<bool> HesapDurumDegistirAsync(
            int id,
            HesapDurumDto dto);

        Task<bool> HesapPasifeAlAsync(int id);

        Task<HesapSilmeSonucu> HesapSilAsync(int id);
    }

    public enum HesapSilmeSonucu
    {
        Basarili,
        Bulunamadi,
        BakiyeVar,
        IslemGecmisiVar
    }
}
