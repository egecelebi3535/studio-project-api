# Studio Management API

Bir pilates/yoga stüdyosunun üyelerini, salonlarını, eğitmenlerini, ders programını,
aidatlarını ve tahsilat raporlarını yöneten .NET 10 Web API.
İnternet Programcılığı I ve Yazılım Mimarisi dersleri için hazırlanan tek projenin backend kısmıdır.
Arayüz: [studio-project-ui](https://github.com/egecelebi3535/studio-project-ui) (React + Vite).

## Başlangıç reposu

Proje, [goncakoprulu/studio-management-api](https://github.com/goncakoprulu/studio-management-api)
reposundan başlatıldı. `Explain the API source files in Turkish` commit'i ve ondan önceki commit'ler
hocanın hazır kodudur; sonraki commit'ler benim eklediklerimdir.
Başlangıç reposunun kendi açıklaması: [docs/BASLANGIC-README.md](docs/BASLANGIC-README.md).

## Mimari

```
React (UI)  →  Controller  →  Service  →  Repository  →  Supabase PostgreSQL
               isteği alır    kuralı      SQL'i
                              uygular     çalıştırır
```

- **Controllers/**: HTTP isteğini karşılar, işi Service'e verir, uygun HTTP yanıtını döner.
- **Services/**: İş kuralları (ör. "dersi olan salon silinemez"). Hatalar
  `ApiExceptionFilter` ile 400 / 404 / 409 / 503 yanıtına çevrilir.
- **Repositories/**: `IStudioRepository` arayüzü ve iki uygulaması:
  `MockStudioRepository` (bellek) ve `PostgresStudioRepository` (Supabase).
  Hangisinin kullanılacağını `Storage:Provider` ayarı seçer.
- React veritabanına doğrudan bağlanmaz; her istek bu API'den geçer.

## Hazır gelenler ve benim eklediklerim

| Özellik | Hazır | Eklediğim |
|---|---|---|
| Üyeler | Ekleme, listeleme, düzenleme | **Silme** (`DELETE deleteMember/{id}`), bağlı kayıtlarla birlikte tek transaction |
| Salon, Eğitmen, Ders Türü | Listeleme | **Ekleme, düzenleme, silme**; boş/aynı ad → 400; bağlı oturum varsa → **409** |
| Ders programı | Oturum ekleme, listeleme, düzenleme | **Oturum silme**; yeni `session_members` tablosu ile **üye–oturum kaydı** ekleme/kaldırma |
| Aidatlar | Aidat girme, ödendi/bekliyor, eğitmen ücreti güncelleme | **Hatalı aidatı silme**, ödeme tarihi (`paid_at`) |
| Raporlar | – | **Haftalık/aylık tahsilat ve bekleyen aidatlar**; toplamlar veritabanında tek sorguyla |
| Veritabanı | `01_schema.sql`, `02_seed.sql` | `03_permissions.sql`, `04_session_members_and_reports.sql` |

### Eklediğim uç noktalar

| Yöntem | Adres | Not |
|---|---|---|
| DELETE | `/api/members/deleteMember/{id}` | Üye yoksa 404 |
| DELETE | `/api/members/deleteMemberDue/{id}/{period}` | Sadece o dönem silinir |
| POST / PUT / DELETE | `/api/rooms/createRoom`, `updateRoom/{id}`, `deleteRoom/{id}` | Bağlı oturum varsa 409 |
| POST / PUT / DELETE | `/api/trainers/...`, `/api/lesson-types/...` | Salonla aynı kurallar |
| DELETE | `/api/sessions/deleteSession/{id}` | Katılımcı kayıtları da silinir |
| GET / POST / DELETE | `/api/sessions/getSessionMembers/{id}`, `addSessionMember/{id}`, `removeSessionMember/{id}/{memberId}` | Kaldırınca üye ve oturum korunur |
| GET | `/api/reports/getCollectionReport?date=` | Haftalık/aylık tahsilat, bekleyen |
| GET | `/api/reports/getDuesStatus?period=yyyy-MM` | Üyelerin dönem aidat durumu |

## Çalıştırma

Ön koşul: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

Bellekte (veritabanı olmadan):

```sh
dotnet run --launch-profile http
```

Supabase ile (Windows PowerShell):

```powershell
$env:Storage__Provider = "Postgres"
dotnet run --launch-profile http
```

API: http://localhost:5050 — Swagger: http://localhost:5050/swagger

## Supabase bağlantısı

1. Supabase projesinde **SQL Editor**'de dosyaları sırayla çalıştırın:
   `database/01_schema.sql` → `02_seed.sql` → `03_permissions.sql` → `04_session_members_and_reports.sql`.
2. `studio_backend` rolüne parola atayın: `ALTER ROLE studio_backend PASSWORD '<parola>';`
3. **Connect → Session pooler** bilgilerini alın. Kullanıcı adı `studio_backend.<project-ref>` olur.
4. Bağlantıyı yalnızca **user-secrets**'e kaydedin (parola koda ve GitHub'a girmez):

```sh
dotnet user-secrets set "ConnectionStrings:StudioDatabase" "Host=<host>;Port=5432;Database=postgres;Username=studio_backend.<project-ref>;Password=<parola>;SSL Mode=Require;Timeout=15"
```

5. Kontrol: Swagger'dan bir kayıt ekleyin, Supabase **Table Editor → schema: studio** içinde görün,
   API'yi kapatıp açın; kayıt hâlâ okunur.

## Test

Swagger'da örnek kontroller:

- `deleteRoom` → id `1` → **409** "Salon 1 salonuna bağlı … oturum var"
- `createRoom` → `{"name": ""}` → **400**
- `deleteMember` → var olmayan id → **404**

## Sunum sonrası değişiklikler

Sunumdan sonra projeye yeni bir özellik eklenmedi ve kodda düzeltme yapılmadı. Uygulama sunumda gösterilen haliyle teslim edilmiştir.
