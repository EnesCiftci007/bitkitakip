namespace BitkiTakip.Models;

public enum BitkiKategorisi
{
    IcMekan,
    Sukulent,
    Cicekli,
    Aromatik,
    Sebze,
    Diger
}

public enum IsikIhtiyaci
{
    Dusuk,
    Orta,
    Yuksek,
    DogrudanGunes
}

public enum BakimTipi
{
    Sulama,
    Gubreleme,
    Budama,
    SaksiDegisimi,
    Ilaclama
}

public enum SulamaDurumu
{
    Gecikti,
    Bugun,
    Yaklasan,
    Iyi
}

public static class EnumEtiketleri
{
    public static string Etiket(this BitkiKategorisi kategori) => kategori switch
    {
        BitkiKategorisi.IcMekan => "İç Mekan",
        BitkiKategorisi.Sukulent => "Sukulent / Kaktüs",
        BitkiKategorisi.Cicekli => "Çiçekli",
        BitkiKategorisi.Aromatik => "Aromatik / Baharat",
        BitkiKategorisi.Sebze => "Sebze / Meyve",
        _ => "Diğer"
    };

    public static string Etiket(this IsikIhtiyaci isik) => isik switch
    {
        IsikIhtiyaci.Dusuk => "Düşük Işık",
        IsikIhtiyaci.Orta => "Dolaylı / Orta Işık",
        IsikIhtiyaci.Yuksek => "Bol Aydınlık",
        IsikIhtiyaci.DogrudanGunes => "Doğrudan Güneş",
        _ => "Orta"
    };

    public static string Etiket(this BakimTipi tip) => tip switch
    {
        BakimTipi.Sulama => "Sulama",
        BakimTipi.Gubreleme => "Gübreleme",
        BakimTipi.Budama => "Budama",
        BakimTipi.SaksiDegisimi => "Saksı Değişimi",
        BakimTipi.Ilaclama => "İlaçlama",
        _ => "Bakım"
    };

    public static string Etiket(this SulamaDurumu durum) => durum switch
    {
        SulamaDurumu.Gecikti => "Sulama Gecikti",
        SulamaDurumu.Bugun => "Bugün Sulanmalı",
        SulamaDurumu.Yaklasan => "Yarın Sulanacak",
        SulamaDurumu.Iyi => "Sağlıklı",
        _ => "Bilinmiyor"
    };
}
