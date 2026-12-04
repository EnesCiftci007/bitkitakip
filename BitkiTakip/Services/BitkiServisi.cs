using BitkiTakip.Models;
using BitkiTakip.Repositories;

namespace BitkiTakip.Services;

public class BitkiServisi : IBitkiServisi
{
    private readonly IBitkiRepository _repository;
    private readonly Func<DateTime> _tarihSaglayici;

    public BitkiServisi(IBitkiRepository repository, Func<DateTime>? tarihSaglayici = null)
    {
        _repository = repository;
        _tarihSaglayici = tarihSaglayici ?? (() => DateTime.Today);
    }

    public async Task<List<Bitki>> ListeleAsync(string? arama = null, string? konum = null, SulamaDurumu? durum = null)
    {
        var bugun = _tarihSaglayici().Date;
        var bitkiler = await _repository.TumunuGetirAsync();

        IEnumerable<Bitki> sorgu = bitkiler;

        if (!string.IsNullOrWhiteSpace(arama))
        {
            var aranan = arama.Trim();
            sorgu = sorgu.Where(b =>
                b.Ad.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                b.Tur.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                b.Konum.Contains(aranan, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(konum))
        {
            var seciliKonum = konum.Trim();
            sorgu = sorgu.Where(b => b.Konum.Equals(seciliKonum, StringComparison.OrdinalIgnoreCase));
        }

        if (durum.HasValue)
        {
            sorgu = sorgu.Where(b => b.DurumHesapla(bugun) == durum.Value);
        }

        return sorgu
            .OrderBy(b => b.KalanGun(bugun))
            .ThenBy(b => b.Ad)
            .ToList();
    }

    public async Task<List<string>> KonumlariGetirAsync()
    {
        var bitkiler = await _repository.TumunuGetirAsync();
        return bitkiler
            .Select(b => b.Konum.Trim())
            .Where(k => !string.IsNullOrWhiteSpace(k))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(k => k)
            .ToList();
    }

    public async Task<Bitki?> DetayGetirAsync(Guid id)
    {
        var bitki = await _repository.IdIleGetirAsync(id);
        if (bitki is null) return null;

        bitki.BakimGecmisi = bitki.BakimGecmisi
            .OrderByDescending(k => k.Tarih)
            .ToList();

        return bitki;
    }

    public async Task<Bitki> YeniBitkiOlusturAsync(Bitki bitki)
    {
        if (string.IsNullOrWhiteSpace(bitki.Ad))
            throw new ArgumentException("Bitki adı boş olamaz.", nameof(bitki));

        if (bitki.SulamaAraligiGun < 1 || bitki.SulamaAraligiGun > 180)
            throw new ArgumentOutOfRangeException(nameof(bitki), "Sulama aralığı 1 ile 180 gün arasında olmalıdır.");

        var bugun = _tarihSaglayici();

        bitki.Id = Guid.NewGuid();
        bitki.Ad = bitki.Ad.Trim();
        bitki.Tur = bitki.Tur.Trim();
        bitki.Konum = bitki.Konum.Trim();
        bitki.Notlar = string.IsNullOrWhiteSpace(bitki.Notlar) ? null : bitki.Notlar.Trim();
        bitki.EklenmeTarihi = bugun;
        bitki.SonSulamaTarihi = bitki.SonSulamaTarihi == default ? bugun.Date : bitki.SonSulamaTarihi.Date;

        bitki.BakimGecmisi ??= new List<BakimKaydi>();
        if (bitki.BakimGecmisi.Count == 0)
        {
            bitki.BakimGecmisi.Add(new BakimKaydi
            {
                Tip = BakimTipi.Sulama,
                Tarih = bitki.SonSulamaTarihi,
                Aciklama = "İlk kayıt oluşturuldu."
            });
        }

        await _repository.EkleAsync(bitki);
        return bitki;
    }

    public async Task<bool> BitkiGuncelleAsync(Bitki guncelBitki)
    {
        if (guncelBitki.SulamaAraligiGun < 1 || guncelBitki.SulamaAraligiGun > 180)
            throw new ArgumentOutOfRangeException(nameof(guncelBitki), "Sulama aralığı 1 ile 180 gün arasında olmalıdır.");

        var mevcut = await _repository.IdIleGetirAsync(guncelBitki.Id);
        if (mevcut is null) return false;

        mevcut.Ad = guncelBitki.Ad.Trim();
        mevcut.Tur = guncelBitki.Tur.Trim();
        mevcut.Kategori = guncelBitki.Kategori;
        mevcut.Konum = guncelBitki.Konum.Trim();
        mevcut.SulamaAraligiGun = guncelBitki.SulamaAraligiGun;
        mevcut.IsikIhtiyaci = guncelBitki.IsikIhtiyaci;
        mevcut.SonSulamaTarihi = guncelBitki.SonSulamaTarihi.Date;
        mevcut.Notlar = string.IsNullOrWhiteSpace(guncelBitki.Notlar) ? null : guncelBitki.Notlar.Trim();

        await _repository.GuncelleAsync(mevcut);
        return true;
    }

    public Task<bool> BitkiSilAsync(Guid id)
    {
        return _repository.SilAsync(id);
    }

    public Task<bool> SulamaYapAsync(Guid id, string? aciklama = null)
    {
        var simdi = _tarihSaglayici();
        var notMetni = string.IsNullOrWhiteSpace(aciklama) ? "Hızlı sulama yapıldı." : aciklama.Trim();
        return BakimKaydiEkleAsync(id, BakimTipi.Sulama, simdi, notMetni);
    }

    public async Task<bool> BakimKaydiEkleAsync(Guid id, BakimTipi tip, DateTime tarih, string? aciklama)
    {
        var bitki = await _repository.IdIleGetirAsync(id);
        if (bitki is null) return false;

        bitki.BakimGecmisi.Add(new BakimKaydi
        {
            Id = Guid.NewGuid(),
            Tip = tip,
            Tarih = tarih,
            Aciklama = string.IsNullOrWhiteSpace(aciklama) ? null : aciklama.Trim()
        });

        if (tip == BakimTipi.Sulama && tarih.Date >= bitki.SonSulamaTarihi.Date)
        {
            bitki.SonSulamaTarihi = tarih.Date;
        }

        await _repository.GuncelleAsync(bitki);
        return true;
    }

    public async Task<OzetIstatistik> OzetIstatistikGetirAsync()
    {
        var bugun = _tarihSaglayici().Date;
        var bitkiler = await _repository.TumunuGetirAsync();

        var geciken = 0;
        var bugunSulanacak = 0;
        var saglikli = 0;

        foreach (var bitki in bitkiler)
        {
            switch (bitki.DurumHesapla(bugun))
            {
                case SulamaDurumu.Gecikti:
                    geciken++;
                    break;
                case SulamaDurumu.Bugun:
                    bugunSulanacak++;
                    break;
                default:
                    saglikli++;
                    break;
            }
        }

        return new OzetIstatistik(bitkiler.Count, geciken, bugunSulanacak, saglikli);
    }
}
