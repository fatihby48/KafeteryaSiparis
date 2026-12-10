using System.ComponentModel.DataAnnotations;
using KafeteryaSiparis.Api.Common;
using KafeteryaSiparis.Api.Models;
using KafeteryaSiparis.Api.Validation;

namespace KafeteryaSiparis.Api.Dtos;

public enum MenuSiralamasi
{
    Kategori,
    FiyatArtan,
    FiyatAzalan,
    KaloriArtan
}

public class MenuFiltresi : SayfaIstegi
{
    [EnumDataType(typeof(MenuKategorisi), ErrorMessage = "Geçersiz kategori.")]
    public MenuKategorisi? Kategori { get; set; }
    public bool? Vejetaryen { get; set; }
    public bool? Satista { get; set; }

    [Range(0, 10_000, ErrorMessage = "En yüksek fiyat 0-10000 arasında olmalı.")]
    public decimal? EnCokFiyat { get; set; }

    [EnumDataType(typeof(MenuSiralamasi), ErrorMessage = "Geçersiz sıralama.")]
    public MenuSiralamasi Sirala { get; set; }
}

public class MenuUrunuIstegi
{
    [Required(ErrorMessage = "Ürün adı gerekli.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Ürün adı 2-80 karakter olmalı.")]
    [DuzMetin]
    public string Ad { get; set; } = "";

    [StringLength(400, ErrorMessage = "Açıklama en fazla 400 karakter olabilir.")]
    [DuzMetin]
    public string? Aciklama { get; set; }

    [Required(ErrorMessage = "Kategori seçin.")]
    [EnumDataType(typeof(MenuKategorisi), ErrorMessage = "Geçersiz kategori.")]
    public MenuKategorisi? Kategori { get; set; }

    [Required(ErrorMessage = "Fiyat gerekli.")]
    [Range(1, 10_000, ErrorMessage = "Fiyat 1-10000 TL arasında olmalı.")]
    public decimal? Fiyat { get; set; }

    [Required(ErrorMessage = "Kalori gerekli.")]
    [Range(0, 3000, ErrorMessage = "Kalori 0-3000 arasında olmalı.")]
    public int? Kalori { get; set; }

    public bool Vejetaryen { get; set; }

    [StringLength(120, ErrorMessage = "Alerjenler en fazla 120 karakter olabilir.")]
    [DuzMetin]
    public string? Alerjenler { get; set; }

    public bool Satista { get; set; } = true;
}

public class SatisDurumuIstegi
{
    [Required(ErrorMessage = "Satış durumu gerekli.")]
    public bool? Satista { get; set; }
}

public record MenuUrunuYaniti(
    int Id, string Ad, string? Aciklama, MenuKategorisi Kategori, decimal Fiyat,
    int Kalori, bool Vejetaryen, string? Alerjenler, bool Satista);
