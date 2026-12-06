using ClinicFlow.Core;
using ClinicFlow.Core.Appointments;
using ClinicFlow.Core.Cancellation;
using ClinicFlow.Core.Notifications;
using ClinicFlow.Core.Persistence;
using ClinicFlow.Core.Pricing;
using Microsoft.Extensions.Logging;

// --- Bağımlılıkları oluşturup birbirine bağladığımız yer (composition root) ---
// "using" sayesinde program bitince factory kapanır ve bekleyen log satırları ekrana basılır.
using ILoggerFactory loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());


var store = new InMemoryAppointmentStore();

// Yeni muayene türü = yeni bir sınıf + bu listeye tek satır.
var pricingStrategies = new List<IPricingStrategy>
{
    new FirstVisitPricing(),
    new ControlPricing(),
    new OnlinePricing(),
    new HomeVisitPricing(),
};
var service = new AppointmentService
    (store,
    TimeProvider.System,
    new ConsoleNotificationSender(),
    loggerFactory.CreateLogger<AppointmentService>(),
    pricingStrategies,
    new StandardCancellationPolicy());

// 3 gün sonrası saat 10:00 → iptal edilirse randevuya 24 saatten fazla vardır
DateTime normalDay = DateTime.Today.AddDays(3);
while (normalDay.DayOfWeek == DayOfWeek.Saturday || normalDay.DayOfWeek == DayOfWeek.Sunday)
{
    normalDay = normalDay.AddDays(1);
}
DateTime normalSlot = normalDay.AddHours(10);

// Bir sonraki cumartesi 10:00 → hafta sonu, normalde reddedilmeli
DateTime saturday = DateTime.Today.AddDays(1);
while (saturday.DayOfWeek != DayOfWeek.Saturday)
{
    saturday = saturday.AddDays(1);
}
DateTime saturdaySlot = saturday.AddHours(10);

Console.WriteLine($"1) Normal randevu      : {service.Book(1, "ali@mail.com", normalSlot, "First")}");
Console.WriteLine($"2) Aynı slot tekrar    : {service.Book(1, "ayse@mail.com", normalSlot, "Control")}");
Console.WriteLine($"3) Geçmiş tarih        : {service.Book(1, "ali@mail.com", DateTime.Today.AddDays(-1).AddHours(10), "First")}");
Console.WriteLine($"4) Mesai dışı (18:00)  : {service.Book(1, "ali@mail.com", normalDay.AddHours(18), "First")}");
Console.WriteLine($"5) Cumartesi           : {service.Book(2, "veli@mail.com", saturdaySlot, "Online")}");
Console.WriteLine($"6) İptal (Id=1)        : {service.Cancel(1)}");
Console.WriteLine($"7) Aynı iptal tekrar   : {service.Cancel(1)}");
Console.WriteLine($"8) İptal sonrası slot  : {service.Book(1, "ayse@mail.com", normalSlot, "Control")}");
Console.WriteLine($"9) Bilinmeyen tür      : {service.Book(3, "can@mail.com", normalSlot, "Surgery")}");
Console.WriteLine($"10) Ev ziyareti        : {service.Book(3, "can@mail.com", normalDay.AddHours(11), "HomeVisit")}");

Console.WriteLine();
Console.WriteLine("Kayıtlı randevular:");
foreach (Appointment a in store.GetAll())
{
    Console.WriteLine($"  #{a.Id} Doktor:{a.DoctorId} {a.Start:dd.MM.yyyy ddd HH:mm} {a.Type} {a.Price} TL Durum:{a.Status} İptal ücreti:{a.CancellationFee} TL");
}