using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Strategies;

public sealed class ConsoleReportStrategy : IReportStrategy
{
    public string Name => "Console";

    public string Render(IReadOnlyList<ClubStat> stats) =>
        string.Join(
            Environment.NewLine,
            stats.Select(s => $"Club: {s.ClubName} | Members: {s.Members} | Events: {s.Events} | Reg: {s.Registered} | CheckIn: {s.CheckedIn}"));
}