using ClinicFlow.Domain.Cancellation;
using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.ValueObjects;

namespace ClinicFlow.Domain.Appointments;

public class Appointment
{
    public int Id { get; private set; }
    public int DoctorId { get; private set; }
    public int PatientId { get; private set; }
    public TimeSlot Slot { get; private set; } = null!;
    public AppointmentType Type { get; private set; }
    public Money Price { get; private set; } = null!;
    public Money CancellationFee { get; private set; } = new Money(0m);
    public AppointmentStatus Status { get; private set; } = AppointmentStatus.Scheduled;

    // Dışarıdan "new Appointment()" yazılamaz. EF Core, kaydı okurken bunu kullanabilir.
    private Appointment()
    {
    }

    // Yeni randevu oluşturmanın tek yolu.
    public static Appointment Schedule(
        int doctorId,
        int patientId,
        TimeSlot slot,
        AppointmentType type,
        Money price,
        DateTime now)
    {
        if (slot.Start < now) throw new DomainException("Geçmişe randevu alınamaz");

        return new Appointment
        {
            DoctorId = doctorId,
            PatientId = patientId,
            Slot = slot,
            Type = type,
            Price = price
        };
    }

    public void Cancel(ICancellationPolicy policy, DateTime now)
    {
        EnsureScheduled();

        CancellationFee = policy.CalculateFee(this, now);
        Status = AppointmentStatus.Cancelled;
    }

    public void Complete()
    {
        EnsureScheduled();

        Status = AppointmentStatus.Completed;
    }

    public void MarkNoShow()
    {
        EnsureScheduled();

        Status = AppointmentStatus.NoShow;
    }

    private void EnsureScheduled()
    {
        if (Status != AppointmentStatus.Scheduled)
        {
            throw new DomainException("Yalnızca planlanmış randevu değiştirilebilir");
        }
    }
}