namespace ClinicFlow.Core.Notifications;

// Gerçek e-posta göndermez, mesajı console'a yazar. Geliştirme ve deneme için yeterli.
public class ConsoleNotificationSender : INotificationSender
{
    public void Send(string to, string subject, string body)
    {
        Console.WriteLine($"[BİLDİRİM] Kime: {to} | Konu: {subject} | {body}");
    }
}