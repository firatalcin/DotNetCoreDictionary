using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.ValueObjects;

namespace ClinicFlow.UnitTests.Domain;

public class ValueObjectTests
{
    // ---------- Money ----------

    [Fact]
    public void Money_NegativeAmount_Throws()
    {
        DomainException exception = Assert.Throws<DomainException>(() => new Money(-1m));

        Assert.Equal("Tutar eksi olamaz", exception.Message);
    }

    [Fact]
    public void Money_SameAmount_AreEqual()
    {
        Assert.Equal(new Money(750m), new Money(750m));
    }

    // ---------- Email ----------

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("ali")]
    [InlineData("@mail.com")]
    [InlineData("ali@")]
    [InlineData("Ali <ali@mail.com>")]
    public void Email_InvalidValue_Throws(string value)
    {
        Assert.Throws<DomainException>(() => new Email(value));
    }

    [Fact]
    public void Email_DifferentCasingAndSpaces_AreEqual()
    {
        Assert.Equal(new Email("ali@mail.com"), new Email("  Ali@Mail.com "));
    }

    // ---------- TimeSlot ----------

    [Theory]
    [InlineData(9, 0)]     // günün ilk slotu
    [InlineData(16, 30)]   // günün son slotu, 17:00'de biter
    public void TimeSlot_WithinWorkingHours_IsCreated(int hour, int minute)
    {
        // 8 Aralık 2026 Salı
        DateTime start = new DateTime(2026, 12, 8, hour, minute, 0);

        TimeSlot slot = new TimeSlot(start);

        Assert.Equal(start, slot.Start);
        Assert.Equal(start.AddMinutes(30), slot.End);
    }

    [Theory]
    [InlineData(8, 30)]
    [InlineData(17, 0)]
    public void TimeSlot_OutsideWorkingHours_Throws(int hour, int minute)
    {
        DateTime start = new DateTime(2026, 12, 8, hour, minute, 0);

        DomainException exception = Assert.Throws<DomainException>(() => new TimeSlot(start));

        Assert.Equal("Mesai dışı", exception.Message);
    }

    [Theory]
    [InlineData(12)]   // 12 Aralık 2026 Cumartesi
    [InlineData(13)]   // 13 Aralık 2026 Pazar
    public void TimeSlot_OnWeekend_Throws(int day)
    {
        DateTime start = new DateTime(2026, 12, day, 10, 0, 0);

        DomainException exception = Assert.Throws<DomainException>(() => new TimeSlot(start));

        Assert.Equal("Hafta sonu randevu alınamaz", exception.Message);
    }

    [Theory]
    [InlineData(15, 0)]   // 10:15:00
    [InlineData(0, 15)]   // 10:00:15
    public void TimeSlot_NotOnSlotBoundary_Throws(int minute, int second)
    {
        DateTime start = new DateTime(2026, 12, 8, 10, minute, second);

        DomainException exception = Assert.Throws<DomainException>(() => new TimeSlot(start));

        Assert.Equal("Randevular 30 dakikalık slotlara alınır", exception.Message);
    }
}