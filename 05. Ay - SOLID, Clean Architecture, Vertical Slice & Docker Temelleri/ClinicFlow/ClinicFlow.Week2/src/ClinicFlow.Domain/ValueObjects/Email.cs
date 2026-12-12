using System.Net.Mail;
using ClinicFlow.Domain.Common;

namespace ClinicFlow.Domain.ValueObjects;

// Biçimi doğrulanmış bir e-posta adresi.
public record Email
{
    public string Value { get; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new DomainException("E-posta boş olamaz");

        // Ali@Mail.com ile ali@mail.com aynı adres sayılsın diye tek biçime çeviriyoruz.
        string normalized = value.Trim().ToLowerInvariant();

        if (!IsValid(normalized)) throw new DomainException("Geçersiz e-posta");

        Value = normalized;
    }

    private static bool IsValid(string email)
    {
        // TryCreate "ali <ali@mail.com>" yazımını da kabul eder.
        // Eşitlik kontrolü, metnin yalnızca adresten oluştuğunu garanti eder.
        return MailAddress.TryCreate(email, out MailAddress? address) && address.Address == email;
    }
}