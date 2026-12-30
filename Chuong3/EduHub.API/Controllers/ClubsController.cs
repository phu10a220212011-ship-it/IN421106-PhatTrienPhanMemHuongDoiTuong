
using Microsoft.AspNetCore.Mvc;
using EduHub.Application.Clubs.Commands;
using EduHub.Application.Clubs.Queries;
using EduHub.Domain.Entities;

namespace EduHub.API.Controllers;

[ApiController]
[Route("api/clubs")]
public class ClubsController : ControllerBase
{
    private readonly GetClubsQueryHandler _getClubsHandler;
    private readonly GetClubByIdQueryHandler _getClubByIdHandler;
    private readonly CreateClubCommandHandler _createClubHandler;
    private readonly DeleteClubCommandHandler _deleteClubHandler;

    public ClubsController(
        GetClubsQueryHandler getClubsHandler,
        GetClubByIdQueryHandler getClubByIdHandler,
        CreateClubCommandHandler createClubHandler,
        DeleteClubCommandHandler deleteClubHandler)
    {
        _getClubsHandler = getClubsHandler;
        _getClubByIdHandler = getClubByIdHandler;
        _createClubHandler = createClubHandler;
        _deleteClubHandler = deleteClubHandler;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var clubs = await _getClubsHandler.HandleAsync(
            new GetClubsQuery(), ct);

        return Ok(clubs);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id, CancellationToken ct)
    {
        var club = await _getClubByIdHandler.HandleAsync(
            new GetClubByIdQuery(id), ct);

        return club is null ? NotFound() : Ok(club);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateClubRequest request,
        CancellationToken ct)
    {
        try
        {
            var command = new CreateClubCommand(
                request.Name, request.Description);

            var club = await _createClubHandler.HandleAsync(
                command, ct);

            return CreatedAtAction(
                nameof(GetById),
                new { id = club.Id },
                club);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id, CancellationToken ct)
    {
        try
        {
            await _deleteClubHandler.HandleAsync(
                new DeleteClubCommand(id), ct);

            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}

public record CreateClubRequest(
    string Name,
    string Description);
