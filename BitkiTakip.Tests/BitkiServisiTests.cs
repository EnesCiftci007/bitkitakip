using BitkiTakip.Models;
using BitkiTakip.Repositories;
using BitkiTakip.Services;

namespace BitkiTakip.Tests;

internal class BellekBitkiRepository : IBitkiRepository
{
    private readonly List<Bitki> _kayitlar = new();

    public Task<List<Bitki>> TumunuGetirAsync() => Task.FromResult(_kayitlar.ToList());

    public Task<Bitki?> IdIleGetirAsync(Guid id) =>
        Task.FromResult(_kayitlar.FirstOrDefault(b => b.Id == id));

    public Task EkleAsync(Bitki bitki)
    {
        _kayitlar.Add(bitki);
        return Task.CompletedTask;
    }

    public Task GuncelleAsync(Bitki bitki)
    {
        var indeks = _kayitlar.FindIndex(b => b.Id == bitki.Id);
        if (indeks >= 0) _kayitlar[indeks] = bitki;
        return Task.CompletedTask;
    }

    public Task<bool> SilAsync(Guid id)
    {
        var silinen = _kayitlar.RemoveAll(b => b.Id == id);
        return Task.FromResult(silinen > 0);
    }
}

public class BitkiServisiTests
{
    private static readonly DateTime SabitBugun = new(2026, 12, 2);

    [Theory]
    [InlineData(-8, 7, SulamaDurumu.Gecikti)]
    [InlineData(-7, 7, SulamaDurumu.Bugun)]
    [InlineData(-6, 7, SulamaDurumu.Yaklasan)]
    [InlineData(-2, 7, SulamaDurumu.Iyi)]
    public void DurumHesapla_GunFarkinaGoreDogruDurumuDoner(int sonSulamaGunFarki, int aralik, SulamaDurumu beklenen)
    {
        var bitki = new Bitki
        {
            Ad = "Test Bitki",
            Tur = "Test Tur",
            Konum = "Salon",
            SulamaAraligiGun = aralik,
            SonSulamaTarihi = SabitBugun.AddDays(sonSulamaGunFarki)
        };

        var sonuc = bitki.DurumHesapla(SabitBugun);

        Assert.Equal(beklenen, sonuc);
    }

    [Fact]
    public async Task SulamaYapAsync_SonSulamaTarihiniGuncellerVeGecmiseEkler()
    {
        var repo = new BellekBitkiRepository();
        var servis = new BitkiServisi(repo, () => SabitBugun);

        var bitki = await servis.YeniBitkiOlusturAsync(new Bitki
        {
            Ad = "Kaktüs",
            Tur = "Cactaceae",
            Konum = "Balkon",
            SulamaAraligiGun = 10,
            SonSulamaTarihi = SabitBugun.AddDays(-12)
        });

        var basarili = await servis.SulamaYapAsync(bitki.Id, "Az su verildi");
        var guncel = await servis.DetayGetirAsync(bitki.Id);

        Assert.True(basarili);
        Assert.NotNull(guncel);
        Assert.Equal(SabitBugun, guncel!.SonSulamaTarihi);
        Assert.Contains(guncel.BakimGecmisi, k => k.Tip == BakimTipi.Sulama && k.Aciklama == "Az su verildi");
    }

    [Fact]
    public async Task YeniBitkiOlusturAsync_GecersizSulamaAraligindaHataFirlatir()
    {
        var repo = new BellekBitkiRepository();
        var servis = new BitkiServisi(repo, () => SabitBugun);

        var hataliBitki = new Bitki
        {
            Ad = "Orkide",
            Tur = "Phalaenopsis",
            Konum = "Salon",
            SulamaAraligiGun = 0
        };

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => servis.YeniBitkiOlusturAsync(hataliBitki));
    }

    [Fact]
    public async Task BakimKaydiEkleAsync_GubrelemeSonSulamaTarihiniDegistirmez()
    {
        var repo = new BellekBitkiRepository();
        var servis = new BitkiServisi(repo, () => SabitBugun);
        var eskiSulama = SabitBugun.AddDays(-5);

        var bitki = await servis.YeniBitkiOlusturAsync(new Bitki
        {
            Ad = "Fesleğen",
            Tur = "Ocimum",
            Konum = "Mutfak",
            SulamaAraligiGun = 3,
            SonSulamaTarihi = eskiSulama
        });

        await servis.BakimKaydiEkleAsync(bitki.Id, BakimTipi.Gubreleme, SabitBugun, "Sıvı gübre");
        var detay = await servis.DetayGetirAsync(bitki.Id);

        Assert.NotNull(detay);
        Assert.Equal(eskiSulama, detay!.SonSulamaTarihi);
        Assert.Contains(detay.BakimGecmisi, k => k.Tip == BakimTipi.Gubreleme);
    }

    [Fact]
    public async Task OzetIstatistikVeSiralama_DogruCalisir()
    {
        var repo = new BellekBitkiRepository();
        var servis = new BitkiServisi(repo, () => SabitBugun);

        await servis.YeniBitkiOlusturAsync(new Bitki
        {
            Ad = "Saglikli Bitki",
            Tur = "Tur A",
            Konum = "Salon",
            SulamaAraligiGun = 7,
            SonSulamaTarihi = SabitBugun.AddDays(-1)
        });
        await servis.YeniBitkiOlusturAsync(new Bitki
        {
            Ad = "Geciken Bitki",
            Tur = "Tur B",
            Konum = "Balkon",
            SulamaAraligiGun = 4,
            SonSulamaTarihi = SabitBugun.AddDays(-6)
        });
        await servis.YeniBitkiOlusturAsync(new Bitki
        {
            Ad = "Bugunku Bitki",
            Tur = "Tur C",
            Konum = "Salon",
            SulamaAraligiGun = 3,
            SonSulamaTarihi = SabitBugun.AddDays(-3)
        });

        var ozet = await servis.OzetIstatistikGetirAsync();
        var liste = await servis.ListeleAsync();

        Assert.Equal(3, ozet.ToplamBitki);
        Assert.Equal(1, ozet.GecikenSayisi);
        Assert.Equal(1, ozet.BugunSulanacakSayisi);
        Assert.Equal(1, ozet.SaglikliSayisi);
        Assert.Equal("Geciken Bitki", liste.First().Ad);
    }
}
