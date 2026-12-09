using System.Security.Claims;
using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Models;
using KafeteryaSiparis.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace KafeteryaSiparis.Api.Controllers;

/// <summary>Oturum bilgisi ve <see cref="Sonuc{T}"/> -> HTTP durum kodu eşlemesi.</summary>
[ApiController]
[Produces("application/json")]
public abstract class TemelController : ControllerBase
{
    protected int KullaniciId => int.Parse(User.FindFirstValue("sub")!);

    protected int? OgrenciId =>
        int.TryParse(User.FindFirstValue(TokenServisi.OgrenciIdClaim), out var id) ? id : null;

    protected bool YoneticiMi => User.IsInRole(Roller.Yonetici);

    protected ActionResult Hata<T>(Sonuc<T> sonuc)
    {
        var (kod, baslik) = sonuc.Hata switch
        {
            HataTuru.Gecersiz => (400, "Geçersiz istek"),
            HataTuru.KimlikDogrulanamadi => (401, "Kimlik doğrulanamadı"),
            HataTuru.Yasak => (403, "Erişim engellendi"),
            HataTuru.Bulunamadi => (404, "Bulunamadı"),
            HataTuru.Cakisma => (409, "Çakışma"),
            _ => (500, "Beklenmeyen hata")
        };
        return Problem(sonuc.Mesaj, statusCode: kod, title: baslik);
    }

    /// <summary>200 + veri ya da hata.</summary>
    protected ActionResult<T> Yanit<T>(Sonuc<T> sonuc) => sonuc.Basarili ? Ok(sonuc.Veri) : Hata(sonuc);

    /// <summary>204 ya da hata.</summary>
    protected IActionResult BosYanit<T>(Sonuc<T> sonuc) => sonuc.Basarili ? NoContent() : Hata(sonuc);
}
