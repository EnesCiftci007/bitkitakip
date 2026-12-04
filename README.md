# Bitki Takip Sistemi

ASP.NET Core 10.0 Web API ve düz HTML/CSS/JavaScript ile geliştirilmiş bitki bakım ve sulama takip uygulaması.

## Özellikler

- **Özet Paneli:** Toplam, sulaması geciken, bugün sulanacak ve düzenli sulanan bitki sayıları.
- **Arama ve Filtreleme:** Bitki adı/türüne göre arama, konum ve sulama durumuna göre filtreleme.
- **Tek Tıkla Sulama:** Kart üzerinden hızlı sulama kaydı oluşturma ve sonraki sulama tarihini otomatik güncelleme.
- **Bitki Yönetimi (CRUD):** Yeni bitki ekleme, düzenleme ve silme.
- **Bakım Geçmişi:** Sulama, gübreleme, budama, saksı değişimi ve ilaçlama kayıtlarını kronolojik olarak takip etme.
- **JSON Kalıcılığı:** Harici veritabanı gerektirmeden `BitkiTakip/App_Data/bitkiler.json` dosyasında veri saklama (ilk açılışta örnek bitkiler otomatik oluşturulur).

## Proje Yapısı

- `BitkiTakip/Models/` — Alan modelleri (`Bitki`, `BakimKaydi`) ve sulama durumu hesaplama kuralları.
- `BitkiTakip/Repositories/` — `IBitkiRepository` ve `JsonBitkiRepository`.
- `BitkiTakip/Services/` — `IBitkiServisi` ve `BitkiServisi` iş mantığı katmanı.
- `BitkiTakip/Controllers/` — `BitkilerApiController` (`/api/bitkiler` REST API).
- `BitkiTakip/wwwroot/` — Düz HTML (`index.html`, `detay.html`, `form.html`), CSS (`css/style.css`) ve JavaScript (`js/app.js`).
- `BitkiTakip.Tests/` — `BitkiServisi` iş kurallarını doğrulayan xUnit birim testleri.

## Çalıştırma

```bash
dotnet run --project BitkiTakip
```

Birim testlerini çalıştırmak için:

```bash
dotnet test
```
