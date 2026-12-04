using BitkiTakip.Models;

namespace BitkiTakip.Repositories;

public interface IBitkiRepository
{
    Task<List<Bitki>> TumunuGetirAsync();
    Task<Bitki?> IdIleGetirAsync(Guid id);
    Task EkleAsync(Bitki bitki);
    Task GuncelleAsync(Bitki bitki);
    Task<bool> SilAsync(Guid id);
}
