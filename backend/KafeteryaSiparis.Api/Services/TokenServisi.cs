using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using KafeteryaSiparis.Api.Dtos;
using KafeteryaSiparis.Api.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace KafeteryaSiparis.Api.Services;

public class JwtAyarlari
{
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public string Key { get; set; } = "";
    public int SureDakika { get; set; } = 120;
}

public class TokenServisi(IOptions<JwtAyarlari> ayarlar)
{
    public const string RolClaim = "rol";
    public const string OgrenciIdClaim = "ogrenci_id";
    private readonly JwtAyarlari _ayarlar = ayarlar.Value;

    public OturumYaniti Olustur(Kullanici kullanici)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, kullanici.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(RolClaim, kullanici.Rol)
        };
        if (kullanici.Ogrenci is not null)
            claims.Add(new Claim(OgrenciIdClaim, kullanici.Ogrenci.Id.ToString()));

        var bitis = DateTime.UtcNow.AddMinutes(_ayarlar.SureDakika);
        var anahtar = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_ayarlar.Key));
        var token = new JwtSecurityToken(
            _ayarlar.Issuer, _ayarlar.Audience, claims, expires: bitis,
            signingCredentials: new SigningCredentials(anahtar, SecurityAlgorithms.HmacSha256));

        return new OturumYaniti(new JwtSecurityTokenHandler().WriteToken(token), bitis, Bilgi(kullanici));
    }

    public static KullaniciBilgisi Bilgi(Kullanici k) =>
        new(k.Id, k.Eposta, k.Rol, k.Ogrenci?.Id, k.Ogrenci?.AdSoyad ?? "Yönetici");
}
