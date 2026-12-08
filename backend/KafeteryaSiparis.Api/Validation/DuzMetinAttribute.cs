using System.ComponentModel.DataAnnotations;

namespace KafeteryaSiparis.Api.Validation;

/// <summary>
/// "&lt;" ve "&gt;" içeren metinleri reddeder. XSS'e karşı asıl koruma önyüzün çıktıyı
/// kodlamasıdır (React metni kodlayarak basar); bu kural HTML'in veritabanına hiç girmemesini sağlar.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class DuzMetinAttribute() : ValidationAttribute("Bu alan < ve > karakterlerini içeremez.")
{
    public override bool IsValid(object? value) => value is not string s || s.IndexOfAny(['<', '>']) < 0;
}
