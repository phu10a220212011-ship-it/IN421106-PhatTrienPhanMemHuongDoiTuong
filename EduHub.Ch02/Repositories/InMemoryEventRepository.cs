using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

public sealed class InMemoryEventRepository : IEventRepository
{
    private readonly List<Event> _events = [];

    public void Add(Event ev) => _events.Add(ev);
    public Event? GetById(Guid id) => _events.FirstOrDefault(e => e.Id == id);
    public IReadOnlyList<Event> GetByClub(Guid clubId) => _events.Where(e => e.ClubId == clubId).ToList();
    public IReadOnlyList<Event> GetAll() => _events.AsReadOnly();
}