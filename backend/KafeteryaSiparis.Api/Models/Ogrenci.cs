namespace KafeteryaSiparis.Api.Models;

public class Ogrenci
{
    public int Id { get; set; }
    public int KullaniciId { get; set; }
    public required string OgrenciNo { get; set; }
    public required string Ad { get; set; }
    public required string Soyad { get; set; }
    public required string Bolum { get; set; }

    /// <summary>Ad, soyad ve numaranın aramaya uygun (küçük harf, Türkçe karaktersiz) hâli.</summary>
    public string AramaMetni { get; set; } = "";

    public Kullanici Kullanici { get; set; } = null!;
    public ICollection<Siparis> Siparisler { get; set; } = [];

    public string AdSoyad => $"{Ad} {Soyad}";
}
