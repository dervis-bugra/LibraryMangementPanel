# Library Management Panel

[![CI](https://github.com/dervis-bugra/LibraryMangementPanel/actions/workflows/ci.yml/badge.svg)](https://github.com/dervis-bugra/LibraryMangementPanel/actions/workflows/ci.yml)

ASP.NET Core ile geliştirilmiş, N-katmanlı mimariye sahip kütüphane yönetim sistemi.
JWT ile korunan bir **REST API** ve bu API'yi tüketen bir **MVC admin paneli** olmak üzere
iki ayrı uygulamadan oluşur.

Kitap ödünç verme/iade süreci, sayfalama–arama–filtreleme, refresh token ile kesintisiz
oturum, merkezi hata yönetimi ve birim testler içerir.

---

## İçindekiler

- [Özellikler](#özellikler)
- [Teknolojiler](#teknolojiler)
- [Mimari](#mimari)
- [Kimlik Doğrulama Akışı](#kimlik-doğrulama-akışı)
- [API Uç Noktaları](#api-uç-noktaları)
- [Kurulum](#kurulum)
- [Testler](#testler)
- [Bilinen Eksikler](#bilinen-eksikler)

---

## Özellikler

### Alan modeli ve iş kuralları
- Kitap, kategori, üye, ödünç, duyuru ve bülten abonesi yönetimi (tam CRUD)
- **Ödünç verme sistemi** — projedeki gerçek iş mantığı:
  - Ödünçteki bir kitap tekrar ödünç verilemez
  - İade edilmiş bir kayıt tekrar iade edilemez
  - Ödünç alındığında 15 günlük iade tarihi otomatik atanır
- Kitap ↔ Kategori ve Ödünç ↔ Kitap/Üye ilişkileri (Fluent API, `DeleteBehavior.Restrict`)

### API
- **Sayfalama** — `GET /api/Book?page=2&pageSize=10`, sayfalama veritabanı seviyesinde
  (`Skip`/`Take`), cevap `PagedResult<T>` sarmalayıcısıyla döner
- **Arama ve filtreleme** — başlık/yazar/ISBN üzerinde arama, kategoriye göre filtreleme;
  sayfalama ile birlikte çalışır
- **REST semantiğine uygun status kodları** — POST `201 Created` + `Location` başlığı,
  PUT/DELETE `204 No Content`, bulunamayan kayıtta `404`
- **Rol bazlı yetkilendirme** — tüm uçlar `[Authorize(Roles = "Admin")]`
- **FluentValidation** — 11 doğrulayıcı sınıf, doğrulama controller çalışmadan önce yapılır,
  ihlalde otomatik `400` ve açıklamalı mesajlar
- **Global exception handling** — `IExceptionHandler` + `ProblemDetails` (RFC 7807);
  stack trace istemciye gitmez, sunucuda loglanır
- **Swagger'da JWT desteği** — `IOpenApiDocumentTransformer` ile Authorize düğmesi

### Güvenlik
- ASP.NET Core Identity ile kullanıcı ve rol yönetimi
- JWT (15 dakikalık access token)
- **Refresh token** — 7 günlük, veritabanında saklanır, her yenilemede değiştirilir
  (token rotation); WebUI süresi dolmadan önce otomatik yeniler, kullanıcı fark etmez
- Hassas ayarlar (connection string, JWT anahtarı) **user-secrets** ile tutulur,
  kaynak kontrolüne girmez

### Panel (WebUI)
- Dashboard'da gerçek istatistikler — kitap/kategori/üye/duyuru/abone sayıları,
  aktif ödünç ve gecikmiş iade adetleri
- Kitap listesinde arama kutusu, kategori filtresi ve sayfa numaraları
  (filtreler sayfalar arasında korunur)
- Rol tabanlı erişim, özel "Erişim Engellendi" sayfası

### Kalite
- **Serilog** — konsol + günlük dönen dosya (`logs/log-YYYYMMDD.txt`)
- **xUnit + Moq** ile birim testler
- Derleme **0 uyarı, 0 hata** (nullable uyarıları dahil temizlendi)

---

## Teknolojiler

| Alan | Kullanılan |
|---|---|
| Platform | .NET 9, ASP.NET Core (Web API + MVC) |
| Veri erişimi | Entity Framework Core 9, SQL Server, Code First + Migrations |
| Kimlik | ASP.NET Core Identity, JWT Bearer, Refresh Token |
| Eşleme | AutoMapper 16 |
| Doğrulama | FluentValidation 11 |
| Loglama | Serilog 10 |
| Dokümantasyon | Microsoft.AspNetCore.OpenApi + Swagger UI |
| Test | xUnit 2.9, Moq 4.20 |

---

## Mimari

Çözüm yedi projeden oluşur:

```
Library.EntityLayer        Entity'ler ve Identity modelleri (AppUser, AppRole)
Library.DataAccsessLayer   EF Core context'leri, Generic Repository, migrations
Library.BusinessLayer      Servis katmanı ve iş kuralları
Library.DtoLayer           API'nin dışarıya açtığı sözleşmeler (DTO'lar)
Library.WebApi             REST API
Library.WebUI              MVC admin paneli
Library.Tests              xUnit birim testleri
```

**Bağımlılık yönü dışarıdan içe doğrudur:**

- `DataAccsessLayer` ve `BusinessLayer`, `DtoLayer`'ı **referans almaz** — DTO, API'nin dış
  dünyaya verdiği sözdür; veri ve iş katmanı bu sözleşmeye bağımlı olmamalıdır.
  Bu yüzden sayfalama metodu DAL'dan named tuple döner:
  `Task<(List<Book> Items, int TotalCount)>`
- `WebUI`, `DtoLayer`'ı **referans almaz** — API cevaplarının WebUI tarafında kendi
  ViewModel karşılıkları vardır (`PagedResultViewModel<T>`, `DashboardStatsViewModel`).

Bir özellik eklenirken zincir hep aynı yönde ilerler:

```
IXDal → EfXDal → IXService → XManager → API Controller → WebUI Controller → View
```

Generic CRUD işlemleri `GenericRepository<T>` içinde toplanmıştır; entity'ye özgü
sorgular (`GetPagedBookAsync`, `GetActiveBorrowByBookAsync`) ilgili arayüze ayrıca eklenir.

---

## Kimlik Doğrulama Akışı

WebUI tarayıcı tarafında **cookie**, API tarafında **JWT** kullanır:

1. Kullanıcı WebUI'den giriş yapar; Identity şifreyi doğrular
2. WebUI arka planda API'nin `Auth/Login` ucuna istek atar, `token` ve `refreshToken` alır
3. Bu değerler ve token'ın bitiş zamanı **claim** olarak Identity çerezine gömülür
4. API'ye giden her istek `JwtForwardingHandler` (bir `DelegatingHandler`) üzerinden geçer:
   - Token'ın süresine bakılır; 30 saniyeden az kalmışsa `Auth/RefreshToken` ile yenilenir
     ve yeni değerler çereze yazılır
   - `Authorization: Bearer <token>` başlığı eklenir
5. API token'ı imzasından doğrular ve rol kontrolünü yapar

Yenileme isteği, sonsuz döngüyü önlemek için handler'a bağlı olmayan ayrı bir
`HttpClient` (`LibraryApiNoAuth`) ile gönderilir.

---

## API Uç Noktaları

### Auth (yetki gerektirmez)

| Metot | Adres | Gövde | Cevap |
|---|---|---|---|
| POST | `/api/Auth/Login` | `{ userName, password }` | `{ token, refreshToken }` |
| POST | `/api/Auth/RefreshToken` | `{ refreshToken }` | `{ token, refreshToken }` |

### Book — `[Authorize(Roles = "Admin")]`

| Metot | Adres | Cevap |
|---|---|---|
| GET | `/api/Book?page=&pageSize=&search=&categoryId=` | `200` — `PagedResult<BookDto>` |
| GET | `/api/Book/{id}` | `200` / `404` |
| POST | `/api/Book` | `201` + `Location` |
| PUT | `/api/Book` | `204` / `404` |
| DELETE | `/api/Book/{id}` | `204` / `404` |

### Borrow — `[Authorize(Roles = "Admin")]`

| Metot | Adres | Not |
|---|---|---|
| GET | `/api/Borrow` | Kitap ve üye detaylarıyla birlikte |
| POST | `/api/Borrow` | İş kuralı ihlalinde `400` + açıklama |
| PUT | `/api/Borrow/Return/{id}` | İade işlemi |
| DELETE | `/api/Borrow/{id}` | |

### Diğer

`Category`, `Member`, `Announcement`, `NewsletterSubscriber` için aynı beş uç
(sayfalama ve arama yalnızca `Book`'ta mevcuttur).

| Metot | Adres | Cevap |
|---|---|---|
| GET | `/api/Statistics` | Dashboard için yedi sayı |

---

## Kurulum

### Docker ile çalıştırma (en kolay yol)

Gereksinim: Docker Desktop.

**1. Ayar dosyasını oluştur**

```bash
cp .env.example .env
```

`.env` dosyasını aç ve `SQL_SIFRESI` ile `JWT_ANAHTARI` değerlerini kendin belirle:

- SQL şifresi en az 8 karakter olmalı; büyük harf, küçük harf, rakam ve sembol içermeli (SQL Server basit şifreyi kabul etmez).
- JWT anahtarı en az 32 karakter olmalı.

**2. Başlat**

```bash
docker compose up -d --build
```

İlk açılışta API, veritabanı tablolarını kendiliğinden oluşturur (`Migrate()`).

**3. Aç**

- Panel: http://localhost:5297
- API: http://localhost:5164

**4. Durdur**

```bash
docker compose down
```

> Veriyi de silmek için `docker compose down -v` kullan. Bu komut veritabanındaki tüm veriyi siler; bir sonraki başlatmada boş veritabanıyla başlarsın.

**5. İlk giriş**

Docker'da veritabanı boş açılır, hazır kullanıcı yoktur.

1. Panelde http://localhost:5297/Account/Register adresinden kayıt ol. Kullanıcı `Member` rolü alır.
2. Yönetim sayfaları için `Admin` rolü gerekir. Aşağıdaki komutu çalıştır (`<SQL_SIFRESI>` ve `<kullanici_adin>` yerine kendi değerlerini yaz):

```bash
docker compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -C -S localhost -U sa -P "<SQL_SIFRESI>" -d LibraryDb -Q "INSERT INTO AspNetUserRoles (UserId, RoleId) SELECT u.Id, r.Id FROM AspNetUsers u CROSS JOIN AspNetRoles r WHERE u.UserName='<kullanici_adin>' AND r.Name='Admin'"
```

3. Rol verildikten sonra çıkış yapıp yeniden giriş yap. Giriş jetonu (token) eski rolleri taşır, yeni rol ancak yeni girişte geçerli olur.

### Docker olmadan çalıştırma

**Gereksinimler**
- .NET 9 SDK
- SQL Server (LocalDB veya Express yeterli)

### Adımlar

**1. Projeyi klonla**

```bash
git clone https://github.com/dervis-bugra/LibraryMangementPanel.git
cd LibraryMangementPanel
```

**2. Hassas ayarları user-secrets ile tanımla**

Bağlantı dizesi ve JWT anahtarı kaynak kontrolünde tutulmaz. İki proje için ayrı ayrı
tanımlanır:

```bash
dotnet user-secrets --project Library.WebApi set "ConnectionStrings:DefaultConnection" "server=.\SQLEXPRESS;initial catalog=LibraryDb;integrated security=true;TrustServerCertificate=true"
dotnet user-secrets --project Library.WebApi set "Jwt:Key" "<en az 32 karakterlik rastgele bir anahtar>"
dotnet user-secrets --project Library.WebApi set "Jwt:Issuer" "LibraryApi"
dotnet user-secrets --project Library.WebApi set "Jwt:Audience" "LibraryApiUsers"

dotnet user-secrets --project Library.WebUI set "ConnectionStrings:DefaultConnection" "server=.\SQLEXPRESS;initial catalog=LibraryDb;integrated security=true;TrustServerCertificate=true"
```

**3. Veritabanını oluştur**

Package Manager Console'dan (Default project: `Library.DataAccsessLayer`):

```powershell
Update-Database -Context LibraryContext  -StartupProject Library.WebApi
Update-Database -Context IdentityContext -StartupProject Library.WebApi
```

**4. Çalıştır**

`Library.WebApi` ve `Library.WebUI` projelerini birlikte başlat
(Solution'a sağ tık → Set Startup Projects → Multiple startup projects).

| Uygulama | Adres |
|---|---|
| API | http://localhost:5164 |
| Swagger | http://localhost:5164/swagger |
| Panel | http://localhost:5297 |

**5. İlk kullanıcı**

Panelden kayıt olunduğunda kullanıcıya `Member` rolü atanır. Yönetim sayfalarına erişmek
için kullanıcıyı `Admin` rolüne almak gerekir (`AspNetUserRoles` tablosundan veya
Identity üzerinden).

---

## Testler

```bash
dotnet test
```

`Library.Tests` projesi `BorrowManager`'ın iş kurallarını doğrular. Veritabanına
ihtiyaç duyulmaz — `IBorrowDal` arayüzünün sahtesi **Moq** ile üretilir.

| Test | Doğruladığı kural |
|---|---|
| `TBorrowBookAsync_KitapZatenOduncteyse_ExceptionFirlatir` | Ödünçteki kitap tekrar verilemez |
| `TBorrowBookAsync_KitapMusaitse_OduncKaydiEklenir` | Müsait kitap ödünç verilir |
| `TReturnBookAsync_KayitBulunamazsa_ExceptionFirlatir` | Olmayan kayıt iade edilemez |
| `TReturnBookAsync_KitapZatenIadeEdilmisse_ExceptionFirlatir` | İade edilmiş kayıt tekrar iade edilemez |
| `TReturnBookAsync_KitapIadeEdilmemisse_IadeKaydiGuncellenir` | İade işlemi `ReturnDate` alanını doldurur |

`MemberAddDtoValidator` (FluentValidation) kuralları da test edilir. Bu testlerde Moq
gerekmez, çünkü validator veritabanına bağlı olmayan saf bir mantıktır.

| Test | Doğruladığı kural |
|---|---|
| `Validate_GecerliUye_HataVermez` | Geçerli üye verisi hata üretmez |
| `Validate_TelefonDokuzRakamsa_TelefonAlaniHataVerir` | Telefon 10-15 rakam içermeli |
| `Validate_UyelikTarihiGelecektense_TarihAlaniHataVerir` | Üyelik tarihi gelecekte olamaz |

---

## Bilinen Eksikler

Bilinçli olarak yapılmayan veya sonraya bırakılan işler:

- Sayfalama, arama ve filtreleme yalnızca `Book` için mevcut
- WebUI controller'larında tekrarlanan `HttpClient` kodu ortak bir servise çıkarılmadı
- Token ömrü üç ayrı yerde tanımlı; API'nin cevabında bitiş zamanını da döndürmesi daha doğru olurdu
- Test kapsamı sınırlı: `BorrowManager` ve `MemberAddDtoValidator` test edildi. Diğer yöneticiler (`Book`, `Category`, `Member`, `Announcement`, `NewsletterSubscriber`) yalnızca veri katmanına aktarma yapıyor, kendi iş kuralları yok; kalan validator'lar ve `TokenService` için test yok
- Soft delete, önbellekleme (`IMemoryCache`) ve kapak görseli yükleme yok
- `AppUser` ile `Member` arasında ilişki kurulmadı — iki ayrı kullanıcı kavramı
- Docker yapılandırması yalnızca yerel deneme içindir: SQL Server portu (1433) dışarı açık, HTTPS yok, canlı yayın (deploy) yapılmadı

Refresh token için **proaktif yenileme** (istekten önce süre kontrolü) uygulanmıştır.
Üretim sistemlerinde bu yöntem, `401` sonrası yeniden deneme yaklaşımıyla birlikte
kullanılır.

---

## Notlar

Bu proje, Murat Yücedağ'ın "Asp.Net Core Api — Rapid Api ve Api Consume" Udemy kursuna
paralel olarak, kurstaki otel projesi yerine kendi alan modeli (kütüphane) üzerinde
geliştirilmiştir. Kurs kapsamı dışındaki konular — ödünç verme iş kuralları, sayfalama,
arama, refresh token, FluentValidation, Serilog, global exception handling ve birim
testler — sonradan eklenmiştir.
