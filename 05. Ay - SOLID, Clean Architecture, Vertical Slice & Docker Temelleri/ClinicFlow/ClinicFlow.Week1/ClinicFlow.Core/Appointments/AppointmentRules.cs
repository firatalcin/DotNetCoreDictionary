namespace ClinicFlow.Core.Appointments;

// Randevu girdisinin kurallara uyup uymadığını söyler.
// Hiçbir şeye bağımlı değil: saat bile dışarıdan "now" parametresiyle geliyor.
public static class AppointmentRules
{
    private const int OpeningHour = 9;
    private const int ClosingHour = 17;
    private const int SlotMinutes = 30;

    // Kural ihlali varsa hata mesajını, yoksa null döndürür.
    public static string? Validate(string patientEmail, DateTime start, DateTime now)
    {
        if (!patientEmail.Contains("@")) return "Geçersiz e-posta";
        if (start < now) return "Geçmişe randevu alınamaz";
        if (IsWeekend(start)) return "Hafta sonu randevu alınamaz";
        if (start.Hour < OpeningHour || start.Hour >= ClosingHour) return "Mesai dışı";
        if (!IsOnSlotBoundary(start)) return "Randevular 30 dakikalık slotlara alınır";

        return null;
    }

    private static bool IsWeekend(DateTime date)
    {
        return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
    }

    // Gece yarısından bu yana geçen süre, 30 dakikanın tam katı mı?
    // Yalnızca dakikaya değil, saniye ve milisaniyeye de bakar: 10:00:15 geçersizdir.
    private static bool IsOnSlotBoundary(DateTime start)
    {
        TimeSpan slotLength = TimeSpan.FromMinutes(SlotMinutes);
        return start.TimeOfDay.Ticks % slotLength.Ticks == 0;
    }
}
