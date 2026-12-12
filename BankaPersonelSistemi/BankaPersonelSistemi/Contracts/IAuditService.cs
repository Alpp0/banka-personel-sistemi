namespace BankaPersonelSistemi.Contracts;

public interface IAuditService
{
    Task<string> GetAktifPersonelKaydiAsync(int personelId);
}
