using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Models;
using KafeteryaSiparis.Api.Services;
using Microsoft.EntityFrameworkCore;
using static KafeteryaSiparis.Api.Models.MenuKategorisi;

namespace KafeteryaSiparis.Api.Data;

/// <summary>
/// Açılışta bekleyen migration'ları uygular; yönetici hesabını ve boş veritabanı için
/// örnek menüyle teslim saatlerini oluşturur. Yönetici bilgileri .env dosyasından gelir.
/// </summary>
public static class VeriTohumu
{
    public static async Task UygulaAsync(WebApplication app)
    {
        using var kapsam = app.Services.CreateScope();
        var db = kapsam.ServiceProvider.GetRequiredService<AppDbContext>();

        if (db.Database.IsRelational()) await db.Database.MigrateAsync();
        else await db.Database.EnsureCreatedAsync(); // testlerdeki bellek içi veritabanı

        await YoneticiOlusturAsync(db, app.Configuration, app.Logger);
        if (!await db.MenuUrunleri.AnyAsync()) db.MenuUrunleri.AddRange(OrnekMenu());
        if (!await db.TeslimSaatleri.AnyAsync()) db.TeslimSaatleri.AddRange(OrnekSaatler());
        await db.SaveChangesAsync();
    }

    private static async Task YoneticiOlusturAsync(AppDbContext db, IConfiguration ayarlar, ILogger gunluk)
    {
        var eposta = ayarlar["Seed:YoneticiEposta"]?.Trim().ToLowerInvariant();
        var sifre = ayarlar["Seed:YoneticiSifre"];
        if (string.IsNullOrWhiteSpace(eposta) || string.IsNullOrWhiteSpace(sifre))
        {
            gunluk.LogWarning("Seed:YoneticiEposta / Seed:YoneticiSifre tanımlı değil; yönetici hesabı oluşturulmadı.");
            return;
        }
        if (await db.Kullanicilar.AnyAsync(k => k.Eposta == eposta)) return;

        db.Kullanicilar.Add(new Kullanici
        {
            Eposta = eposta, SifreHash = AuthServisi.SifreHashle(sifre),
            Rol = Roller.Yonetici, Olusturulma = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
    }

    /// <summary>11.30-14.00 arası, 15 dakikalık on teslim aralığı.</summary>
    private static IEnumerable<TeslimSaati> OrnekSaatler() =>
        Enumerable.Range(0, 10).Select(i => new TeslimSaati
        {
            Baslangic = new TimeOnly(11, 30).AddMinutes(15 * i),
            Bitis = new TimeOnly(11, 45).AddMinutes(15 * i),
            Kapasite = 20
        });

    private static IEnumerable<MenuUrunu> OrnekMenu() =>
    [
        Urun("Mercimek çorbası", Corba, 35, 180, true, "Süzme kırmızı mercimek, tereyağlı pul biber ve limonla.", "Süt"),
        Urun("Ezogelin çorbası", Corba, 35, 190, true, "Bulgur, pirinç ve kırmızı mercimek; kuru naneli.", "Gluten"),
        Urun("Yayla çorbası", Corba, 38, 170, true, "Yoğurtlu pirinç çorbası, naneli tereyağıyla.", "Süt, yumurta, gluten"),
        Urun("Tavuk suyu çorbası", Corba, 42, 160, false, "Didiklenmiş tavuk ve tel şehriye.", "Gluten"),
        Urun("Etli kuru fasulye", AnaYemek, 95, 480, false, "Dana kuşbaşılı, ağır ateşte pişmiş.", null),
        Urun("İzmir köfte", AnaYemek, 110, 560, false, "Fırınlanmış patates ve domates sosuyla.", "Gluten, yumurta"),
        Urun("Tavuk sote", AnaYemek, 100, 430, false, "Biber, domates ve mantarla sotelenmiş tavuk göğsü.", null),
        Urun("Karnıyarık", AnaYemek, 105, 510, false, "Kıymalı patlıcan, fırında.", null),
        Urun("Fırın makarna", AnaYemek, 75, 540, true, "Beşamel soslu, üzeri kaşar peynirli.", "Gluten, süt, yumurta"),
        Urun("Zeytinyağlı barbunya", AnaYemek, 70, 320, true, "Havuç ve patatesle, soğuk servis edilir.", null),
        Urun("Sebzeli nohut yemeği", AnaYemek, 72, 390, true, "Ispanak ve domatesle pişmiş nohut.", null),
        Urun("Tereyağlı pirinç pilavı", YanUrun, 35, 310, true, "Şehriyeli.", "Gluten, süt"),
        Urun("Bulgur pilavı", YanUrun, 32, 270, true, "Domatesli ve biberli.", "Gluten"),
        Urun("Fırın patates", YanUrun, 38, 260, true, "Kekikli elma dilim patates.", null),
        Urun("Cacık", YanUrun, 28, 90, true, "Yoğurt, salatalık ve nane.", "Süt"),
        Urun("Çoban salata", Salata, 35, 110, true, "Domates, salatalık, biber, soğan ve maydanoz.", null),
        Urun("Mevsim salata", Salata, 32, 80, true, "Marul, havuç ve kırmızı lahana.", null),
        Urun("Ton balıklı salata", Salata, 78, 290, false, "Marul, mısır, zeytin ve ton balığı.", "Balık"),
        Urun("Fırın sütlaç", Tatli, 45, 290, true, "Üzeri kızarmış, soğuk servis edilir.", "Süt"),
        Urun("Kemalpaşa tatlısı", Tatli, 42, 340, true, "Şerbetli peynir tatlısı, kaymaksız.", "Gluten, süt, yumurta"),
        Urun("Mevsim meyvesi", Tatli, 25, 95, true, "Günün meyvesinden bir porsiyon.", null),
        Urun("Ayran", Icecek, 18, 75, true, "300 ml.", "Süt"),
        Urun("Limonata", Icecek, 28, 120, true, "Taze sıkılmış, 300 ml.", null),
        Urun("Şalgam suyu", Icecek, 22, 25, true, "Acılı, 300 ml.", null),
        Urun("Su", Icecek, 8, 0, true, "500 ml pet şişe.", null)
    ];

    private static MenuUrunu Urun(string ad, MenuKategorisi kategori, decimal fiyat, int kalori, bool vejetaryen,
        string aciklama, string? alerjenler) => new()
    {
        Ad = ad, Kategori = kategori, Fiyat = fiyat, Kalori = kalori, Vejetaryen = vejetaryen,
        Aciklama = aciklama, Alerjenler = alerjenler, AramaMetni = AramaMetni.Olustur(ad, aciklama)
    };
}
