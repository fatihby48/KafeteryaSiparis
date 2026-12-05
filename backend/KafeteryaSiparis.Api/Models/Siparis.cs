namespace KafeteryaSiparis.Api.Models;

public enum SiparisDurumu
{
    Alindi,
    Hazirlaniyor,
    Hazir,
    TeslimEdildi,
    IptalEdildi
}

public class Siparis
{
    public int Id { get; set; }
    public int OgrenciId { get; set; }
    public int TeslimSaatiId { get; set; }
    public DateOnly TeslimTarihi { get; set; }

    /// <summary>Aynı gün ve teslim saatindeki sıra; öğrenci siparişini bu numarayla alır.</summary>
    public int SiraNo { get; set; }
    public SiparisDurumu Durum { get; set; } = SiparisDurumu.Alindi;
    public string? Not { get; set; }
    public decimal ToplamTutar { get; set; }
    public DateTime Olusturulma { get; set; }

    public Ogrenci Ogrenci { get; set; } = null!;
    public TeslimSaati TeslimSaati { get; set; } = null!;
    public ICollection<SiparisKalemi> Kalemler { get; set; } = [];
}

public class SiparisKalemi
{
    public int Id { get; set; }
    public int SiparisId { get; set; }
    public int MenuUrunuId { get; set; }
    public int Adet { get; set; }

    /// <summary>Sipariş anındaki fiyat; menü fiyatı sonradan değişse de sipariş tutarı değişmez.</summary>
    public decimal BirimFiyat { get; set; }

    public Siparis Siparis { get; set; } = null!;
    public MenuUrunu MenuUrunu { get; set; } = null!;
}
