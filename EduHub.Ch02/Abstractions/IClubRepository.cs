using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;


public interface IClubRepository : IClubReader
{
    void Add(Club club);
}