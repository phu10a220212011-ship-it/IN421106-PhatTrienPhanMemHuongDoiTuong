using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

public interface IReportService
{
    string Generate(IReportStrategy strategy);
}