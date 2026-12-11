using System.ComponentModel.DataAnnotations;

namespace KafeteryaSiparis.Api.Dtos;

public class TeslimSaatiIstegi : IValidatableObject
{
    [Required(ErrorMessage = "Başlangıç saati gerekli.")]
    public TimeOnly? Baslangic { get; set; }

    [Required(ErrorMessage = "Bitiş saati gerekli.")]
    public TimeOnly? Bitis { get; set; }

    [Required(ErrorMessage = "Kapasite gerekli.")]
    [Range(1, 500, ErrorMessage = "Kapasite 1-500 arasında olmalı.")]
    public int? Kapasite { get; set; }

    public bool Aktif { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Bitis <= Baslangic)
            yield return new ValidationResult("Bitiş, başlangıçtan sonra olmalı.", [nameof(Bitis)]);
    }
}

public record TeslimSaatiYaniti(int Id, TimeOnly Baslangic, TimeOnly Bitis, int Kapasite, bool Aktif);

/// <summary>Belirli bir gün için teslim saatinin doluluk bilgisi.</summary>
/// <param name="Engel">Sipariş verilemiyorsa nedeni; verilebiliyorsa null.</param>
public record TeslimSaatiUygunlugu(int Id, TimeOnly Baslangic, TimeOnly Bitis, int Kapasite, int Kalan, string? Engel);
