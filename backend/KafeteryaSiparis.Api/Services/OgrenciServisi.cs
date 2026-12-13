using System.Linq.Expressions;
using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Data;
using KafeteryaSiparis.Api.Dtos;
using KafeteryaSiparis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KafeteryaSiparis.Api.Services;

public class OgrenciServisi(AppDbContext db)
{
    private static readonly Expression<Func<Ogrenci, OgrenciYaniti>> YanitaCevir = o => new OgrenciYaniti(
        o.Id, o.OgrenciNo, o.Ad, o.Soyad, o.Bolum, o.Kullanici.Eposta, o.Siparisler.Count);

    public Task<SayfaliSonuc<OgrenciYaniti>> ListeleAsync(SayfaIstegi istek)
    {
        var sorgu = db.Ogrenciler.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(istek.Ara))
        {
            var aranan = AramaMetni.Olustur(istek.Ara);
            sorgu = sorgu.Where(o => o.AramaMetni.Contains(aranan));
        }
        return sorgu.OrderBy(o => o.AramaMetni).ThenBy(o => o.Id).Select(YanitaCevir).SayfalaAsync(istek);
    }

    public async Task<Sonuc<OgrenciYaniti>> GetirAsync(int id)
    {
        var ogrenci = await db.Ogrenciler.AsNoTracking().Where(o => o.Id == id).Select(YanitaCevir).FirstOrDefaultAsync();
        if (ogrenci is null) return Hatalar.Bulunamadi("Öğrenci bulunamadı.");
        return ogrenci;
    }

    public async Task<Sonuc<Bos>> GuncelleAsync(int id, OgrenciGuncellemeIstegi istek)
    {
        var ogrenci = await db.Ogrenciler.FindAsync(id);
        if (ogrenci is null) return Hatalar.Bulunamadi("Öğrenci bulunamadı.");

        ogrenci.Ad = istek.Ad.Trim();
        ogrenci.Soyad = istek.Soyad.Trim();
        ogrenci.Bolum = istek.Bolum.Trim();
        ogrenci.AramaMetni = AramaMetni.Olustur(ogrenci.Ad, ogrenci.Soyad, ogrenci.OgrenciNo);
        await db.SaveChangesAsync();
        return new Bos();
    }
}
