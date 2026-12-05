using ClinicFlow.Core.Appointments;
using ClinicFlow.Core.Persistence;

namespace ClinicFlow.Core;

public class AppointmentManager
{
    // ← static List gitti. Yerine dışarıdan verilen depo geldi.
    private readonly IAppointmentStore _store;

    public AppointmentManager(IAppointmentStore store)
    {
        _store = store;
    }

    public string Book(int doctorId, string patientEmail, DateTime start, string type)
    {
        string? error = AppointmentRules.Validate(patientEmail, start, DateTime.Now);
        if (error != null) return error;

        if (_store.IsSlotTaken(doctorId, start)) return "Doktor bu saatte dolu";

        decimal price;
        switch (type)
        {
            case "First": price = 1500; break;
            case "Control": price = 750; break;
            case "Online": price = 1000; break;
            default: return "Bilinmeyen muayene türü";
        }

        var appointment = new Appointment
        {
            DoctorId = doctorId,
            PatientEmail = patientEmail,
            Start = start,
            Type = type,
            Price = price,
            Status = AppointmentStatus.Scheduled
        };
        _store.Add(appointment);   // ← DEĞİŞTİ


        // var smtp = new SmtpClient("smtp.clinic.local");
        // smtp.Send("noreply@clinic.local", patientEmail, "Randevunuz alındı", $"{start} - {price} TL");
        File.AppendAllText("log.txt", $"{DateTime.Now}: Randevu {appointment.Id} oluşturuldu\n");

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
