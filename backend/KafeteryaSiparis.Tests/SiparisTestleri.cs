using System.Net;
using System.Net.Http.Json;
using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Dtos;
using KafeteryaSiparis.Api.Models;
using static KafeteryaSiparis.Tests.ApiFabrikasi;

namespace KafeteryaSiparis.Tests;

public class SiparisTestleri(ApiFabrikasi fabrika) : IClassFixture<ApiFabrikasi>
{
    private const string Yarin = "2026-06-18";

    private static object Siparis(int saatId, string tarih = Yarin, int urunId = 1, int adet = 2) =>
        new { teslimSaatiId = saatId, teslimTarihi = tarih, kalemler = new[] { new { menuUrunuId = urunId, adet } } };

    private static async Task<SiparisYaniti> OkuAsync(HttpResponseMessage yanit) =>
        (await yanit.Content.ReadFromJsonAsync<SiparisYaniti>(Json))!;

    [Fact]
    public async Task Olustur_TutariMenudenHesaplarVeSonrakiFiyatDegisikligindenEtkilenmez()
    {
        var yonetici = await fabrika.YoneticiAsync();
        var urun = await (await yonetici.PostAsJsonAsync("/api/menu",
                new { ad = "Hünkârbeğendi", kategori = "AnaYemek", fiyat = 120.50m, kalori = 600 }))
            .Content.ReadFromJsonAsync<MenuUrunuYaniti>(Json);
        var ogrenci = await fabrika.OgrenciAsync();

        var yanit = await ogrenci.PostAsJsonAsync("/api/siparisler", Siparis(1, urunId: urun!.Id));
        Assert.Equal(HttpStatusCode.Created, yanit.StatusCode);
        await yonetici.PutAsJsonAsync($"/api/menu/{urun.Id}", new { ad = "Hünkârbeğendi", kategori = "AnaYemek", fiyat = 200, kalori = 600 });

        var siparis = await ogrenci.GetFromJsonAsync<SiparisYaniti>(yanit.Headers.Location, Json);
        Assert.Equal(241m, siparis!.ToplamTutar);
        Assert.Equal(SiparisDurumu.Alindi, siparis.Durum);
        // Siparişte geçen ürün silinemez.
        Assert.Equal(HttpStatusCode.Conflict, (await yonetici.DeleteAsync($"/api/menu/{urun.Id}")).StatusCode);
    }

    [Fact]
    public async Task Olustur_KuralDisiIstekleri400IleReddeder()
    {
        var ogrenci = await fabrika.OgrenciAsync();
        async Task<HttpStatusCode> Dene(object govde) => (await ogrenci.PostAsJsonAsync("/api/siparisler", govde)).StatusCode;

        Assert.Equal(HttpStatusCode.BadRequest, await Dene(Siparis(1, "2026-06-20"))); // cumartesi
        Assert.Equal(HttpStatusCode.BadRequest, await Dene(Siparis(1, "2026-06-16"))); // dün
        Assert.Equal(HttpStatusCode.BadRequest, await Dene(Siparis(9999)));            // olmayan saat
        Assert.Equal(HttpStatusCode.BadRequest, await Dene(Siparis(1, urunId: 9999))); // olmayan ürün
        Assert.Equal(HttpStatusCode.BadRequest, await Dene(Siparis(1, adet: 0)));
        Assert.Equal(HttpStatusCode.BadRequest, await Dene(new { teslimSaatiId = 1, teslimTarihi = Yarin, kalemler = Array.Empty<object>() }));
    }

    [Fact]
    public async Task Olustur_SatistaOlmayanUrunu400IleReddeder()
    {
        var yonetici = await fabrika.YoneticiAsync();
        var ogrenci = await fabrika.OgrenciAsync();
        await yonetici.PatchAsJsonAsync("/api/menu/4/satis", new { satista = false });

        Assert.Equal(HttpStatusCode.BadRequest,
            (await ogrenci.PostAsJsonAsync("/api/siparisler", Siparis(1, urunId: 4))).StatusCode);
    }

    [Fact]
    public async Task Kapasite_DolanSaat409Doner_IptalYerAcarVeSiraNoTekrarEtmez()
    {
        var saat = await fabrika.SaatEkleAsync("15:00", "15:15", kapasite: 1);
        var ece = await fabrika.OgrenciAsync("Ece");
        var mert = await fabrika.OgrenciAsync("Mert");

        var ilk = await OkuAsync(await ece.PostAsJsonAsync("/api/siparisler", Siparis(saat.Id)));
        Assert.Equal(HttpStatusCode.Conflict, (await mert.PostAsJsonAsync("/api/siparisler", Siparis(saat.Id))).StatusCode);
        var uygunluk = await mert.GetFromJsonAsync<List<TeslimSaatiUygunlugu>>($"/api/teslim-saatleri/uygunluk/{Yarin}", Json);
        Assert.Equal((0, "Bu saat doldu."), (uygunluk!.Single(u => u.Id == saat.Id).Kalan, uygunluk!.Single(u => u.Id == saat.Id).Engel));

        Assert.Equal(HttpStatusCode.OK, (await ece.PatchAsync($"/api/siparisler/{ilk.Id}/iptal", null)).StatusCode);
        var ikinci = await OkuAsync(await mert.PostAsJsonAsync("/api/siparisler", Siparis(saat.Id)));
        Assert.Equal((1, 2), (ilk.SiraNo, ikinci.SiraNo));
    }

    [Fact]
    public async Task Yetki_OgrenciBaskasininSiparisineErisemez_YoneticiSiparisVeremez()
    {
        var ece = await fabrika.OgrenciAsync("Ece");
        var mert = await fabrika.OgrenciAsync("Mert");
        var yonetici = await fabrika.YoneticiAsync();
        var siparis = await OkuAsync(await ece.PostAsJsonAsync("/api/siparisler", Siparis(2)));
        var yol = $"/api/siparisler/{siparis.Id}";

        Assert.Equal(HttpStatusCode.Unauthorized, (await fabrika.CreateClient().GetAsync(yol)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await mert.GetAsync(yol)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await mert.PatchAsync($"{yol}/iptal", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await ece.PatchAsJsonAsync($"{yol}/durum", new { durum = "Hazir" })).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await yonetici.PostAsJsonAsync("/api/siparisler", Siparis(2))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await ece.GetAsync("/api/siparisler/999999")).StatusCode);

        var mertinListesi = await mert.GetFromJsonAsync<SayfaliSonuc<SiparisYaniti>>("/api/siparisler", Json);
        Assert.Empty(mertinListesi!.Kayitlar);
    }

    [Fact]
    public async Task Durum_SiraylaIlerlerVeHazirlikBaslayincaOgrenciIptalEdemez()
    {
        var ogrenci = await fabrika.OgrenciAsync();
        var yonetici = await fabrika.YoneticiAsync();
        var siparis = await OkuAsync(await ogrenci.PostAsJsonAsync("/api/siparisler", Siparis(3)));
        async Task<HttpStatusCode> Gecir(string durum) =>
            (await yonetici.PatchAsJsonAsync($"/api/siparisler/{siparis.Id}/durum", new { durum })).StatusCode;

        Assert.Equal(HttpStatusCode.BadRequest, await Gecir("TeslimEdildi"));
        Assert.Equal(HttpStatusCode.OK, await Gecir("Hazirlaniyor"));
        Assert.Equal(HttpStatusCode.BadRequest, (await ogrenci.PatchAsync($"/api/siparisler/{siparis.Id}/iptal", null)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, await Gecir("Hazir"));
        Assert.Equal(HttpStatusCode.OK, await Gecir("TeslimEdildi"));
        Assert.Equal(HttpStatusCode.BadRequest, await Gecir("IptalEdildi"));
    }

    [Fact]
    public async Task TeslimSaati_CakisanAralik409_SiparisliSaatSilinemez()
    {
        var yonetici = await fabrika.YoneticiAsync();
        var ogrenci = await fabrika.OgrenciAsync();
        var saat = await fabrika.SaatEkleAsync("16:00", "16:20", kapasite: 5);
        var yol = $"/api/teslim-saatleri/{saat.Id}";

        var cakisan = await yonetici.PostAsJsonAsync("/api/teslim-saatleri", new { baslangic = "16:10", bitis = "16:30", kapasite = 5 });
        var ters = await yonetici.PostAsJsonAsync("/api/teslim-saatleri", new { baslangic = "18:00", bitis = "17:00", kapasite = 5 });
        Assert.Equal(HttpStatusCode.Conflict, cakisan.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, ters.StatusCode);

        await ogrenci.PostAsJsonAsync("/api/siparisler", Siparis(saat.Id));
        Assert.Equal(HttpStatusCode.Conflict, (await yonetici.DeleteAsync(yol)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, (await yonetici.PutAsJsonAsync(yol, new { baslangic = "17:00", bitis = "17:20", kapasite = 5 })).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await yonetici.PutAsJsonAsync(yol, new { baslangic = "16:00", bitis = "16:20", kapasite = 8 })).StatusCode);
    }

    [PostgresFact]
    public async Task Kapasite_EszamanliSiparislerdeAsilmaz()
    {
        var saat = await fabrika.SaatEkleAsync("19:00", "19:15", kapasite: 3);
        var ogrenciler = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => fabrika.OgrenciAsync()));

        var yanitlar = await Task.WhenAll(ogrenciler.Select(o => o.PostAsJsonAsync("/api/siparisler", Siparis(saat.Id))));

        Assert.Equal(3, yanitlar.Count(y => y.StatusCode == HttpStatusCode.Created));
        Assert.Equal(7, yanitlar.Count(y => y.StatusCode == HttpStatusCode.Conflict));
    }
}

/// <summary>Saati ileri alan test, diğerlerini etkilememesi için kendi uygulama örneğini kullanır.</summary>
public class SiparisSuresiTestleri(ApiFabrikasi fabrika) : IClassFixture<ApiFabrikasi>
{
    [Fact]
    public async Task SureDolunca_SiparisVeIptalReddedilir()
    {
        var ogrenci = await fabrika.OgrenciAsync();
        var govde = new { teslimSaatiId = 1, teslimTarihi = "2026-06-17", kalemler = new[] { new { menuUrunuId = 1, adet = 1 } } };
        var ilk = await (await ogrenci.PostAsJsonAsync("/api/siparisler", govde)).Content.ReadFromJsonAsync<SiparisYaniti>(Json);
        Assert.True(ilk!.IptalEdilebilir);

        fabrika.Saat.Utc = new DateTime(2026, 6, 17, 8, 5, 0); // İstanbul 11.05; ilk teslim 11.30

        Assert.Equal(HttpStatusCode.BadRequest, (await ogrenci.PostAsJsonAsync("/api/siparisler", govde)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await ogrenci.PatchAsync($"/api/siparisler/{ilk.Id}/iptal", null)).StatusCode);
    }
}
