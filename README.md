# Tepsi: Kafeterya Ön Sipariş

[![CI](https://github.com/fatihby48/KafeteryaSiparis/actions/workflows/ci.yml/badge.svg)](https://github.com/fatihby48/KafeteryaSiparis/actions/workflows/ci.yml)

GitHub deposu: <https://github.com/fatihby48/KafeteryaSiparis>

Öğrenciler menüden tepsilerini doldurur, teslim gününü ve saatini seçer, siparişlerini sıra numarasıyla bankodan alır.
Kafeterya yöneticisi menüyü, teslim saatlerini ve siparişlerin durumunu yönetir. Web Programlama dersi projesidir.

| Katman | Teknoloji |
| --- | --- |
| Önyüz | React 19, React Router 7, Vite 6 |
| Sunucu | ASP.NET Core 9 Web API, EF Core 9 |
| Veritabanı | PostgreSQL 16 |
| Kimlik | JWT, bcrypt |
| Test ve CI | xUnit, GitHub Actions |

## Kurulum

Gerekenler: .NET 9 SDK, Node.js 22 veya üstü, PostgreSQL (kurulu ya da Docker ile).

**1. Ayarlar.** `.env.example` dosyasını depo kökünde `.env` adıyla kopyalayın; veritabanı şifresini, JWT anahtarını ve yönetici şifresini kendiniz belirleyin.

```powershell
Copy-Item .env.example .env
```

**2. Veritabanı.** PostgreSQL kuruluysa `.env` içindeki bağlantı dizesini ona göre düzenleyin. Docker kullanacaksanız `SIFRE` yerine `.env` dosyasına yazdığınız şifreyi koyun:

```powershell
docker run -d --name kafeterya-db -p 5433:5432 -e POSTGRES_DB=kafeterya -e POSTGRES_USER=kafeterya -e POSTGRES_PASSWORD=SIFRE -v kafeterya-veri:/var/lib/postgresql/data postgres:16-alpine
```

**3. API** (http://localhost:5080). İlk açılışta migration'lar uygulanır; yönetici hesabı, örnek menü ve teslim saatleri eklenir.

```powershell
dotnet run --project backend/KafeteryaSiparis.Api
```

**4. Önyüz** (http://localhost:5174). `/api` istekleri API'ye yönlendirilir.

```powershell
cd frontend
npm ci
npm run dev
```

Yönetici olarak `.env` dosyasındaki `Seed__YoneticiEposta` ve `Seed__YoneticiSifre` ile giriş yapılır. Öğrenci hesabı **Kayıt ol** ekranından açılır.

## Ekranlar

- **Menü:** arama (Türkçe karaktere duyarsız: `corba` yazınca "Çorba" bulunur), kategori, fiyat ve vejetaryen filtresi, sıralama, sayfalama. Seçilenler tabldot tepsisinin gözlerine yerleşir.
- **Ürün detayı** ve yönetici için **ürün ekleme/düzenleme**
- **Giriş** ve **kayıt**
- **Sipariş verme:** gün ve kalan yeri gösteren teslim saati seçimi
- **Siparişler** ve sıra numaralı **sipariş fişi**
- **Profil** (öğrenci); **teslim saatleri** ve **öğrenciler** (yönetici)

## Sipariş kuralları

- Bugünden en çok 7 gün sonrasına, yalnızca hafta içi sipariş verilir (İstanbul saatiyle).
- Sipariş ve öğrenci iptali, teslim saatinden 30 dakika önce kapanır. Hazırlanmaya başlayan siparişi öğrenci iptal edemez.
- Her teslim saatinin günlük kapasitesi vardır. Aynı anda gelen siparişlerde kapasitenin aşılmaması için teslim saati satırı işlem boyunca kilitlenir.
- Tutar, istemciden gelen değere göre değil menüdeki fiyattan hesaplanır ve siparişte saklanır.
- Durum sırası: alındı, hazırlanıyor, hazır, teslim edildi. Yönetici teslimden önce iptal edebilir.

## API

| Yöntem | Adres | Yetki | Başarı |
| --- | --- | --- | --- |
| POST | `/api/auth/kayit` | herkes | 201 |
| POST | `/api/auth/giris` | herkes | 200 |
| GET | `/api/auth/ben` | oturum | 200 |
| GET | `/api/menu?ara=&kategori=&vejetaryen=&satista=&enCokFiyat=&sirala=&sayfa=&sayfaBoyutu=` | herkes | 200 |
| GET | `/api/menu/{id}` | herkes | 200 |
| POST | `/api/menu` | yönetici | 201 |
| PUT | `/api/menu/{id}` | yönetici | 204 |
| PATCH | `/api/menu/{id}/satis` | yönetici | 200 |
| DELETE | `/api/menu/{id}` | yönetici | 204 |
| GET | `/api/teslim-saatleri` | herkes | 200 |
| GET | `/api/teslim-saatleri/uygunluk/{tarih}` | herkes | 200 |
| GET | `/api/teslim-saatleri/{id}` | herkes | 200 |
| POST | `/api/teslim-saatleri` | yönetici | 201 |
| PUT | `/api/teslim-saatleri/{id}` | yönetici | 204 |
| DELETE | `/api/teslim-saatleri/{id}` | yönetici | 204 |
| GET | `/api/siparisler?ara=&durum=&tarih=&teslimSaatiId=&sayfa=` | öğrenci (kendi), yönetici (tümü) | 200 |
| GET | `/api/siparisler/{id}` | sahibi, yönetici | 200 |
| POST | `/api/siparisler` | öğrenci | 201 |
| PATCH | `/api/siparisler/{id}/iptal` | sahibi | 200 |
| PATCH | `/api/siparisler/{id}/durum` | yönetici | 200 |
| GET | `/api/ogrenciler?ara=&sayfa=` | yönetici | 200 |
| GET | `/api/ogrenciler/{id}` | kendisi, yönetici | 200 |
| PUT | `/api/ogrenciler/{id}` | kendisi, yönetici | 204 |

Hatalar `ProblemDetails` biçimindedir: 400 geçersiz girdi veya kural dışı istek, 401 oturum yok, 403 yetki yok, 404 kayıt yok, 409 çakışma (dolu teslim saati, kayıtlı e-posta, siparişte kullanılan ürünün silinmesi).
Geliştirme ortamında OpenAPI belgesi `/openapi/v1.json` adresindedir.

## Veritabanı

```mermaid
erDiagram
    Kullanicilar ||--o| Ogrenciler : "KullaniciId"
    Ogrenciler ||--o{ Siparisler : "OgrenciId"
    TeslimSaatleri ||--o{ Siparisler : "TeslimSaatiId"
    Siparisler ||--|{ SiparisKalemleri : "SiparisId"
    MenuUrunleri ||--o{ SiparisKalemleri : "MenuUrunuId"
```

Migration dosyaları `backend/KafeteryaSiparis.Api/Data/Migrations`, aynı şemanın SQL betiği `database/schema.sql` içindedir. Model değişince ikisi de güncellenir:

```powershell
cd backend
dotnet tool restore
dotnet ef migrations add DegisiklikAdi -p KafeteryaSiparis.Api -o Data/Migrations
dotnet ef migrations script -i -p KafeteryaSiparis.Api -o ../database/schema.sql
```

## Güvenlik

- Şifreler bcrypt (maliyet 11) ile hash'lenir. Hatalı giriş, hesabın var olup olmadığını belli etmez.
- Rol denetimi API'de politikalarla yapılır; öğrenci yalnızca kendi siparişine ve profiline erişir.
- Sorgular EF Core ile parametrelidir. Tek ham sorgu olan satır kilidi de `FromSql` ile parametre gönderir.
- Bütün girdiler sunucuda doğrulanır. React çıktıyı kodlayarak basar, `dangerouslySetInnerHTML` kullanılmaz; metin alanları ayrıca `<` ve `>` içeremez.
- Gizli bilgiler `.env` dosyasındadır ve depoya eklenmez. `appsettings.json` içindeki karşılıkları boştur.

## Testler

```powershell
dotnet test backend
```

Birim testleri ile API'yi uçtan uca çağıran testler vardır. Varsayılan olarak bellek içi veritabanı kullanılır ve eşzamanlı sipariş testi atlanır. Hepsini gerçek PostgreSQL ile çalıştırmak için sunucuyu gösterin; her test sınıfı kendi geçici veritabanını açıp siler:

```powershell
$env:KAFETERYA_TEST_DB = "Host=localhost;Port=5433;Username=kafeterya;Password=SIFRE"
dotnet test backend
```

Önyüz denetimi:

```powershell
npm --prefix frontend run lint
npm --prefix frontend run build
```

## Sürekli entegrasyon (ek özellik)

`.github/workflows/ci.yml`, her dala yapılan her push'ta ve çekme isteklerinde üç iş çalıştırır:

1. **API testleri:** PostgreSQL 16 servisiyle derleme (uyarılar hata sayılır) ve bütün testler. Ardından migration'ların modelle, `schema.sql` dosyasının migration'larla uyumu denetlenir. Test sonuçları `test-sonuclari` adıyla indirilebilir.
2. **Önyüz:** `npm ci`, ESLint (uyarıya izin yok) ve üretim derlemesi.
3. **Yasaklı dosya denetimi:** derleme çıktısı, kütüphane veya `.env` depoya eklenmişse iş başarısız olur.

Çalıştırmak için projeyi bir GitHub deposuna gönderin; sonuçlar deponun **Actions** sekmesinde görünür. Gizli değişken tanımlamak gerekmez.

```powershell
git remote add origin https://github.com/KULLANICI/DEPO.git
git push -u origin main
```
