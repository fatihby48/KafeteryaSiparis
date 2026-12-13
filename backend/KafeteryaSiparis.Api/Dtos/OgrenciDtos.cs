using System.ComponentModel.DataAnnotations;
using KafeteryaSiparis.Api.Validation;

namespace KafeteryaSiparis.Api.Dtos;

public class OgrenciGuncellemeIstegi
{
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
}

public record OgrenciYaniti(int Id, string OgrenciNo, string Ad, string Soyad, string Bolum, string Eposta, int SiparisSayisi);
