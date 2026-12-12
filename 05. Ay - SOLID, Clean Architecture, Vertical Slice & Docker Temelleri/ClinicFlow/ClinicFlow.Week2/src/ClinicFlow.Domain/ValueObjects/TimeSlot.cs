using ClinicFlow.Domain.Common;

namespace ClinicFlow.Domain.ValueObjects;

// Kliniğin mesai saatleri içindeki 30 dakikalık bir randevu aralığı.
public record TimeSlot
{
    private const int OpeningHour = 9;
    private const int ClosingHour = 17;
    private const int SlotMinutes = 30;

    public DateTime Start { get; }

    // Saklanmaz, her okunduğunda Start'tan hesaplanır.
    public DateTime End => Start.AddMinutes(SlotMinutes);

    public TimeSlot(DateTime start)
    {
        if (IsWeekend(start)) throw new DomainException("Hafta sonu randevu alınamaz");
        if (start.Hour < OpeningHour || start.Hour >= ClosingHour) throw new DomainException("Mesai dışı");
        if (!IsOnSlotBoundary(start)) throw new DomainException("Randevular 30 dakikalık slotlara alınır");

        Start = start;
    }

    private static bool IsWeekend(DateTime date)
    {
        return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
    }

    // Gece yarısından bu yana geçen süre, 30 dakikanın tam katı mı? (10:00:15 geçersizdir)
    private static bool IsOnSlotBoundary(DateTime start)
    {
        TimeSpan slotLength = TimeSpan.FromMinutes(SlotMinutes);
        return start.TimeOfDay.Ticks % slotLength.Ticks == 0;
    }
}