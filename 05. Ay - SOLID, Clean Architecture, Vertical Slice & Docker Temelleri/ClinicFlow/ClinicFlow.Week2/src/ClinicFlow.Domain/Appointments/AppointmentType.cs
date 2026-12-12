namespace ClinicFlow.Domain.Appointments;

// 1'den başlıyor: tür gönderilmeyen bir istek 0 olur ve hiçbir türe denk gelmez.
public enum AppointmentType
{
    First = 1,
    Control = 2,
    Online = 3,
    HomeVisit = 4
}