using ClinicFlow.Domain.Appointments;
using ClinicFlow.Domain.Cancellation;
using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.ValueObjects;

namespace ClinicFlow.UnitTests.Domain;

public class AppointmentTests
{
    // Testlerdeki "şu an": 7 Aralık 2026 Pazartesi 08:00.
    private static readonly DateTime Now = new DateTime(2026, 12, 7, 8, 0, 0);

    // Ertesi gün (Salı) 10:00 → "şu an"dan 26 saat sonra.
    private static readonly DateTime TuesdayTen = new DateTime(2026, 12, 8, 10, 0, 0);

    private readonly ICancellationPolicy _policy = new StandardCancellationPolicy();

    [Fact]
    public void Schedule_ValidData_CreatesScheduledAppointment()
    {
        Appointment appointment = ScheduleAt(TuesdayTen);

        Assert.Equal(AppointmentStatus.Scheduled, appointment.Status);
        Assert.Equal(TuesdayTen, appointment.Slot.Start);
        Assert.Equal(new Money(1500m), appointment.Price);
        Assert.Equal(new Money(0m), appointment.CancellationFee);
    }

    [Fact]
    public void Complete_ScheduledAppointment_BecomesCompleted()
    {
        Appointment appointment = ScheduleAt(TuesdayTen);

        appointment.Complete();

        Assert.Equal(AppointmentStatus.Completed, appointment.Status);
    }

    [Fact]
    public void MarkNoShow_ScheduledAppointment_BecomesNoShow()
    {
        Appointment appointment = ScheduleAt(TuesdayTen);

        appointment.MarkNoShow();

        Assert.Equal(AppointmentStatus.NoShow, appointment.Status);
    }

    [Fact]
    public void Cancel_ScheduledAppointment_BecomesCancelled()
    {
        Appointment appointment = ScheduleAt(TuesdayTen);

        appointment.Cancel(_policy, Now);

        Assert.Equal(AppointmentStatus.Cancelled, appointment.Status);
    }

    [Fact]
    public void CompletedAppointment_CannotBeChanged()
    {
        Appointment appointment = ScheduleAt(TuesdayTen);
        appointment.Complete();

        AssertCannotBeChanged(appointment);
    }

    [Fact]
    public void NoShowAppointment_CannotBeChanged()
    {
        Appointment appointment = ScheduleAt(TuesdayTen);
        appointment.MarkNoShow();

        AssertCannotBeChanged(appointment);
    }

    [Fact]
    public void CancelledAppointment_CannotBeChanged()
    {
        Appointment appointment = ScheduleAt(TuesdayTen);
        appointment.Cancel(_policy, Now);

        AssertCannotBeChanged(appointment);
    }

    // ---------- Yardımcı metotlar ----------

    private static Appointment ScheduleAt(DateTime start)
    {
        return Appointment.Schedule(
            doctorId: 1,
            patientId: 1,
            slot: new TimeSlot(start),
            type: AppointmentType.First,
            price: new Money(1500m),
            now: Now);
    }

    // Üç değişikliğin de reddedildiğini ve durumun aynı kaldığını kontrol eder.
    private void AssertCannotBeChanged(Appointment appointment)
    {
        AppointmentStatus statusBefore = appointment.Status;

        Assert.Throws<DomainException>(() => appointment.Complete());
        Assert.Throws<DomainException>(() => appointment.MarkNoShow());
        Assert.Throws<DomainException>(() => appointment.Cancel(_policy, Now));

        Assert.Equal(statusBefore, appointment.Status);
    }
}