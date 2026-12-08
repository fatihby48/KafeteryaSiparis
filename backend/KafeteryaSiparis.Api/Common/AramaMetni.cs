using System.Text;

namespace KafeteryaSiparis.Api.Common;

/// <summary>
/// Metinleri aramaya uygun hâle getirir: "Çorbası İÇECEK" -> "corbasi icecek".
/// Böylece "corba" yazan öğrenci "Çorba"yı da bulur ve I/İ dönüşümü veritabanı diline bağlı kalmaz.
/// </summary>
public static class AramaMetni
{
    public static string Olustur(params string?[] parcalar)
    {
        var sb = new StringBuilder();
        foreach (var c in string.Join(' ', parcalar.Where(p => !string.IsNullOrWhiteSpace(p))).Trim())
            sb.Append(c switch
            {
                'ı' or 'I' or 'İ' or 'î' or 'Î' => 'i',
                'ş' or 'Ş' => 's',
                'ğ' or 'Ğ' => 'g',
                'ü' or 'Ü' or 'û' or 'Û' => 'u',
                'ö' or 'Ö' => 'o',
                'ç' or 'Ç' => 'c',
                'â' or 'Â' => 'a',
                _ => char.ToLowerInvariant(c)
            });
        return sb.ToString();
    }
}
