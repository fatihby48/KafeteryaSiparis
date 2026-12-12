using System.ComponentModel.DataAnnotations;
using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Models;
using KafeteryaSiparis.Api.Validation;

namespace KafeteryaSiparis.Api.Dtos;

public class SiparisKalemiIstegi
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçersiz ürün.")]
    public int MenuUrunuId { get; set; }

    [Range(1, 10, ErrorMessage = "Bir üründen 1-10 adet sipariş edilebilir.")]
    public int Adet { get; set; }
}

public class SiparisIstegi : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Teslim saati seçin.")]
    public int TeslimSaatiId { get; set; }

    [Required(ErrorMessage = "Teslim günü seçin.")]
    public DateOnly? TeslimTarihi { get; set; }

    [StringLength(250, ErrorMessage = "Not en fazla 250 karakter olabilir.")]
    [DuzMetin]
    public string? Not { get; set; }

    [Required(ErrorMessage = "Tepsi boş.")]
    [MinLength(1, ErrorMessage = "Tepsi boş.")]
    [MaxLength(20, ErrorMessage = "Bir siparişte en fazla 20 farklı ürün olabilir.")]
    public List<SiparisKalemiIstegi> Kalemler { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Kalemler.Any(k => k is null) || Kalemler.Select(k => k.MenuUrunuId).Distinct().Count() != Kalemler.Count)
            yield return new ValidationResult("Aynı ürün birden fazla satırda olamaz.", [nameof(Kalemler)]);
    }
}

public class SiparisFiltresi : SayfaIstegi
{
    [EnumDataType(typeof(SiparisDurumu), ErrorMessage = "Geçersiz durum.")]
    public SiparisDurumu? Durum { get; set; }
    public DateOnly? Tarih { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Geçersiz teslim saati.")]
    public int? TeslimSaatiId { get; set; }
}

public class SiparisDurumIstegi
{
    [Required(ErrorMessage = "Durum gerekli.")]
    [EnumDataType(typeof(SiparisDurumu), ErrorMessage = "Geçersiz durum.")]
    public SiparisDurumu? Durum { get; set; }
}

public record SiparisKalemiYaniti(int MenuUrunuId, string UrunAdi, MenuKategorisi Kategori, int Adet, decimal BirimFiyat)
{
    public decimal Tutar => Adet * BirimFiyat;
}

/// <param name="IptalEdilebilir">Öğrencinin siparişi şu anda iptal edip edemeyeceği.</param>
public record SiparisYaniti(
    int Id, int OgrenciId, string OgrenciNo, string OgrenciAdSoyad,
    DateOnly TeslimTarihi, TimeOnly TeslimBaslangic, TimeOnly TeslimBitis, int SiraNo,
    SiparisDurumu Durum, string? Not, decimal ToplamTutar, DateTime Olusturulma, bool IptalEdilebilir,
    IReadOnlyList<SiparisKalemiYaniti> Kalemler);
