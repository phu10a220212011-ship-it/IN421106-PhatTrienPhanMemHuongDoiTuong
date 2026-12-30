using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

public sealed class ReportService(IClubReader clubs, IEventRepository events) : IReportService
{
    public string Generate(IReportStrategy strategy)
    {
        var stats = clubs.GetAll().Select(club =>
        {
            var clubEvents = events.GetByClub(club.Id);
            var registered = clubEvents.Sum(e => e.RegisteredMemberIds.Count);
            var checkedIn = clubEvents.Sum(e => e.CheckedInMemberIds.Count);
            return new ClubStat(club.Name, club.MemberIds.Count, clubEvents.Count, registered, checkedIn);
        }).ToList();

        return strategy.Render(stats);
    }
}