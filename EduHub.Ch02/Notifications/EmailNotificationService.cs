using EduHub.Ch02.Abstractions;

namespace EduHub.Ch02.Notifications;

public sealed class EmailNotificationService : INotificationService
{
    public void Send(string to, string message) =>
        Console.WriteLine($"[EMAIL] to {to}: {message}");
}