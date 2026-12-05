using ClinicFlow.Core.Appointments;
using ClinicFlow.Core.Notifications;
using ClinicFlow.Core.Persistence;
using ClinicFlow.Core.Pricing;
using Microsoft.Extensions.Logging;

namespace ClinicFlow.Core;

public class AppointmentService
{
    // ← static List gitti. Yerine dışarıdan verilen depo geldi.
    private readonly IAppointmentStore _store;
    private readonly TimeProvider _timeProvider;
    private readonly IEnumerable<IPricingStrategy>  _pricingStrategies;
    private readonly INotificationSender _notificationSender;
    private readonly ILogger<AppointmentService> _logger;

    public AppointmentService(IAppointmentStore store, TimeProvider timeProvider, INotificationSender notificationSender, ILogger<AppointmentService> logger,  IEnumerable<IPricingStrategy> pricingStrategies)
    {
        _store = store;
        _timeProvider = timeProvider;
        _notificationSender = notificationSender;
        _logger = logger;
        _pricingStrategies = pricingStrategies;
    }

    public string Book(int doctorId, string patientEmail, DateTime start, string type)
    {
        DateTime now = _timeProvider.GetLocalNow().DateTime;

        string? error = AppointmentRules.Validate(patientEmail, start, now);
        if (error != null) return error;

        if (_store.IsSlotTaken(doctorId, start)) return "Doktor bu saatte dolu";

        IPricingStrategy? pricing = _pricingStrategies.FirstOrDefault(s => s.Type == type);
        if (pricing == null) return "Bilinmeyen muayene türü";
        decimal price = pricing.CalculatePrice();

        var appointment = new Appointment
        {
            DoctorId = doctorId,
            PatientEmail = patientEmail,
            Start = start,
            Type = type,
            Price = price,
            Status = AppointmentStatus.Scheduled
        };
        _store.Add(appointment);

        _notificationSender.Send(patientEmail, "Randevunuz alındı", $"{start} - {price} TL");
        _logger.LogInformation("Randevu {AppointmentId} oluşturuldu", appointment.Id);


        return "OK";
    }

    public string Cancel(int appointmentId)
    {
        var a = _store.GetById(appointmentId);   // ← DEĞİŞTİ
        if (a == null) return "Bulunamadı";
        if (a.Status == AppointmentStatus.Completed) return "Tamamlanmış randevu iptal edilemez";

        if ((a.Start - DateTime.Now).TotalHours < 24)
            a.CancellationFee = a.Price * 0.5m;

        a.Status = AppointmentStatus.Cancelled;
        // new SmtpClient("smtp.clinic.local").Send("noreply@clinic.local", a.PatientEmail,
        //     "Randevunuz iptal edildi", $"İptal ücreti: {a.CancellationFee} TL");
        return "OK";
    }
}
