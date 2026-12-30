using EduHub.Ch02.Abstractions;

namespace EduHub.Ch02.Logging;

public sealed class ConsoleLogger : IAppLogger
{
    public void Info(string message) => Console.WriteLine($"[INFO] {message}");
    public void Warn(string message) => Console.WriteLine($"[WARN] {message}");
}