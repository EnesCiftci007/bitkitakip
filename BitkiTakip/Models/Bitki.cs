using System.ComponentModel.DataAnnotations;

namespace BitkiTakip.Models;

public class Bitki
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "Bitki adı zorunludur.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Bitki adı 2 ile 80 karakter arasında olmalıdır.")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bitki türü zorunludur.")]
    [StringLength(80, ErrorMessage = "Bitki türü en fazla 80 karakter olabilir.")]
    public string Tur { get; set; } = string.Empty;

    public BitkiKategorisi Kategori { get; set; } = BitkiKategorisi.IcMekan;

    [Required(ErrorMessage = "Konum bilgisi zorunludur.")]
    [StringLength(60, ErrorMessage = "Konum en fazla 60 karakter olabilir.")]
    public string Konum { get; set; } = string.Empty;

    [Range(1, 180, ErrorMessage = "Sulama aralığı 1 ile 180 gün arasında olmalıdır.")]
    public int SulamaAraligiGun { get; set; } = 7;

    public IsikIhtiyaci IsikIhtiyaci { get; set; } = IsikIhtiyaci.Orta;

    public DateTime SonSulamaTarihi { get; set; } = DateTime.Today;

    public DateTime EklenmeTarihi { get; set; } = DateTime.Now;

    [StringLength(500, ErrorMessage = "Notlar en fazla 500 karakter olabilir.")]
    public string? Notlar { get; set; }

    public List<BakimKaydi> BakimGecmisi { get; set; } = new();

    public DateTime SonrakiSulamaTarihi => SonSulamaTarihi.Date.AddDays(SulamaAraligiGun);

    public int KalanGun(DateTime referansTarih)
    {
        return (SonrakiSulamaTarihi.Date - referansTarih.Date).Days;
    }

    public SulamaDurumu DurumHesapla(DateTime referansTarih)
    {
        var kalan = KalanGun(referansTarih);

        if (kalan < 0) return SulamaDurumu.Gecikti;
        if (kalan == 0) return SulamaDurumu.Bugun;
        if (kalan == 1) return SulamaDurumu.Yaklasan;
        return SulamaDurumu.Iyi;
    }
}
