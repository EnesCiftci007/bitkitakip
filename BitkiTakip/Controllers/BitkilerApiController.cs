using BitkiTakip.Models;
using BitkiTakip.Services;
using Microsoft.AspNetCore.Mvc;

namespace BitkiTakip.Controllers;

[ApiController]
[Route("api/bitkiler")]
public class BitkilerApiController : ControllerBase
{
    private readonly IBitkiServisi _bitkiServisi;

    public BitkilerApiController(IBitkiServisi bitkiServisi)
    {
        _bitkiServisi = bitkiServisi;
    }

    [HttpGet]
    public async Task<IActionResult> Listele([FromQuery] string? arama, [FromQuery] string? konum, [FromQuery] SulamaDurumu? durum)
    {
        var bugun = DateTime.Today;
        var bitkiler = await _bitkiServisi.ListeleAsync(arama, konum, durum);
        var ozet = await _bitkiServisi.OzetIstatistikGetirAsync();
        var konumlar = await _bitkiServisi.KonumlariGetirAsync();

        var liste = bitkiler.Select(b => BitkiDtoOlustur(b, bugun));
        return Ok(new { ozet, konumlar, bitkiler = liste });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Detay(Guid id)
    {
        var bitki = await _bitkiServisi.DetayGetirAsync(id);
        if (bitki is null) return NotFound(new { mesaj = "Bitki bulunamadı." });

        return Ok(BitkiDtoOlustur(bitki, DateTime.Today));
    }

    [HttpPost]
    public async Task<IActionResult> Ekle([FromBody] Bitki bitki)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var olusturulan = await _bitkiServisi.YeniBitkiOlusturAsync(bitki);
        return CreatedAtAction(nameof(Detay), new { id = olusturulan.Id }, BitkiDtoOlustur(olusturulan, DateTime.Today));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Guncelle(Guid id, [FromBody] Bitki bitki)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        bitki.Id = id;
        var basarili = await _bitkiServisi.BitkiGuncelleAsync(bitki);
        if (!basarili) return NotFound(new { mesaj = "Bitki bulunamadı." });

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Sil(Guid id)
    {
        var silindi = await _bitkiServisi.BitkiSilAsync(id);
        if (!silindi) return NotFound(new { mesaj = "Bitki bulunamadı." });

        return NoContent();
    }

    [HttpPost("{id:guid}/sula")]
    public async Task<IActionResult> Sula(Guid id)
    {
        var basarili = await _bitkiServisi.SulamaYapAsync(id);
        if (!basarili) return NotFound(new { mesaj = "Bitki bulunamadı." });

        return Ok(new { mesaj = "Sulama kaydedildi." });
    }

    [HttpPost("{id:guid}/bakim")]
    public async Task<IActionResult> BakimEkle(Guid id, [FromBody] BakimIstek istek)
    {
        var basarili = await _bitkiServisi.BakimKaydiEkleAsync(id, istek.Tip, istek.Tarih, istek.Aciklama);
        if (!basarili) return NotFound(new { mesaj = "Bitki bulunamadı." });

        return Ok(new { mesaj = "Bakım kaydı eklendi." });
    }

    private static object BitkiDtoOlustur(Bitki b, DateTime bugun) => new
    {
        b.Id,
        b.Ad,
        b.Tur,
        b.Kategori,
        KategoriEtiket = b.Kategori.Etiket(),
        b.Konum,
        b.SulamaAraligiGun,
        b.IsikIhtiyaci,
        IsikEtiket = b.IsikIhtiyaci.Etiket(),
        SonSulamaTarihi = b.SonSulamaTarihi.ToString("yyyy-MM-dd"),
        SonrakiSulamaTarihi = b.SonrakiSulamaTarihi.ToString("yyyy-MM-dd"),
        KalanGun = b.KalanGun(bugun),
        Durum = b.DurumHesapla(bugun).ToString(),
        DurumEtiket = b.DurumHesapla(bugun).Etiket(),
        b.Notlar,
        BakimGecmisi = b.BakimGecmisi.Select(k => new
        {
            k.Id,
            Tip = k.Tip.ToString(),
            TipEtiket = k.Tip.Etiket(),
            Tarih = k.Tarih.ToString("yyyy-MM-dd"),
            k.Aciklama
        })
    };
}

public class BakimIstek
{
    public BakimTipi Tip { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Today;
    public string? Aciklama { get; set; }
}
