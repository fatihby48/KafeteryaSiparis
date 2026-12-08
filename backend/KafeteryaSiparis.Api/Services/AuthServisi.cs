using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Data;
using KafeteryaSiparis.Api.Dtos;
using KafeteryaSiparis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KafeteryaSiparis.Api.Services;

public class AuthServisi(AppDbContext db, TokenServisi token)
{
    private const int BcryptMaliyeti = 11;

    // Kayıtlı olmayan e-postada da bcrypt çalıştırılır; yanıt süresi hesabın varlığını ele vermez.
    private static readonly string SahteHash = SifreHashle(Guid.NewGuid().ToString());

    public static string SifreHashle(string sifre) => BCrypt.Net.BCrypt.HashPassword(sifre, BcryptMaliyeti);

    private static string Sadelestir(string eposta) => eposta.Trim().ToLowerInvariant();

    public async Task<Sonuc<OturumYaniti>> KayitOlAsync(KayitIstegi istek)
    {
        var eposta = Sadelestir(istek.Eposta);
        if (await db.Kullanicilar.AnyAsync(k => k.Eposta == eposta))
            return Hatalar.Cakisma("Bu e-posta adresiyle açılmış bir hesap var.");
        if (await db.Ogrenciler.AnyAsync(o => o.OgrenciNo == istek.OgrenciNo))
            return Hatalar.Cakisma("Bu öğrenci numarasıyla açılmış bir hesap var.");

        var kullanici = new Kullanici
        {
            Eposta = eposta,
            SifreHash = SifreHashle(istek.Sifre),
            Rol = Roller.Ogrenci,
            Olusturulma = DateTime.UtcNow,
            Ogrenci = new Ogrenci
            {
                OgrenciNo = istek.OgrenciNo,
                Ad = istek.Ad.Trim(),
                Soyad = istek.Soyad.Trim(),
                Bolum = istek.Bolum.Trim(),
                AramaMetni = AramaMetni.Olustur(istek.Ad.Trim(), istek.Soyad.Trim(), istek.OgrenciNo)
            }
        };
        db.Kullanicilar.Add(kullanici);
        await db.SaveChangesAsync();
        return token.Olustur(kullanici);
    }

    public async Task<Sonuc<OturumYaniti>> GirisYapAsync(GirisIstegi istek)
    {
        var eposta = Sadelestir(istek.Eposta);
        var kullanici = await db.Kullanicilar.AsNoTracking().Include(k => k.Ogrenci)
            .FirstOrDefaultAsync(k => k.Eposta == eposta);

        var sifreDogru = BCrypt.Net.BCrypt.Verify(istek.Sifre, kullanici?.SifreHash ?? SahteHash);
        if (kullanici is null || !sifreDogru)
            return Hatalar.KimlikDogrulanamadi("E-posta veya şifre hatalı.");

        return token.Olustur(kullanici);
    }

    public async Task<Sonuc<KullaniciBilgisi>> BilgiAsync(int kullaniciId)
    {
        var kullanici = await db.Kullanicilar.AsNoTracking().Include(k => k.Ogrenci)
            .FirstOrDefaultAsync(k => k.Id == kullaniciId);
        if (kullanici is null) return Hatalar.Bulunamadi("Kullanıcı bulunamadı.");
        return TokenServisi.Bilgi(kullanici);
    }
}
