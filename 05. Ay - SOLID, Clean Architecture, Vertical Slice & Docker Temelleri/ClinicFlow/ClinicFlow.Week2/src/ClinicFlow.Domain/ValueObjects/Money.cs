using ClinicFlow.Domain.Common;

namespace ClinicFlow.Domain.ValueObjects;

// TL cinsinden bir tutar. Eksi olamaz.
public record Money
{
    public decimal Amount { get; }

    public Money(decimal amount)
    {
        if (amount < 0) throw new DomainException("Tutar eksi olamaz");

        Amount = amount;
    }
}