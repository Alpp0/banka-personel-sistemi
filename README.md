# Banka Personel Sistemi

Şube, personel, müşteri, hesap, transfer ve döviz işlemlerini yönetmek için hazırlanmış örnek web uygulaması. ASP.NET Core Web API, SQL Server ve Angular arayüzünden oluşur.

## İçerik

- `BankaPersonelSistemi/` — .NET 10 API, Entity Framework Core ve veritabanı migration'ları
- `banka-personel-ui/` — Angular 22 arayüzü

## Gereksinimler

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 22.22.3 veya 24.15.0 ve üzeri](https://nodejs.org/)
- SQL Server (yerel SQL Server veya SQL Server Express)

## Kurulum

### 1. Depoyu indirin

```powershell
git clone https://github.com/Alpp0/banka-personel-sistemi.git
cd banka-personel-sistemi
```

### 2. Veritabanı bağlantısını ayarlayın

Örnek dosyayı yerel ayar dosyasına kopyalayın:

```powershell
Copy-Item BankaPersonelSistemi/BankaPersonelSistemi/appsettings.example.json BankaPersonelSistemi/BankaPersonelSistemi/appsettings.json
```

`appsettings.json` içindeki `ConnectionStrings:DefaultConnection` değerini SQL Server adresinize göre düzenleyin. SQL Server Express için sunucu adı genellikle `localhost\SQLEXPRESS` olur. Gerçek parola ve yerel ayar dosyalarını GitHub'a göndermeyin; `appsettings.json` depoda yok sayılır.

### 3. Veritabanını oluşturun

PowerShell'i depo kökünde açıp migration'ları uygulayın:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.10
dotnet ef database update --project BankaPersonelSistemi/BankaPersonelSistemi/BankaPersonelSistemi.csproj
```

`dotnet-ef` zaten kuruluysa ilk komut yerine `dotnet tool update --global dotnet-ef --version 10.0.10` kullanın. Önce SQL Server'ın çalıştığını ve bağlantı bilgisinin doğru olduğunu kontrol edin.

### 4. API'yi başlatın

```powershell
dotnet run --project BankaPersonelSistemi/BankaPersonelSistemi/BankaPersonelSistemi.csproj --launch-profile https
```

Swagger: https://localhost:7206/swagger. Uygulama ilk açılışta örnek ünvan kayıtlarını oluşturur.

### 5. Yerel demo hesabını oluşturun

Swagger'da önce `POST /api/Sube` ile bir şube oluşturun. İstek gövdesi:

```json
{
  "subeAdi": "Merkez Şube",
  "sehir": "İstanbul",
  "ilce": "Kadıköy"
}
```

Ardından `POST /api/Personel/seed` isteğini çalıştırın. Demo giriş bilgileri: sicil `P001`, şifre `123456`. Bu uç nokta sabit ve tahmin edilebilir bilgiler kullanır; internete açık veya gerçek kullanımlı sistemlerde çalıştırmayın ve yerel deneme bittikten sonra devre dışı bırakın.

### 6. Angular arayüzünü başlatın

Yeni terminalde depo kökünden:

```powershell
cd banka-personel-ui
npm ci
npm start
```

Arayüz http://localhost:4300 adresindedir. API de çalışır durumda olmalıdır. Yerel HTTPS sertifikası uyarısı çıkarsa önce https://localhost:7206/swagger adresini açıp sertifikayı tarayıcıda onaylayın.

## Derleme

API: `dotnet build BankaPersonelSistemi/BankaPersonelSistemi/BankaPersonelSistemi.csproj`

Arayüz: `cd banka-personel-ui; npm run build`

## Notlar

Döviz değerleri backend `appsettings.json` dosyasındaki `DovizKurlari` bölümünde örnektir. Proje eğitim ve geliştirme amaçlıdır; gerçek banka işlemleri veya gerçek müşteri verileri için kullanıma hazır değildir.

## Lisans

Depoda açık kaynak lisansı belirtilmemiştir. Lisans eklenene kadar yeniden kullanım ve dağıtım için depo sahibinden izin alın.
