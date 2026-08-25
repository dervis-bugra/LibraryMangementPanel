# Library Management Panel

ASP.NET Core ile geliştirilmiş, N-katmanlı mimariye sahip bir kütüphane yönetim paneli. Kitap, kategori, üye, duyuru ve bülten abonesi yönetimi; rol tabanlı yetkilendirme ile korunan bir admin panel ve JWT ile güvenceye alınmış bir REST API içerir.

## Kullanılan Teknolojiler

- **.NET 9** / ASP.NET Core (MVC + Web API, iki ayrı proje)
- **Entity Framework Core 9** — Code First, migrations
- **SQL Server**
- **ASP.NET Core Identity** — kullanıcı/rol yönetimi
- **JWT (JSON Web Token)** — API için stateless kimlik doğrulama
- **AutoMapper** — Entity ↔ DTO eşleme
- **Newtonsoft.Json**

## Mimari

Proje, sorumlulukları ayrılmış 6 katmandan oluşuyor:

```
Library.EntityLayer       → Entity ve Identity modelleri
Library.DataAccsessLayer  → EF Core context'leri, Generic Repository, migrations
Library.BusinessLayer     → İş kuralları, servis katmanı
Library.DtoLayer          → API'nin dışarıya açtığı DTO sözleşmeleri
Library.WebApi            → REST API — JWT ile korunan, DTO + AutoMapper kullanan CRUD uç noktaları
Library.WebUI             → MVC admin panel — Identity ile kullanıcı girişi, API'yi HttpClient ile tüketiyor
```

**WebUI ile WebApi arasındaki kimlik doğrulama akışı:** WebUI kendi kullanıcı girişini Identity (cookie tabanlı) ile yönetiyor. Kullanıcı giriş yaptığında, WebUI arka planda API'den de bir JWT alıp bunu cookie'ye gömüyor; API'ye giden her istek, özel bir `DelegatingHandler` aracılığıyla bu token'ı otomatik olarak `Authorization: Bearer` header'ına ekliyor. Böylece hem tarayıcı tarafı (cookie) hem API tarafı (JWT) kendi doğal yöntemiyle korunuyor.

## Özellikler

- Kitap, kategori, üye, duyuru ve bülten abonesi için tam CRUD
- Kayıt / giriş / çıkış (ASP.NET Core Identity)
- Rol tabanlı yetkilendirme (`Admin` / `Member`) — admin sayfaları sadece `Admin` rolüne açık
- Yetkisiz erişimde özel "Erişim Engellendi" sayfası
- API tarafında JWT ile korunan, DTO + AutoMapper kullanan uç noktalar
- Bootstrap tabanlı admin panel teması (sidebar, dashboard, tema tutarlılığı tüm CRUD sayfalarında)

## Çalıştırma

1. `DataAccsessLayer/Context` altındaki bağlantı dizesini kendi SQL Server instance'ına göre düzenle
2. Package Manager Console'dan migration'ları uygula:
   ```
   Update-Database -Context LibraryContext
   Update-Database -Context IdentityContext
   ```
3. Solution'da `Library.WebApi` ve `Library.WebUI` projelerini birlikte (multiple startup projects) başlat
4. `Library.WebApi/appsettings.json` içindeki `Jwt` bölümünü kendi ortamına göre ayarla

## Not

Bu proje, Murat Yücedağ'ın "Asp.Net Core Api - Rapid Api ve Api Consume" Udemy kursuna paralel, öğrenme amacıyla geliştirilmektedir — kurstaki otel projesi yerine kendi alan modeli (kütüphane) üzerinde uygulanmıştır.
