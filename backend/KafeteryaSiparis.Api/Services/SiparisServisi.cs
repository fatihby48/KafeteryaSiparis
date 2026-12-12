using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Data;
using KafeteryaSiparis.Api.Dtos;
using KafeteryaSiparis.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KafeteryaSiparis.Api.Services;

public class SiparisServisi(AppDbContext db, KafeteryaTakvimi takvim)
{
    /// <summary>Yöneticinin yapabileceği durum geçişleri. Teslim edilen ve iptal edilen siparişler değişmez.</summary>
    private static readonly Dictionary<SiparisDurumu, SiparisDurumu[]> Gecisler = new()
    {
        [SiparisDurumu.Alindi] = [SiparisDurumu.Hazirlaniyor, SiparisDurumu.IptalEdildi],
        [SiparisDurumu.Hazirlaniyor] = [SiparisDurumu.Hazir, SiparisDurumu.IptalEdildi],
        [SiparisDurumu.Hazir] = [SiparisDurumu.TeslimEdildi, SiparisDurumu.IptalEdildi],
        [SiparisDurumu.TeslimEdildi] = [],
        [SiparisDurumu.IptalEdildi] = []
    };

    /// <param name="ogrenciId">Verilirse yalnızca bu öğrencinin siparişleri listelenir.</param>
    public async Task<SayfaliSonuc<SiparisYaniti>> ListeleAsync(SiparisFiltresi filtre, int? ogrenciId)
    {
        var sorgu = DetayliSorgu();
        if (ogrenciId is { } id) sorgu = sorgu.Where(s => s.OgrenciId == id);
        if (filtre.Durum is { } durum) sorgu = sorgu.Where(s => s.Durum == durum);
        if (filtre.Tarih is { } tarih) sorgu = sorgu.Where(s => s.TeslimTarihi == tarih);
        if (filtre.TeslimSaatiId is { } saatId) sorgu = sorgu.Where(s => s.TeslimSaatiId == saatId);
        if (!string.IsNullOrWhiteSpace(filtre.Ara))
        {
            var aranan = AramaMetni.Olustur(filtre.Ara);
            sorgu = sorgu.Where(s => s.Ogrenci.AramaMetni.Contains(aranan));
        }

        var sayfa = await sorgu.OrderByDescending(s => s.TeslimTarihi)
            .ThenBy(s => s.TeslimSaati.Baslangic).ThenBy(s => s.SiraNo).SayfalaAsync(filtre);
        return new SayfaliSonuc<SiparisYaniti>(
            sayfa.Kayitlar.Select(Cevir).ToList(), sayfa.Sayfa, sayfa.SayfaBoyutu, sayfa.ToplamKayit);
    }

    /// <param name="ogrenciId">İsteği yapan öğrenci; yönetici için null.</param>
    public async Task<Sonuc<SiparisYaniti>> GetirAsync(int id, int? ogrenciId)
    {
        var siparis = await DetayliSorgu().FirstOrDefaultAsync(s => s.Id == id);
        if (siparis is null) return SiparisYok;
        if (ogrenciId is not null && siparis.OgrenciId != ogrenciId) return BaskasininSiparisi;
        return Cevir(siparis);
    }

    public async Task<Sonuc<SiparisYaniti>> OlusturAsync(int ogrenciId, SiparisIstegi istek)
    {
        var tarih = istek.TeslimTarihi!.Value;
        if (takvim.GunEngeli(tarih) is { } engel) return Hatalar.Gecersiz(engel);

        var urunIdleri = istek.Kalemler.Select(k => k.MenuUrunuId).ToList();
        var urunler = await db.MenuUrunleri.AsNoTracking()
            .Where(u => urunIdleri.Contains(u.Id)).ToDictionaryAsync(u => u.Id);
        if (urunler.Count != urunIdleri.Count) return Hatalar.Gecersiz("Tepsideki ürünlerden biri artık menüde yok.");
        if (urunler.Values.FirstOrDefault(u => !u.Satista) is { } kapali)
            return Hatalar.Gecersiz($"{kapali.Ad} şu anda satışta değil. Tepsiden çıkarıp yeniden deneyin.");

        await using var islem = await db.Database.BeginTransactionAsync();

        var saat = await KilitleyerekGetirAsync(istek.TeslimSaatiId);
        if (saat is null || !saat.Aktif) return Hatalar.Gecersiz("Seçilen teslim saati kullanılamıyor.");
        if (takvim.SureDolduMu(tarih, saat.Baslangic))
            return Hatalar.Gecersiz("Bu teslim saati için sipariş süresi doldu. Daha geç bir saat seçin.");

        var ayniSaat = db.Siparisler.Where(s => s.TeslimSaatiId == saat.Id && s.TeslimTarihi == tarih);
        if (await ayniSaat.CountAsync(s => s.Durum != SiparisDurumu.IptalEdildi) >= saat.Kapasite)
            return Hatalar.Cakisma("Bu teslim saati doldu. Başka bir saat seçin.");

        var siparis = new Siparis
        {
            OgrenciId = ogrenciId,
            TeslimSaatiId = saat.Id,
            TeslimTarihi = tarih,
            SiraNo = (await ayniSaat.MaxAsync(s => (int?)s.SiraNo) ?? 0) + 1,
            Not = string.IsNullOrWhiteSpace(istek.Not) ? null : istek.Not.Trim(),
            Olusturulma = DateTime.UtcNow,
            // Fiyat istemciden alınmaz, menüden okunur.
            Kalemler = istek.Kalemler.Select(k => new SiparisKalemi
            {
                MenuUrunuId = k.MenuUrunuId, Adet = k.Adet, BirimFiyat = urunler[k.MenuUrunuId].Fiyat
            }).ToList()
        };
        siparis.ToplamTutar = siparis.Kalemler.Sum(k => k.Adet * k.BirimFiyat);

        db.Siparisler.Add(siparis);
        await db.SaveChangesAsync();
        await islem.CommitAsync();
        return await GetirAsync(siparis.Id, ogrenciId);
    }

    public async Task<Sonuc<SiparisYaniti>> DurumDegistirAsync(int id, SiparisDurumu yeni)
    {
        var siparis = await db.Siparisler.FindAsync(id);
        if (siparis is null) return SiparisYok;
        if (!Gecisler[siparis.Durum].Contains(yeni))
            return Hatalar.Gecersiz("Sipariş bu duruma geçirilemez. Sıra: alındı, hazırlanıyor, hazır, teslim edildi.");

        siparis.Durum = yeni;
        await db.SaveChangesAsync();
        return await GetirAsync(id, ogrenciId: null);
    }

    /// <summary>Öğrencinin kendi siparişini iptali; hazırlık başladıktan veya süre dolduktan sonra yapılamaz.</summary>
    public async Task<Sonuc<SiparisYaniti>> IptalEtAsync(int id, int ogrenciId)
    {
        var siparis = await db.Siparisler.Include(s => s.TeslimSaati).FirstOrDefaultAsync(s => s.Id == id);
        if (siparis is null) return SiparisYok;
        if (siparis.OgrenciId != ogrenciId) return BaskasininSiparisi;
        if (!IptalEdilebilirMi(siparis))
            return Hatalar.Gecersiz("Sipariş artık iptal edilemez: hazırlanmaya başladı veya iptal süresi doldu.");

        siparis.Durum = SiparisDurumu.IptalEdildi;
        await db.SaveChangesAsync();
        return await GetirAsync(id, ogrenciId);
    }

    /// <summary>
    /// Satırı FOR UPDATE ile kilitler: aynı saate aynı anda gelen siparişler sırayla işlenir,
    /// böylece kapasite aşılmaz ve sıra numarası tekrar etmez. Değer parametre olarak gönderilir.
    /// </summary>
    private async Task<TeslimSaati?> KilitleyerekGetirAsync(int id)
    {
        if (!db.Database.IsNpgsql()) return await db.TeslimSaatleri.FirstOrDefaultAsync(t => t.Id == id);

        var satirlar = await db.TeslimSaatleri
            .FromSql($"""SELECT * FROM "TeslimSaatleri" WHERE "Id" = {id} FOR UPDATE""").ToListAsync();
        return satirlar.SingleOrDefault();
    }

    private IQueryable<Siparis> DetayliSorgu() => db.Siparisler.AsNoTracking()
        .Include(s => s.Ogrenci).Include(s => s.TeslimSaati)
        .Include(s => s.Kalemler).ThenInclude(k => k.MenuUrunu);

    private bool IptalEdilebilirMi(Siparis s) =>
        s.Durum == SiparisDurumu.Alindi && !takvim.SureDolduMu(s.TeslimTarihi, s.TeslimSaati.Baslangic);

    private SiparisYaniti Cevir(Siparis s) => new(
        s.Id, s.OgrenciId, s.Ogrenci.OgrenciNo, s.Ogrenci.AdSoyad,
        s.TeslimTarihi, s.TeslimSaati.Baslangic, s.TeslimSaati.Bitis, s.SiraNo,
        s.Durum, s.Not, s.ToplamTutar, s.Olusturulma, IptalEdilebilirMi(s),
        s.Kalemler.OrderBy(k => k.MenuUrunu.Kategori).ThenBy(k => k.Id)
            .Select(k => new SiparisKalemiYaniti(k.MenuUrunuId, k.MenuUrunu.Ad, k.MenuUrunu.Kategori, k.Adet, k.BirimFiyat))
            .ToList());

    private static HataSonucu SiparisYok => Hatalar.Bulunamadi("Sipariş bulunamadı.");
    private static HataSonucu BaskasininSiparisi => Hatalar.Yasak("Bu sipariş size ait değil.");
}
