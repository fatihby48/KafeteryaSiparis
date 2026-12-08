using System.ComponentModel.DataAnnotations;
using KafeteryaSiparis.Api.Validation;

namespace KafeteryaSiparis.Api.Dtos;

public class KayitIstegi
{
    [Required(ErrorMessage = "Öğrenci numarası gerekli.")]
    [RegularExpression(@"^\d{6,12}$", ErrorMessage = "Öğrenci numarası 6-12 rakamdan oluşmalı.")]
    public string OgrenciNo { get; set; } = "";

    [Required(ErrorMessage = "Ad gerekli.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Ad 2-50 karakter olmalı.")]
    [DuzMetin]
    public string Ad { get; set; } = "";

    [Required(ErrorMessage = "Soyad gerekli.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Soyad 2-50 karakter olmalı.")]
    [DuzMetin]
    public string Soyad { get; set; } = "";

    [Required(ErrorMessage = "Bölüm gerekli.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Bölüm 2-100 karakter olmalı.")]
    [DuzMetin]
    public string Bolum { get; set; } = "";

    [Required(ErrorMessage = "E-posta gerekli.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta yazın.")]
    [StringLength(120, ErrorMessage = "E-posta en fazla 120 karakter olabilir.")]
    [DuzMetin]
    public string Eposta { get; set; } = "";

    // bcrypt yalnızca ilk 72 baytı kullanır; üst sınır bunun altında kalır.
    [Required(ErrorMessage = "Şifre gerekli.")]
    [StringLength(64, MinimumLength = 8, ErrorMessage = "Şifre 8-64 karakter olmalı.")]
    [RegularExpression(@"^(?=.*\p{L})(?=.*\d).+$", ErrorMessage = "Şifrede en az bir harf ve bir rakam olmalı.")]
    public string Sifre { get; set; } = "";
}

public class GirisIstegi
{
    [Required(ErrorMessage = "E-posta gerekli.")]
    [StringLength(120, ErrorMessage = "E-posta en fazla 120 karakter olabilir.")]
    public string Eposta { get; set; } = "";

    [Required(ErrorMessage = "Şifre gerekli.")]
    [StringLength(64, ErrorMessage = "Şifre en fazla 64 karakter olabilir.")]
    public string Sifre { get; set; } = "";
}

public record KullaniciBilgisi(int Id, string Eposta, string Rol, int? OgrenciId, string AdSoyad);

public record OturumYaniti(string Token, DateTime GecerlilikSonu, KullaniciBilgisi Kullanici);
