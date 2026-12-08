namespace KafeteryaSiparis.Api.Common;

public enum HataTuru
{
    Yok,
    Gecersiz,          // 400
    KimlikDogrulanamadi, // 401
    Yasak,             // 403
    Bulunamadi,        // 404
    Cakisma            // 409
}

/// <summary>Servislerden denetleyicilere dönen, HTTP'den bağımsız işlem sonucu.</summary>
public class Sonuc<T>
{
    public T? Veri { get; private init; }
    public HataTuru Hata { get; private init; }
    public string? Mesaj { get; private init; }
    public bool Basarili => Hata == HataTuru.Yok;

    public static implicit operator Sonuc<T>(T veri) => new() { Veri = veri };
    public static implicit operator Sonuc<T>(HataSonucu hata) => new() { Hata = hata.Tur, Mesaj = hata.Mesaj };
}

public record HataSonucu(HataTuru Tur, string Mesaj);

public static class Hatalar
{
    public static HataSonucu Gecersiz(string mesaj) => new(HataTuru.Gecersiz, mesaj);
    public static HataSonucu KimlikDogrulanamadi(string mesaj) => new(HataTuru.KimlikDogrulanamadi, mesaj);
    public static HataSonucu Yasak(string mesaj) => new(HataTuru.Yasak, mesaj);
    public static HataSonucu Bulunamadi(string mesaj) => new(HataTuru.Bulunamadi, mesaj);
    public static HataSonucu Cakisma(string mesaj) => new(HataTuru.Cakisma, mesaj);
}

/// <summary>Veri döndürmeyen başarılı işlemler (204) için.</summary>
public readonly record struct Bos;
