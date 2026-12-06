using ClinicFlow.Core.Appointments;
using ClinicFlow.Core.Cancellation;
using ClinicFlow.Core.Persistence;
using ClinicFlow.Core.Pricing;
using ClinicFlow.Core.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Time.Testing;

namespace ClinicFlow.Core.Tests;

public class AppointmentServiceTests
{
    // Testlerdeki "şu an": 7 Aralık 2026 Pazartesi 08:00.
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 7, 8, 0, 0, TimeSpan.Zero);

    // Ertesi gün (Salı) 10:00 → "şu an"dan 26 saat sonra.
    private static readonly DateTime TuesdayTen = new DateTime(2026, 12, 8, 10, 0, 0);

    private readonly InMemoryAppointmentStore _store;
    private readonly FakeTimeProvider _timeProvider;
    private readonly FakeNotificationSender _notificationSender;
    private readonly AppointmentService _service;
    
    // xUnit her test için bu sınıfın YENİ bir örneğini oluşturur: her test temiz bir depo ve saatle başlar.
    public AppointmentServiceTests()
    {
        _store = new InMemoryAppointmentStore();
        _timeProvider = new FakeTimeProvider(Now);
        _notificationSender = new FakeNotificationSender();

        var pricingStrategies = new List<IPricingStrategy>
        {
            new FirstVisitPricing(),
            new ControlPricing(),
            new OnlinePricing(),
            new HomeVisitPricing()
        };

        _service = new AppointmentService(
            _store,
            _timeProvider,
            _notificationSender,
            NullLogger<AppointmentService>.Instance,
            pricingStrategies,
            new StandardCancellationPolicy()
            );   // log'ları hiçbir yere yazmayan hazır logger
    }
    
    [Fact]
    public void Book_ValidRequest_SavesAppointmentAndNotifiesPatient()
    {
        string result = _service.Book(1, "ali@mail.com", TuesdayTen, "First");

        Assert.Equal("OK", result);

        Appointment saved = Assert.Single(_store.GetAll());
        Assert.Equal(1500m, saved.Price);
        Assert.Equal(AppointmentStatus.Scheduled, saved.Status);

        SentNotification notification = Assert.Single(_notificationSender.Sent);
        Assert.Equal("ali@mail.com", notification.To);
        Assert.Equal("Randevunuz alındı", notification.Subject);
    }

    [Fact]
    public void Book_HomeVisit_Costs2000()
    {
        string result = _service.Book(1, "ali@mail.com", TuesdayTen, "HomeVisit");

        Assert.Equal("OK", result);
        Appointment saved = Assert.Single(_store.GetAll());
        Assert.Equal(2000m, saved.Price);
    }
    
    [Fact]
    public void Book_SlotAlreadyTaken_ReturnsDoctorBusy()
    {
        _service.Book(1, "ali@mail.com", TuesdayTen, "First");

        string result = _service.Book(1, "ayse@mail.com", TuesdayTen, "Control");

        Assert.Equal("Doktor bu saatte dolu", result);
        Assert.Single(_store.GetAll());
    }

    [Fact]
    public void Book_OutsideWorkingHours_ReturnsOutOfHours()
    {
        DateTime tuesdayEvening = new DateTime(2026, 12, 8, 18, 0, 0);

        string result = _service.Book(1, "ali@mail.com", tuesdayEvening, "First");

        Assert.Equal("Mesai dışı", result);
        Assert.Empty(_store.GetAll());
        Assert.Empty(_notificationSender.Sent);
    }

    [Fact]
    public void Book_InThePast_ReturnsPastDateError()
    {
        DateTime lastFriday = new DateTime(2026, 12, 4, 10, 0, 0);

        string result = _service.Book(1, "ali@mail.com", lastFriday, "First");

        Assert.Equal("Geçmişe randevu alınamaz", result);
        Assert.Empty(_store.GetAll());
    }

    [Theory]
    [InlineData(12)]   // 12 Aralık 2026 Cumartesi
    [InlineData(13)]   // 13 Aralık 2026 Pazar
    public void Book_OnWeekend_ReturnsWeekendError(int day)
    {
        DateTime weekendSlot = new DateTime(2026, 12, day, 10, 0, 0);

        string result = _service.Book(1, "ali@mail.com", weekendSlot, "First");

        Assert.Equal("Hafta sonu randevu alınamaz", result);
        Assert.Empty(_store.GetAll());
    }

    [Fact]
    public void Book_StartWithSeconds_ReturnsSlotError()
    {
        DateTime tuesdayTenAndFifteenSeconds = new DateTime(2026, 12, 8, 10, 0, 15);

        string result = _service.Book(1, "ali@mail.com", tuesdayTenAndFifteenSeconds, "First");

        Assert.Equal("Randevular 30 dakikalık slotlara alınır", result);
        Assert.Empty(_store.GetAll());
    }
    
    [Fact]
    public void Cancel_LessThan24HoursBefore_ChargesHalfPrice()
    {
        _service.Book(1, "ali@mail.com", TuesdayTen, "First");   // 1.500 TL
        _timeProvider.Advance(TimeSpan.FromHours(4));            // saat 12:00 oldu → randevuya 22 saat kaldı

        string result = _service.Cancel(1);

        Assert.Equal("OK", result);
        Appointment? cancelled = _store.GetById(1);
        Assert.NotNull(cancelled);
        Assert.Equal(AppointmentStatus.Cancelled, cancelled.Status);
        Assert.Equal(750m, cancelled.CancellationFee);
    }

    [Fact]
    public void Cancel_MoreThan24HoursBefore_ChargesNothing()
    {
        _service.Book(1, "ali@mail.com", TuesdayTen, "First");   // randevuya 26 saat var

        _service.Cancel(1);

        Appointment? cancelled = _store.GetById(1);
        Assert.NotNull(cancelled);
        Assert.Equal(0m, cancelled.CancellationFee);
    }

    [Fact]
    public void Cancel_CompletedAppointment_IsRejected()
    {
        _service.Book(1, "ali@mail.com", TuesdayTen, "First");
        Appointment? appointment = _store.GetById(1);
        Assert.NotNull(appointment);
        appointment.Status = AppointmentStatus.Completed;   // randevu yapılmış gibi davranıyoruz

        string result = _service.Cancel(1);

        Assert.Equal("Yalnızca planlanmış randevu iptal edilebilir", result);
        Assert.Equal(AppointmentStatus.Completed, appointment.Status);
        Assert.Equal(0m, appointment.CancellationFee);
        Assert.Single(_notificationSender.Sent);   // yalnızca "alındı" bildirimi var, "iptal" gitmedi
    }
}