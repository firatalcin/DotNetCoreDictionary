using ClinicFlow.Core.Appointments;

namespace ClinicFlow.Core.Cancellation;

// Standart politika: randevuya 24 saatten az kala iptal edilirse ücretin %50'si kesilir.
public class StandardCancellationPolicy : ICancellationPolicy
{
    private const int FreeCancellationHours = 24;
    private const decimal FeeRate = 0.5m;

    public decimal CalculateFee(Appointment appointment, DateTime now)
    {
        TimeSpan timeLeft = appointment.Start - now;

        if (timeLeft.TotalHours < FreeCancellationHours)
        {
            return appointment.Price * FeeRate;
        }

        return 0m;
    }
}