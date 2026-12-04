using System.ComponentModel.DataAnnotations;

namespace BitkiTakip.Models;

public class BakimKaydi
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public BakimTipi Tip { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;

    [MaxLength(250)]
    public string? Aciklama { get; set; }
}
