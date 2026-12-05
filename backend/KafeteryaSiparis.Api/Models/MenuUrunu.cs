namespace KafeteryaSiparis.Api.Models;

public enum MenuKategorisi
{
    Corba,
    AnaYemek,
    YanUrun,
    Salata,
    Tatli,
    Icecek
}

public class MenuUrunu
{
    public int Id { get; set; }
    public required string Ad { get; set; }
    public string? Aciklama { get; set; }
    public MenuKategorisi Kategori { get; set; }
    public decimal Fiyat { get; set; }
    public int Kalori { get; set; }
    public bool Vejetaryen { get; set; }
    public string? Alerjenler { get; set; }

    /// <summary>Satışta olmayan ürün menüde görünür ama sipariş edilemez.</summary>
    public bool Satista { get; set; } = true;

    /// <summary>Ad ve açıklamanın aramaya uygun (küçük harf, Türkçe karaktersiz) hâli.</summary>
    public string AramaMetni { get; set; } = "";
}
