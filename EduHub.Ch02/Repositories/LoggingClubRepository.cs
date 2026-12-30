using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

public sealed class LoggingClubRepository(IClubRepository inner, IAppLogger logger) : IClubRepository
{
    public void Add(Club club)
    {
        logger.Info($"[repo] Add club '{club.Name}'");
        inner.Add(club);
    }

    public IReadOnlyList<Club> GetAll() => inner.GetAll();
    public Club? GetById(Guid id) => inner.GetById(id);
}