using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Dtos;
using KafeteryaSiparis.Api.Models;
using static KafeteryaSiparis.Tests.ApiFabrikasi;

namespace KafeteryaSiparis.Tests;

public class AuthTestleri(ApiFabrikasi fabrika) : IClassFixture<ApiFabrikasi>
{
    [Fact]
    public async Task Kayit_201DonerVeAcilanOturumKullaniciyiTanir()
    {
        var ogrenci = await fabrika.OgrenciAsync("Ece");
        var ben = await ogrenci.GetFromJsonAsync<KullaniciBilgisi>("/api/auth/ben", Json);

        Assert.Equal("Ece Kaya", ben!.AdSoyad);
        Assert.Equal(Roller.Ogrenci, ben.Rol);
    }

    [Fact]
    public async Task Kayit_AyniEpostaVeyaNumara409_GecersizAlanlar400Doner()
    {
        var istemci = fabrika.CreateClient();
        var ilk = await istemci.PostAsJsonAsync("/api/auth/kayit", KayitBilgisi("11112222", "ayni@test.local"));
        var ayniEposta = await istemci.PostAsJsonAsync("/api/auth/kayit", KayitBilgisi("11112223", "AYNI@test.local"));
        var ayniNumara = await istemci.PostAsJsonAsync("/api/auth/kayit", KayitBilgisi("11112222", "baska@test.local"));
        var zayifSifre = await istemci.PostAsJsonAsync("/api/auth/kayit", KayitBilgisi(sifre: "kisa"));
        var betik = await istemci.PostAsJsonAsync("/api/auth/kayit", KayitBilgisi(ad: "<img src=x>"));

        Assert.Equal(HttpStatusCode.Created, ilk.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, ayniEposta.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, ayniNumara.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, zayifSifre.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, betik.StatusCode);
    }

    [Fact]
    public async Task Giris_HataliSifreVeOlmayanHesapAyniYanitiVerir()
    {
        var istemci = fabrika.CreateClient();
        var hataliSifre = await istemci.PostAsJsonAsync("/api/auth/giris", new { eposta = YoneticiEposta, sifre = "yanlis1234" });
        var olmayan = await istemci.PostAsJsonAsync("/api/auth/giris", new { eposta = "yok@test.local", sifre = "yanlis1234" });

        Assert.Equal(HttpStatusCode.Unauthorized, hataliSifre.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, olmayan.StatusCode);
    }

    [Fact]
    public async Task DegistirilmisToken_401Doner()
    {
        var ogrenci = await fabrika.OgrenciAsync();
        var parcalar = ogrenci.DefaultRequestHeaders.Authorization!.Parameter!.Split('.');
        parcalar[2] = new string(parcalar[2].Reverse().ToArray());
        ogrenci.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", string.Join('.', parcalar));

        Assert.Equal(HttpStatusCode.Unauthorized, (await ogrenci.GetAsync("/api/auth/ben")).StatusCode);
    }

    [Fact]
    public async Task OgrenciProfili_YalnizcaKendisiVeYoneticiErisebilir()
    {
        var ece = await fabrika.OgrenciAsync("Ece");
        var mert = await fabrika.OgrenciAsync("Mert");
        var yonetici = await fabrika.YoneticiAsync();
        var eceId = (await ece.GetFromJsonAsync<KullaniciBilgisi>("/api/auth/ben", Json))!.OgrenciId;
        var yeni = new { ad = "Ece Su", soyad = "Kaya", bolum = "Mimarlık" };

        Assert.Equal(HttpStatusCode.NoContent, (await ece.PutAsJsonAsync($"/api/ogrenciler/{eceId}", yeni)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await mert.PutAsJsonAsync($"/api/ogrenciler/{eceId}", yeni)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await mert.GetAsync("/api/ogrenciler")).StatusCode);

        var arama = await yonetici.GetFromJsonAsync<SayfaliSonuc<OgrenciYaniti>>("/api/ogrenciler?ara=ECE SU", Json);
        Assert.Equal("Mimarlık", Assert.Single(arama!.Kayitlar).Bolum);
    }
}

public class MenuTestleri(ApiFabrikasi fabrika) : IClassFixture<ApiFabrikasi>
{
    private static object Urun(string ad, decimal fiyat = 50, string kategori = "AnaYemek") =>
        new { ad, kategori, fiyat, kalori = 300, vejetaryen = true, satista = true };

    [Fact]
    public async Task Liste_TurkceKarakterAramadanBagimsizBulurVeSayfalar()
    {
        var sayfa = await fabrika.CreateClient()
            .GetFromJsonAsync<SayfaliSonuc<MenuUrunuYaniti>>("/api/menu?ara=corbasi&sayfa=2&sayfaBoyutu=3", Json);

        Assert.Equal(4, sayfa!.ToplamKayit);
        Assert.Equal(2, sayfa.ToplamSayfa);
        Assert.Single(sayfa.Kayitlar);
    }

    [Fact]
    public async Task Liste_FiltreleriBirlikteUygularVeSiralar()
    {
        var sayfa = await fabrika.CreateClient().GetFromJsonAsync<SayfaliSonuc<MenuUrunuYaniti>>(
            "/api/menu?kategori=AnaYemek&vejetaryen=true&enCokFiyat=72&sirala=FiyatAzalan", Json);

        Assert.All(sayfa!.Kayitlar, u =>
        {
            Assert.Equal(MenuKategorisi.AnaYemek, u.Kategori);
            Assert.True(u.Vejetaryen && u.Fiyat <= 72);
        });
        Assert.Equal(sayfa.Kayitlar.OrderByDescending(u => u.Fiyat).Select(u => u.Id), sayfa.Kayitlar.Select(u => u.Id));
    }

    [Theory]
    [InlineData("sayfa=0")]
    [InlineData("sayfaBoyutu=500")]
    [InlineData("kategori=Kahvalti")]
    public async Task Liste_GecersizSorgu400Doner(string sorgu) =>
        Assert.Equal(HttpStatusCode.BadRequest, (await fabrika.CreateClient().GetAsync($"/api/menu?{sorgu}")).StatusCode);

    [Fact]
    public async Task Ekle_Tokensiz401_Ogrenci403_Yonetici201Doner()
    {
        var anonim = await fabrika.CreateClient().PostAsJsonAsync("/api/menu", Urun("Türlü"));
        var ogrenci = await (await fabrika.OgrenciAsync()).PostAsJsonAsync("/api/menu", Urun("Türlü"));
        var yonetici = await fabrika.YoneticiAsync();
        var eklenen = await yonetici.PostAsJsonAsync("/api/menu", Urun("Türlü"));
        var ayniAd = await yonetici.PostAsJsonAsync("/api/menu", Urun("Türlü"));
        var gecersiz = await yonetici.PostAsJsonAsync("/api/menu", Urun("<b>Türlü</b>", fiyat: -5));

        Assert.Equal(HttpStatusCode.Unauthorized, anonim.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ogrenci.StatusCode);
        Assert.Equal(HttpStatusCode.Created, eklenen.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await yonetici.GetAsync(eklenen.Headers.Location)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, ayniAd.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, gecersiz.StatusCode);
    }

    [Fact]
    public async Task GuncelleSatisKapatSil_204VeSonrasinda404Doner()
    {
        var yonetici = await fabrika.YoneticiAsync();
        var urun = await (await yonetici.PostAsJsonAsync("/api/menu", Urun("Kısır")))
            .Content.ReadFromJsonAsync<MenuUrunuYaniti>(Json);
        var yol = $"/api/menu/{urun!.Id}";

        Assert.Equal(HttpStatusCode.NoContent, (await yonetici.PutAsJsonAsync(yol, Urun("Kısır", 65, "Salata"))).StatusCode);
        var kapali = await (await yonetici.PatchAsJsonAsync($"{yol}/satis", new { satista = false }))
            .Content.ReadFromJsonAsync<MenuUrunuYaniti>(Json);
        Assert.Equal((65m, MenuKategorisi.Salata, false), (kapali!.Fiyat, kapali.Kategori, kapali.Satista));

        Assert.Equal(HttpStatusCode.NoContent, (await yonetici.DeleteAsync(yol)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await yonetici.GetAsync(yol)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await yonetici.DeleteAsync(yol)).StatusCode);
    }
}
