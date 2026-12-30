using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

public interface IClubService
{
    Club CreateClub(string name, string description, string presidentEmail);
    Member AddMember(Guid clubId, string name, string email);
    IReadOnlyList<Club> GetClubs();
}