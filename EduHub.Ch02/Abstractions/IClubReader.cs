using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

public interface IClubReader
{
    IReadOnlyList<Club> GetAll();
    Club? GetById(Guid id);
}