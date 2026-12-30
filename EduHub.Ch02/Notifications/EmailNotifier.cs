using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Notifications;

public sealed class EmailNotifier(INotificationService notifier, IMemberRepository members) : IEventObserver
{
    public void OnEventCreated(Event ev, Club club)
    {
        foreach (var memberId in club.MemberIds)
        {
            var member = members.GetById(memberId);
            if (member is not null && !string.IsNullOrWhiteSpace(member.Email))
                notifier.Send(member.Email, $"New event '{ev.Title}'");
        }
    }
}