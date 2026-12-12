namespace BankaPersonelSistemi.Security
{
    public static class PersonelYetkiHelper
    {
        private static readonly string[] YonetimUnvanlari =
        [
            "sistem yoneticisi",
            "admin",
            "yonetici",
            "sube muduru",
            "operasyon yetkilisi"
        ];

        public static bool YonetimYetkisiVarMi(string? unvanAdi)
        {
            if (string.IsNullOrWhiteSpace(unvanAdi))
            {
                return false;
            }

            var normalized = Normalize(unvanAdi);
            return YonetimUnvanlari.Contains(normalized);
        }

        private static string Normalize(string value)
        {
            return value
                .Trim()
                .ToLowerInvariant()
                .Replace('ç', 'c')
                .Replace('ğ', 'g')
                .Replace('ı', 'i')
                .Replace('ö', 'o')
                .Replace('ş', 's')
                .Replace('ü', 'u');
        }
    }
}
