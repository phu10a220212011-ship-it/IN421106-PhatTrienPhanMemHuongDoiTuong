using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

public interface IEventRepository
{
    void Add(Event ev);
    Event? GetById(Guid id);
    IReadOnlyList<Event> GetByClub(Guid clubId);
    IReadOnlyList<Event> GetAll();
}