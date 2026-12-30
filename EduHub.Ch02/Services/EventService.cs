using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

public sealed class EventService(
    IEventRepository events,
    IClubReader clubs,
    IAppLogger logger) : IEventService
{
    private readonly List<IEventObserver> _observers = [];

    public void Subscribe(IEventObserver observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Unsubscribe(IEventObserver observer) => _observers.Remove(observer);

    public Event CreateEvent(Guid clubId, string title, DateTime date)
    {
        var club = clubs.GetById(clubId) ?? throw new KeyNotFoundException("Club not found.");
        var ev = new Event { ClubId = clubId, Title = title, Date = date };
        events.Add(ev);
        logger.Info($"Event '{ev.Title}' scheduled for club '{club.Name}'.");

        foreach (var observer in _observers.ToList())
            observer.OnEventCreated(ev, club);

        return ev;
    }

    public void Register(Guid eventId, Guid memberId)
    {
        var ev = events.GetById(eventId) ?? throw new KeyNotFoundException("Event not found.");
        ev.Register(memberId);
    }

    public void CheckIn(Guid eventId, Guid memberId)
    {
        var ev = events.GetById(eventId) ?? throw new KeyNotFoundException("Event not found.");
        ev.CheckIn(memberId);
    }
}