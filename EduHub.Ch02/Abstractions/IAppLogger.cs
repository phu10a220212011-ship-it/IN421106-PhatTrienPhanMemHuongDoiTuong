namespace EduHub.Ch02.Abstractions;

public interface IAppLogger
{
    void Info(string message);
    void Warn(string message);
}