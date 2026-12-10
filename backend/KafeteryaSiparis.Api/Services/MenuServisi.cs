using System.Linq.Expressions;
using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Data;
using KafeteryaSiparis.Api.Dtos;
using KafeteryaSiparis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KafeteryaSiparis.Api.Services;

public class MenuServisi(AppDbContext db)
{
    private static readonly Expression<Func<MenuUrunu, MenuUrunuYaniti>> YanitaCevir = u => new MenuUrunuYaniti(
        u.Id, u.Ad, u.Aciklama, u.Kategori, u.Fiyat, u.Kalori, u.Vejetaryen, u.Alerjenler, u.Satista);

    private static readonly Func<MenuUrunu, MenuUrunuYaniti> Cevir = YanitaCevir.Compile();

    public async Task<SayfaliSonuc<MenuUrunuYaniti>> ListeleAsync(MenuFiltresi filtre)
    {
        var sorgu = db.MenuUrunleri.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filtre.Ara))
        {
            var aranan = AramaMetni.Olustur(filtre.Ara);
            sorgu = sorgu.Where(u => u.AramaMetni.Contains(aranan));
        }
        if (filtre.Kategori is { } kategori) sorgu = sorgu.Where(u => u.Kategori == kategori);
        if (filtre.Vejetaryen is { } vejetaryen) sorgu = sorgu.Where(u => u.Vejetaryen == vejetaryen);
        if (filtre.Satista is { } satista) sorgu = sorgu.Where(u => u.Satista == satista);
        if (filtre.EnCokFiyat is { } enCok) sorgu = sorgu.Where(u => u.Fiyat <= enCok);

        var sirali = filtre.Sirala switch
        {
            MenuSiralamasi.FiyatArtan => sorgu.OrderBy(u => u.Fiyat),
            MenuSiralamasi.FiyatAzalan => sorgu.OrderByDescending(u => u.Fiyat),
            MenuSiralamasi.KaloriArtan => sorgu.OrderBy(u => u.Kalori),
            // Kategori metin olarak saklandığından öğün sırası burada açıkça verilir.
            _ => sorgu.OrderBy(u =>
                u.Kategori == MenuKategorisi.Corba ? 0 :
                u.Kategori == MenuKategorisi.AnaYemek ? 1 :
                u.Kategori == MenuKategorisi.YanUrun ? 2 :
                u.Kategori == MenuKategorisi.Salata ? 3 :
                u.Kategori == MenuKategorisi.Tatli ? 4 : 5)
        };
        return await sirali.ThenBy(u => u.AramaMetni).ThenBy(u => u.Id).Select(YanitaCevir).SayfalaAsync(filtre);
    }

    public async Task<Sonuc<MenuUrunuYaniti>> GetirAsync(int id)
    {
        var urun = await db.MenuUrunleri.AsNoTracking().Where(u => u.Id == id).Select(YanitaCevir).FirstOrDefaultAsync();
        if (urun is null) return UrunYok;
        return urun;
    }

    public async Task<Sonuc<MenuUrunuYaniti>> EkleAsync(MenuUrunuIstegi istek)
    {
        if (await AdKullanimdaAsync(istek.Ad, haricId: null)) return AdCakismasi;

        var urun = new MenuUrunu { Ad = "" };
        Aktar(istek, urun);
        db.MenuUrunleri.Add(urun);
        await db.SaveChangesAsync();
        return Cevir(urun);
    }

    public async Task<Sonuc<Bos>> GuncelleAsync(int id, MenuUrunuIstegi istek)
    {
        var urun = await db.MenuUrunleri.FindAsync(id);
        if (urun is null) return UrunYok;
        if (await AdKullanimdaAsync(istek.Ad, id)) return AdCakismasi;

        Aktar(istek, urun);
        await db.SaveChangesAsync();
        return new Bos();
    }

    public async Task<Sonuc<MenuUrunuYaniti>> SatisDurumuAsync(int id, bool satista)
    {
        var urun = await db.MenuUrunleri.FindAsync(id);
        if (urun is null) return UrunYok;
        urun.Satista = satista;
        await db.SaveChangesAsync();
        return Cevir(urun);
    }

    public async Task<Sonuc<Bos>> SilAsync(int id)
    {
        var urun = await db.MenuUrunleri.FindAsync(id);
        if (urun is null) return UrunYok;
        if (await db.SiparisKalemleri.AnyAsync(k => k.MenuUrunuId == id))
            return Hatalar.Cakisma("Bu ürün geçmiş siparişlerde yer aldığı için silinemez. Bunun yerine satıştan kaldırın.");

        db.MenuUrunleri.Remove(urun);
        await db.SaveChangesAsync();
        return new Bos();
    }

    private static HataSonucu UrunYok => Hatalar.Bulunamadi("Menüde böyle bir ürün yok.");
    private static HataSonucu AdCakismasi => Hatalar.Cakisma("Menüde aynı adlı bir ürün var.");

    private Task<bool> AdKullanimdaAsync(string ad, int? haricId)
    {
        ad = ad.Trim();
        return db.MenuUrunleri.AnyAsync(u => u.Ad == ad && u.Id != haricId);
    }

    private static void Aktar(MenuUrunuIstegi istek, MenuUrunu urun)
    {
        urun.Ad = istek.Ad.Trim();
        urun.Aciklama = BosIseNull(istek.Aciklama);
        urun.Kategori = istek.Kategori!.Value;
        urun.Fiyat = decimal.Round(istek.Fiyat!.Value, 2);
        urun.Kalori = istek.Kalori!.Value;
        urun.Vejetaryen = istek.Vejetaryen;
        urun.Alerjenler = BosIseNull(istek.Alerjenler);
        urun.Satista = istek.Satista;
        urun.AramaMetni = AramaMetni.Olustur(urun.Ad, urun.Aciklama);
    }

    private static string? BosIseNull(string? metin) => string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();
}
