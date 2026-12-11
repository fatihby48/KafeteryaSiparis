namespace KafeteryaSiparis.Api.Common;

/// <summary>Kafeteryanın yerel saatine göre hangi gün ve saate sipariş verilebileceğini belirler.</summary>
public class KafeteryaTakvimi(TimeProvider saat)
{
    /// <summary>Sipariş ve iptal, teslim saatinin başlamasına bu kadar kalana dek yapılabilir.</summary>
    public static readonly TimeSpan KapanisPayi = TimeSpan.FromMinutes(30);

    public const int EnFazlaGunSonrasi = 7;

    private static readonly TimeZoneInfo Istanbul = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");

    public DateTime Simdi => TimeZoneInfo.ConvertTimeFromUtc(saat.GetUtcNow().UtcDateTime, Istanbul);
    public DateOnly Bugun => DateOnly.FromDateTime(Simdi);

    /// <summary>Gün uygun değilse nedenini, uygunsa null döner.</summary>
    public string? GunEngeli(DateOnly tarih)
    {
        if (tarih < Bugun) return "Geçmiş bir güne sipariş verilemez.";
        if (tarih > Bugun.AddDays(EnFazlaGunSonrasi)) return $"En fazla {EnFazlaGunSonrasi} gün sonrası için sipariş verilebilir.";
        if (tarih.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) return "Kafeterya hafta sonu kapalı.";
        return null;
    }

    public bool SureDolduMu(DateOnly tarih, TimeOnly baslangic) => Simdi > tarih.ToDateTime(baslangic) - KapanisPayi;
}
