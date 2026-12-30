using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Notifications;

public sealed class LogNotifier(IAppLogger logger) : IEventObserver
{
    public void OnEventCreated(Event ev, Club club) =>
        logger.Info($"[LOG] Event created: '{ev.Title}' ({club.Name})");
}