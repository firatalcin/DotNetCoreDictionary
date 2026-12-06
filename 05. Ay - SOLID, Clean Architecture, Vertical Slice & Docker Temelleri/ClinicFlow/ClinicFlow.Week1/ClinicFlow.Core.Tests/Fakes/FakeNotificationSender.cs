using ClinicFlow.Core.Notifications;

namespace ClinicFlow.Core.Tests.Fakes;

// Gönderilen bildirimleri bir yere göndermez, listeye kaydeder. Test "ne gönderildi?" diye bu listeye bakar.
public class FakeNotificationSender : INotificationSender
{
    public List<SentNotification> Sent { get; } = new();

    public void Send(string to, string subject, string body)
    {
        Sent.Add(new SentNotification(to, subject, body));
    }
}

// Tek bir bildirimin kaydı.
public record SentNotification(string To, string Subject, string Body);