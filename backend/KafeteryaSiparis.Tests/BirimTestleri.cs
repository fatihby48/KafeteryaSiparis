using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Services;
using KafeteryaSiparis.Api.Validation;

namespace KafeteryaSiparis.Tests;

public class BirimTestleri
{
    [Theory]
    [InlineData("Çoban SALATA", "coban salata")]
    [InlineData("ISPANAK İçli", "ispanak icli")]
    [InlineData("  Şalgam Suyu ", "salgam suyu")]
    public void AramaMetni_TurkceKarakterleriVeBuyukHarfleriSadelestirir(string girdi, string beklenen) =>
        Assert.Equal(beklenen, AramaMetni.Olustur(girdi));

    [Fact]
    public void SifreHashle_BcryptKullanirVeHerSeferindeFarkliTuzUretir()
    {
        var ilk = AuthServisi.SifreHashle("Sifre1234");
        var ikinci = AuthServisi.SifreHashle("Sifre1234");

        Assert.StartsWith("$2", ilk);
        Assert.NotEqual(ilk, ikinci);
        Assert.True(BCrypt.Net.BCrypt.Verify("Sifre1234", ilk));
        Assert.False(BCrypt.Net.BCrypt.Verify("sifre1234", ilk));
    }

    [Theory]
    [InlineData("<script>alert(1)</script>", false)]
    [InlineData("Az tuzlu > çok tuzlu", false)]
    [InlineData("Tuz & biber, \"az\" acılı", true)]
    [InlineData(null, true)]
    public void DuzMetin_AciliAyracIcerenMetniReddeder(string? metin, bool gecerli) =>
        Assert.Equal(gecerli, new DuzMetinAttribute().IsValid(metin));

    [Fact]
    public void DotEnv_YorumlariAtlarVeDegerdekiEsittirleriKorur()
    {
        var sonuc = DotEnv.Coz(["# yorum", "", "Anahtar=Host=x;Port=1", " Tirnakli = \"a b\" "]).ToList();

        Assert.Equal([("Anahtar", "Host=x;Port=1"), ("Tirnakli", "a b")], sonuc);
    }
}

public class KafeteryaTakvimiTestleri
{
    private static KafeteryaTakvimi Takvim(DateTime utc) => new(new AyarlanabilirSaat(utc));

    [Theory]
    [InlineData("2026-06-17", true)]  // bugün, çarşamba
    [InlineData("2026-06-16", false)] // dün
    [InlineData("2026-06-20", false)] // cumartesi
    [InlineData("2026-06-24", true)]  // yedi gün sonra
    [InlineData("2026-06-25", false)] // sekiz gün sonra
    public void GunEngeli_YalnizcaOnumuzdekiHaftaninIsGunlerineIzinVerir(string tarih, bool uygun) =>
        Assert.Equal(uygun, Takvim(AyarlanabilirSaat.CarsambaSabahi).GunEngeli(DateOnly.Parse(tarih)) is null);

    [Fact]
    public void SureDolduMu_TeslimeOtuzDakikaKalaKapanir()
    {
        var gun = new DateOnly(2026, 6, 17);
        var saat = new TimeOnly(12, 0);

        // İstanbul UTC+3: 08.30 UTC = 11.30
        Assert.False(Takvim(new DateTime(2026, 6, 17, 8, 30, 0)).SureDolduMu(gun, saat));
        Assert.True(Takvim(new DateTime(2026, 6, 17, 8, 31, 0)).SureDolduMu(gun, saat));
    }

    [Fact]
    public void Bugun_UtcDegilIstanbulGununuKullanir() =>
        Assert.Equal(new DateOnly(2026, 6, 18), Takvim(new DateTime(2026, 6, 17, 21, 30, 0)).Bugun);
}
