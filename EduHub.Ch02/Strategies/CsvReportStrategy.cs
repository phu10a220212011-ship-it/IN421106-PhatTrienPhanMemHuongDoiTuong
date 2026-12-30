using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Strategies;

public sealed class CsvReportStrategy : IReportStrategy
{
    public string Name => "CSV";

    public string Render(IReadOnlyList<ClubStat> stats)
    {
        var lines = stats.Select(s => $"\"{s.ClubName}\",{s.Members},{s.Events},{s.Registered},{s.CheckedIn}");
        return "Club,Members,Events,Registered,CheckedIn\n" + string.Join("\n", lines);
    }
}