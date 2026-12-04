using System.Text.Json;
using BitkiTakip.Models;

namespace BitkiTakip.Repositories;

public class JsonBitkiRepository : IBitkiRepository
{
    private readonly string _dosyaYolu;
    private readonly SemaphoreSlim _kilit = new(1, 1);

    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public JsonBitkiRepository(IWebHostEnvironment ortam)
    {
        var veriKlasoru = Path.Combine(ortam.ContentRootPath, "App_Data");
        Directory.CreateDirectory(veriKlasoru);
        _dosyaYolu = Path.Combine(veriKlasoru, "bitkiler.json");
    }

    public async Task<List<Bitki>> TumunuGetirAsync()
    {
        await _kilit.WaitAsync();
        try
        {
            return await DosyadanOkuVeyaOrnekOlusturAsync();
        }
        finally
        {
            _kilit.Release();
        }
    }

    public async Task<Bitki?> IdIleGetirAsync(Guid id)
    {
        var bitkiler = await TumunuGetirAsync();
        return bitkiler.FirstOrDefault(b => b.Id == id);
    }

    public async Task EkleAsync(Bitki bitki)
    {
        await _kilit.WaitAsync();
        try
        {
            var bitkiler = await DosyadanOkuVeyaOrnekOlusturAsync();
            bitkiler.Add(bitki);
            await DosyayaYazAsync(bitkiler);
        }
        finally
        {
            _kilit.Release();
        }
    }

    public async Task GuncelleAsync(Bitki bitki)
    {
        await _kilit.WaitAsync();
        try
        {
            var bitkiler = await DosyadanOkuVeyaOrnekOlusturAsync();
            var indeks = bitkiler.FindIndex(b => b.Id == bitki.Id);
            if (indeks >= 0)
            {
                bitkiler[indeks] = bitki;
                await DosyayaYazAsync(bitkiler);
            }
        }
        finally
        {
            _kilit.Release();
        }
    }

    public async Task<bool> SilAsync(Guid id)
    {
        await _kilit.WaitAsync();
        try
        {
            var bitkiler = await DosyadanOkuVeyaOrnekOlusturAsync();
            var silinen = bitkiler.RemoveAll(b => b.Id == id);
            if (silinen > 0)
            {
                await DosyayaYazAsync(bitkiler);
                return true;
            }
            return false;
        }
        finally
        {
            _kilit.Release();
        }
    }

    private async Task<List<Bitki>> DosyadanOkuVeyaOrnekOlusturAsync()
    {
        if (!File.Exists(_dosyaYolu))
        {
            var ornekler = OrnekBitkileriOlustur();
            await DosyayaYazAsync(ornekler);
            return ornekler;
        }

        var icerik = await File.ReadAllTextAsync(_dosyaYolu);
        if (string.IsNullOrWhiteSpace(icerik))
        {
            return new List<Bitki>();
        }

        return JsonSerializer.Deserialize<List<Bitki>>(icerik, JsonAyarlari) ?? new List<Bitki>();
    }

    private async Task DosyayaYazAsync(List<Bitki> bitkiler)
    {
        var json = JsonSerializer.Serialize(bitkiler, JsonAyarlari);
        await File.WriteAllTextAsync(_dosyaYolu, json);
    }

    private static List<Bitki> OrnekBitkileriOlustur()
    {
        var bugun = DateTime.Today;

        return new List<Bitki>
        {
            new()
            {
                Ad = "Deve Tabanı",
                Tur = "Monstera Deliciosa",
                Kategori = BitkiKategorisi.IcMekan,
                Konum = "Salon",
                SulamaAraligiGun = 7,
                IsikIhtiyaci = IsikIhtiyaci.Orta,
                SonSulamaTarihi = bugun.AddDays(-9),
                EklenmeTarihi = bugun.AddDays(-45),
                Notlar = "Yapraklarını haftada bir nemli bezle silmek iyi geliyor.",
                BakimGecmisi = new List<BakimKaydi>
                {
                    new() { Tip = BakimTipi.Sulama, Tarih = bugun.AddDays(-9), Aciklama = "Dinlendirilmiş su ile sulandı." },
                    new() { Tip = BakimTipi.Gubreleme, Tarih = bugun.AddDays(-20), Aciklama = "Sıvı yeşil yaprak gübresi verildi." }
                }
            },
            new()
            {
                Ad = "Fesleğen",
                Tur = "Ocimum Basilicum",
                Kategori = BitkiKategorisi.Aromatik,
                Konum = "Mutfak Penceresi",
                SulamaAraligiGun = 2,
                IsikIhtiyaci = IsikIhtiyaci.DogrudanGunes,
                SonSulamaTarihi = bugun.AddDays(-2),
                EklenmeTarihi = bugun.AddDays(-30),
                Notlar = "Üst filizleri düzenli budanınca daha gür büyüyor.",
                BakimGecmisi = new List<BakimKaydi>
                {
                    new() { Tip = BakimTipi.Sulama, Tarih = bugun.AddDays(-2), Aciklama = "Toprak kurumuştu, bol su verildi." },
                    new() { Tip = BakimTipi.Budama, Tarih = bugun.AddDays(-6), Aciklama = "Çiçeklenen uçlar alındı." }
                }
            },
            new()
            {
                Ad = "Barış Çiçeği",
                Tur = "Spathiphyllum",
                Kategori = BitkiKategorisi.Cicekli,
                Konum = "Çalışma Odası",
                SulamaAraligiGun = 5,
                IsikIhtiyaci = IsikIhtiyaci.Dusuk,
                SonSulamaTarihi = bugun.AddDays(-4),
                EklenmeTarihi = bugun.AddDays(-60),
                Notlar = "Susadığında yaprakları hafifçe aşağı eğilir.",
                BakimGecmisi = new List<BakimKaydi>
                {
                    new() { Tip = BakimTipi.Sulama, Tarih = bugun.AddDays(-4), Aciklama = "Normal sulama yapıldı." }
                }
            },
            new()
            {
                Ad = "Paşa Kılıcı",
                Tur = "Sansevieria Trifasciata",
                Kategori = BitkiKategorisi.IcMekan,
                Konum = "Yatak Odası",
                SulamaAraligiGun = 14,
                IsikIhtiyaci = IsikIhtiyaci.Dusuk,
                SonSulamaTarihi = bugun.AddDays(-4),
                EklenmeTarihi = bugun.AddDays(-90),
                Notlar = "Fazla sudan hoşlanmaz, toprağın tamamen kurumasını bekle.",
                BakimGecmisi = new List<BakimKaydi>
                {
                    new() { Tip = BakimTipi.Sulama, Tarih = bugun.AddDays(-4), Aciklama = "Az miktarda su verildi." },
                    new() { Tip = BakimTipi.SaksiDegisimi, Tarih = bugun.AddDays(-50), Aciklama = "Drenajlı toprak saksıya alındı." }
                }
            },
            new()
            {
                Ad = "Aloe Vera",
                Tur = "Aloe Barbadensis",
                Kategori = BitkiKategorisi.Sukulent,
                Konum = "Balkon",
                SulamaAraligiGun = 12,
                IsikIhtiyaci = IsikIhtiyaci.Yuksek,
                SonSulamaTarihi = bugun.AddDays(-3),
                EklenmeTarihi = bugun.AddDays(-75),
                Notlar = "Kışın soğuk rüzgardan korunmalı.",
                BakimGecmisi = new List<BakimKaydi>
                {
                    new() { Tip = BakimTipi.Sulama, Tarih = bugun.AddDays(-3), Aciklama = "Dip kısmından sulandı." }
                }
            }
        };
    }
}
