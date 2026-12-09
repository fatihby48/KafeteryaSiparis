using KafeteryaSiparis.Api.Dtos;
using KafeteryaSiparis.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KafeteryaSiparis.Api.Controllers;

[Route("api/auth")]
public class AuthController(AuthServisi servis) : TemelController
{
    /// <summary>Yeni öğrenci hesabı açar ve oturum başlatır (201).</summary>
    [HttpPost("kayit")]
    public async Task<ActionResult<OturumYaniti>> KayitOl(KayitIstegi istek)
    {
        var sonuc = await servis.KayitOlAsync(istek);
        return sonuc.Basarili ? CreatedAtAction(nameof(Ben), null, sonuc.Veri) : Hata(sonuc);
    }

    /// <summary>E-posta ve şifreyle giriş. Hatalı bilgide 401.</summary>
    [HttpPost("giris")]
    public async Task<ActionResult<OturumYaniti>> GirisYap(GirisIstegi istek) =>
        Yanit(await servis.GirisYapAsync(istek));

    /// <summary>Oturumdaki kullanıcının bilgileri.</summary>
    [HttpGet("ben")]
    [Authorize]
    public async Task<ActionResult<KullaniciBilgisi>> Ben() => Yanit(await servis.BilgiAsync(KullaniciId));
}
