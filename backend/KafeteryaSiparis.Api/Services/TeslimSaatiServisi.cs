using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Data;
using KafeteryaSiparis.Api.Dtos;
using KafeteryaSiparis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KafeteryaSiparis.Api.Services;

public class TeslimSaatiServisi(AppDbContext db, KafeteryaTakvimi takvim)
{
    private static TeslimSaatiYaniti Cevir(TeslimSaati t) => new(t.Id, t.Baslangic, t.Bitis, t.Kapasite, t.Aktif);

    public async Task<IReadOnlyList<TeslimSaatiYaniti>> ListeleAsync() =>
        await db.TeslimSaatleri.AsNoTracking().OrderBy(t => t.Baslangic)
            .Select(t => new TeslimSaatiYaniti(t.Id, t.Baslangic, t.Bitis, t.Kapasite, t.Aktif)).ToListAsync();

    /// <summary>Verilen gün için açık teslim saatlerini kalan kapasiteyle listeler.</summary>
    public async Task<IReadOnlyList<TeslimSaatiUygunlugu>> UygunlukAsync(DateOnly tarih)
    {
        var gunEngeli = takvim.GunEngeli(tarih);
        var saatler = await db.TeslimSaatleri.AsNoTracking().Where(t => t.Aktif).OrderBy(t => t.Baslangic)
            .Select(t => new
            {
                Saat = t,
                Dolu = t.Siparisler.Count(s => s.TeslimTarihi == tarih && s.Durum != SiparisDurumu.IptalEdildi)
            }).ToListAsync();

        return saatler.Select(x =>
        {
            var kalan = Math.Max(0, x.Saat.Kapasite - x.Dolu);
            var engel = gunEngeli
                        ?? (takvim.SureDolduMu(tarih, x.Saat.Baslangic) ? "Sipariş süresi doldu." : null)
                        ?? (kalan == 0 ? "Bu saat doldu." : null);
            return new TeslimSaatiUygunlugu(x.Saat.Id, x.Saat.Baslangic, x.Saat.Bitis, x.Saat.Kapasite, kalan, engel);
        }).ToList();
    }

    public async Task<Sonuc<TeslimSaatiYaniti>> GetirAsync(int id)
    {
        var saat = await db.TeslimSaatleri.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        if (saat is null) return SaatYok;
        return Cevir(saat);
    }

    public async Task<Sonuc<TeslimSaatiYaniti>> EkleAsync(TeslimSaatiIstegi istek)
    {
        if (await CakisiyorMuAsync(istek, haricId: null)) return AralikCakismasi;

        var saat = new TeslimSaati
        {
            Baslangic = istek.Baslangic!.Value, Bitis = istek.Bitis!.Value,
            Kapasite = istek.Kapasite!.Value, Aktif = istek.Aktif
        };
        db.TeslimSaatleri.Add(saat);
        await db.SaveChangesAsync();
        return Cevir(saat);
    }

    public async Task<Sonuc<Bos>> GuncelleAsync(int id, TeslimSaatiIstegi istek)
    {
        var saat = await db.TeslimSaatleri.FindAsync(id);
        if (saat is null) return SaatYok;
        if (await CakisiyorMuAsync(istek, id)) return AralikCakismasi;

        var aralikDegisti = saat.Baslangic != istek.Baslangic || saat.Bitis != istek.Bitis;
        if (aralikDegisti && await db.Siparisler.AnyAsync(s => s.TeslimSaatiId == id && s.TeslimTarihi >= takvim.Bugun
                && s.Durum != SiparisDurumu.IptalEdildi && s.Durum != SiparisDurumu.TeslimEdildi))
            return Hatalar.Cakisma("Bu saat için bekleyen siparişler var; aralığı değiştirilemez. Kapasiteyi değiştirebilir veya saati kapatabilirsiniz.");

        saat.Baslangic = istek.Baslangic!.Value;
        saat.Bitis = istek.Bitis!.Value;
        saat.Kapasite = istek.Kapasite!.Value;
        saat.Aktif = istek.Aktif;
        await db.SaveChangesAsync();
        return new Bos();
    }

    public async Task<Sonuc<Bos>> SilAsync(int id)
    {
        var saat = await db.TeslimSaatleri.FindAsync(id);
        if (saat is null) return SaatYok;
        if (await db.Siparisler.AnyAsync(s => s.TeslimSaatiId == id))
            return Hatalar.Cakisma("Bu saate verilmiş siparişler olduğu için silinemez. Bunun yerine saati kapatın.");

        db.TeslimSaatleri.Remove(saat);
        await db.SaveChangesAsync();
        return new Bos();
    }

    private static HataSonucu SaatYok => Hatalar.Bulunamadi("Teslim saati bulunamadı.");
    private static HataSonucu AralikCakismasi => Hatalar.Cakisma("Bu aralık başka bir teslim saatiyle çakışıyor.");

    private Task<bool> CakisiyorMuAsync(TeslimSaatiIstegi istek, int? haricId)
    {
        TimeOnly baslangic = istek.Baslangic!.Value, bitis = istek.Bitis!.Value;
        return db.TeslimSaatleri.AnyAsync(t => t.Id != haricId && t.Baslangic < bitis && baslangic < t.Bitis);
    }
}
