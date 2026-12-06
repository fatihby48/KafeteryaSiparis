namespace KafeteryaSiparis.Api.Common;

/// <summary>
/// Yerel geliştirmede depo kökündeki .env dosyasını ortam değişkenlerine yükler.
/// Zaten tanımlı olan değişkenlerin (ör. sunucuda verilenlerin) üzerine yazmaz.
/// </summary>
public static class DotEnv
{
    public static void Yukle(string baslangicKlasoru)
    {
        for (var klasor = new DirectoryInfo(baslangicKlasoru); klasor is not null; klasor = klasor.Parent)
        {
            var dosya = Path.Combine(klasor.FullName, ".env");
            if (!File.Exists(dosya)) continue;

            foreach (var (ad, deger) in Coz(File.ReadLines(dosya)))
                if (Environment.GetEnvironmentVariable(ad) is null)
                    Environment.SetEnvironmentVariable(ad, deger);
            return;
        }
    }

    public static IEnumerable<(string Ad, string Deger)> Coz(IEnumerable<string> satirlar)
    {
        foreach (var ham in satirlar)
        {
            var satir = ham.Trim();
            var esittir = satir.IndexOf('=');
            if (satir.StartsWith('#') || esittir <= 0) continue;
            yield return (satir[..esittir].Trim(), satir[(esittir + 1)..].Trim().Trim('"'));
        }
    }
}
