# PolislikParkurTakip: Askeri & Polis Parkur Takip Portalı

![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?style=flat-square)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-5C2D91?style=flat-square)
![EF Core 8.0.10](https://img.shields.io/badge/EF%20Core-8.0.10-512BD4?style=flat-square)
![SQL Server Express](https://img.shields.io/badge/SQL%20Server-Express-CC2927?style=flat-square)
![Bootstrap 5](https://img.shields.io/badge/Bootstrap-5-7952B3?style=flat-square)

## Proje Demo Videosu

Projenin ekran akışlarını ve temel kullanım senaryolarını içeren sunum videosu (varsa) aşağıdadır:

[Proje Demo Videosu (Bağlantı Eklenecek)](#)

## Proje Hakkında

PolislikParkurTakip; Polislik (POMEM, PMYO, PAEM, İGF), Jandarma (JSGA - JAMYO, Uzman Erbaş) ve TSK / MSÜ fiziki yeterlilik sınavlarına hazırlanan adayların parkur performanslarını dijital ortamda takip etmeleri için geliştirilmiş ASP.NET Core MVC tabanlı bir web uygulamasıdır.

Sistem; adayların ham parkur sürelerini, etap bazlı ceza saniyelerini ve kurum/cinsiyet temelli resmi baraj sınırlarını otomatik olarak hesaplar. Tüm modüllerde fotoğraf yükleme (`IFormFile`), Bootstrap Card detay görünümleri, istemci/sunucu taraflı doğrulamalar (`Data Annotations` & `RegularExpression`) ve Entity Framework Core Code First veritabanı yönetimi yer almaktadır.

## Öne Çıkan Özellikler

* **Kurum & Cinsiyet Bazlı Baraj Hesaplama:** Seçilen kuruma ve cinsiyete göre geçme barajı ve `Geçti / Kaldı` durumu otomatik belirlenir; ham süre ile ceza süresi toplanarak Net Süre hesaplanır.
* **Canlı Sıralama Listesi (Leaderboard):** Adaylar net sürelerine göre sıralanır; kurum ve cinsiyet filtreleriyle görüntülenebilir.
* **Tam CRUD & Fotoğraf Yönetimi:** Öğrenciler, Parkur Etapları ve Ceza Kuralları için ekleme, listeleme, Bootstrap Card detay sayfası, güncelleme ve silme işlemleri sunulur.
* **Gelişmiş Doğrulama Kuralları:** Tüm formlarda `[Required]`, `[Range]`, `[StringLength]` ve `[RegularExpression]` kuralları uygulanır.
* **Otomatik Migration & Başlangıç Verisi (Seed):** İlk açılışta veritabanı şeması oluşturulur; örnek parkur etapları, ceza kuralları ve aday kayıtları otomatik eklenir.

## Kullanılan Teknolojiler ve Mimari

* **Backend:** ASP.NET Core MVC (.NET 8)
* **Veritabanı & ORM:** Entity Framework Core 8.0.10 (Code First) & SQL Server Express (`.\SQLEXPRESS`)
* **Arayüz:** Razor Views & Bootstrap 5
* **Proje Klasörleri:** `Models/`, `Controllers/`, `Views/`, `Data/`, `Helpers/`, `Migrations/`, `wwwroot/`

## Kurulum ve Çalıştırma

1. `appsettings.json` içindeki bağlantı dizesinin yerel SQL Server Express örneğinize (`Server=.\SQLEXPRESS`) uygun olduğundan emin olun.
2. Proje ana klasöründe terminali açıp sırayla aşağıdaki komutları çalıştırın:
   ```powershell
   dotnet ef database update
   dotnet run
