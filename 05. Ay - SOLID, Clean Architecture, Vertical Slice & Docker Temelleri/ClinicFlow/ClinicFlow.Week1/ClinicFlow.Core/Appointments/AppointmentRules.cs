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
        if (start.Hour < OpeningHour || start.Hour >= ClosingHour) return "Mesai dışı";
        if (start.Minute % SlotMinutes != 0) return "Randevular 30 dakikalık slotlara alınır";

        return null;
    }
}
