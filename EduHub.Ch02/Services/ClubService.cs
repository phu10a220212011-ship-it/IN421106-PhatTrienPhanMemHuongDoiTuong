using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

public sealed class ClubService(
    IClubRepository clubs,
    IMemberRepository members,
    INotificationService notifier,
    IAppLogger logger) : IClubService
{
    public Club CreateClub(string name, string description, string presidentEmail)
    {
        var club = Club.Create(name, description);
        clubs.Add(club);
        logger.Info($"Club created: {club.Name}");
        notifier.Send(presidentEmail, $"Club '{club.Name}' created.");
        return club;
    }

    public Member AddMember(Guid clubId, string name, string email)
    {
        var club = clubs.GetById(clubId) ?? throw new KeyNotFoundException("Club not found.");
        var member = new Member { Name = name, Email = email };
        members.Add(member);
        club.AddMember(member.Id);
        return member;
    }

    public IReadOnlyList<Club> GetClubs() => clubs.GetAll();
}