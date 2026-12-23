using System.ComponentModel.DataAnnotations;

namespace StudioManagement.Services;

// Farklı servislerin aynı para doğrulama kurallarını kullanmasını sağlar.
public static class InputRules
{
    public static decimal Money(decimal? value, string field)
    {
        // Geçersiz tutar yuvarlanıp kaydedilmez; iki basamağı aşarsa istek reddedilir.
        if (value is null || value < 0 || value > 1000000 || decimal.Round(value.Value, 2) != value)
            throw new ValidationException($"{field} 0-1000000 arasında, en fazla iki ondalık basamaklı olmalıdır.");
        return value.Value;
    }

    // Adları kırpar; boş veya 2-100 karakter dışındaki adları reddeder.
    // requireLetter: üye, eğitmen ve ders türü adı yalnızca rakamlardan oluşamaz (ör. "123" kabul edilmez).
    public static string Name(string? value, string field, bool requireLetter = false)
    {
        var trimmed = value?.Trim() ?? "";
        if (trimmed.Length < 2 || trimmed.Length > 100)
            throw new ValidationException($"{field} boş olamaz; 2-100 karakter olmalıdır.");
        if (requireLetter && !trimmed.Any(char.IsLetter))
            throw new ValidationException($"{field} yalnızca rakam veya işaretten oluşamaz; en az bir harf içermelidir.");
        return trimmed;
    }
}
