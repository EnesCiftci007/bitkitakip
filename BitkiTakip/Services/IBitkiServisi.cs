using BitkiTakip.Models;

namespace BitkiTakip.Services;

public record OzetIstatistik(
    int ToplamBitki,
    int GecikenSayisi,
    int BugunSulanacakSayisi,
    int SaglikliSayisi
);

public interface IBitkiServisi
{
    Task<List<Bitki>> ListeleAsync(string? arama = null, string? konum = null, SulamaDurumu? durum = null);
    Task<List<string>> KonumlariGetirAsync();
    Task<Bitki?> DetayGetirAsync(Guid id);
    Task<Bitki> YeniBitkiOlusturAsync(Bitki bitki);
    Task<bool> BitkiGuncelleAsync(Bitki guncelBitki);
    Task<bool> BitkiSilAsync(Guid id);
    Task<bool> SulamaYapAsync(Guid id, string? aciklama = null);
    Task<bool> BakimKaydiEkleAsync(Guid id, BakimTipi tip, DateTime tarih, string? aciklama);
    Task<OzetIstatistik> OzetIstatistikGetirAsync();
}
