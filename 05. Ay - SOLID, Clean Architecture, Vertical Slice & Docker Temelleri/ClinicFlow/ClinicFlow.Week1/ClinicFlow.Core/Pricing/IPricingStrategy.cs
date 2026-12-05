namespace ClinicFlow.Core.Pricing;

// Her muayene türü kendi fiyatını bu sözleşmeye uyan bir sınıfla belirler.
public interface IPricingStrategy
{
    // Bu stratejinin hangi muayene türüne ait olduğu ("First", "Control"...).
    string Type { get; }

    decimal CalculatePrice();
}