using ClinicFlow.Domain.Appointments;
using ClinicFlow.Domain.ValueObjects;

namespace ClinicFlow.Domain.Cancellation;

// Standart politika: randevuya 24 saatten az kala iptal edilirse ücretin %50'si kesilir.
public class StandardCancellationPolicy : ICancellationPolicy
{
    private const int FreeCancellationHours = 24;
    private const decimal FeeRate = 0.5m;

    public Money CalculateFee(Appointment appointment, DateTime now)
    {
        TimeSpan timeLeft = appointment.Slot.Start - now;

        if (timeLeft.TotalHours < FreeCancellationHours)
        {
            return new Money(appointment.Price.Amount * FeeRate);
        }

        return new Money(0m);
    }
}