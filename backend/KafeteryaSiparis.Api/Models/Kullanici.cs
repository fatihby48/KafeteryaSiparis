namespace KafeteryaSiparis.Api.Models;

public static class Roller
{
    public const string Yonetici = "Yonetici";
    public const string Ogrenci = "Ogrenci";
}

/// <summary>Oturum açabilen hesap. Öğrenci hesaplarının ayrıca bir <see cref="Ogrenci"/> kaydı vardır.</summary>
public class Kullanici
{
    public int Id { get; set; }
    public required string Eposta { get; set; }
    public required string SifreHash { get; set; }
    public required string Rol { get; set; }
    public DateTime Olusturulma { get; set; }

    public Ogrenci? Ogrenci { get; set; }
}
