
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs.Commands;

public class DeleteClubCommandHandler
{
    private readonly IClubRepository _repository;

    public DeleteClubCommandHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    public async Task HandleAsync(
        DeleteClubCommand command,
        CancellationToken ct = default)
    {
        var club = await _repository.GetByIdAsync(command.Id, ct);

        if (club is null)
            throw new KeyNotFoundException("Không tìm thấy câu lạc bộ.");

        await _repository.DeleteAsync(command.Id, ct);
    }
}
