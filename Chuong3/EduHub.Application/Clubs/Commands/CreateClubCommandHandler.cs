
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs.Commands;

public class CreateClubCommandHandler
{
    private readonly IClubRepository _repository;

    public CreateClubCommandHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    public async Task<Club> HandleAsync(
        CreateClubCommand command,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.Name))
            throw new ArgumentException(
                "Tên câu lạc bộ không được để trống.");

        if (command.Name.Trim().Length > 50)
            throw new ArgumentException(
                "Tên câu lạc bộ không được quá 50 ký tự.");

        var club = Club.Create(
            command.Name.Trim(),
            command.Description
        );

        await _repository.AddAsync(club, ct);

        return club;
    }
}
