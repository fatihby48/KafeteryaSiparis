namespace KafeteryaSiparis.Tests;

/// <summary>Testlerin çalıştığı güne bağlı olmaması için sabitlenmiş saat.</summary>
public class AyarlanabilirSaat(DateTime utc) : TimeProvider
{
    /// <summary>17 Haziran 2026 Çarşamba, İstanbul saatiyle 09.00.</summary>
    public static readonly DateTime CarsambaSabahi = new(2026, 6, 17, 6, 0, 0);

    public DateTime Utc { get; set; } = utc;

    public override DateTimeOffset GetUtcNow() => new(DateTime.SpecifyKind(Utc, DateTimeKind.Utc));
}
