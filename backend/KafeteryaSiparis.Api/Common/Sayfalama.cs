using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace KafeteryaSiparis.Api.Common;

public class SayfaIstegi
{
    [Range(1, 100_000, ErrorMessage = "Sayfa en az 1 olmalı.")]
    public int Sayfa { get; set; } = 1;

    [Range(1, 50, ErrorMessage = "Sayfa boyutu 1-50 arasında olmalı.")]
    public int SayfaBoyutu { get; set; } = 10;

    [StringLength(50, ErrorMessage = "Arama metni en fazla 50 karakter olabilir.")]
    public string? Ara { get; set; }
}

public record SayfaliSonuc<T>(IReadOnlyList<T> Kayitlar, int Sayfa, int SayfaBoyutu, int ToplamKayit)
{
    public int ToplamSayfa => (int)Math.Ceiling(ToplamKayit / (double)SayfaBoyutu);
}

public static class SayfalamaUzantilari
{
    public static async Task<SayfaliSonuc<T>> SayfalaAsync<T>(this IQueryable<T> sorgu, SayfaIstegi istek)
    {
        var toplam = await sorgu.CountAsync();
        var kayitlar = await sorgu
            .Skip((istek.Sayfa - 1) * istek.SayfaBoyutu).Take(istek.SayfaBoyutu).ToListAsync();
        return new SayfaliSonuc<T>(kayitlar, istek.Sayfa, istek.SayfaBoyutu, toplam);
    }
}
