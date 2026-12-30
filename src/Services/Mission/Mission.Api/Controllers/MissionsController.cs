using Microsoft.AspNetCore.Mvc;
using Mission.Application.Missions.Commands.ChangeMissionStatus;
using Mission.Application.Missions.Commands.CreateMission;
using Mission.Application.Missions.Commands.UpdateMission;
using Mission.Application.Missions.Queries.GetMissionById;
using Mission.Application.Missions.Queries.GetMissions;
using Mission.Domain.Enums;

namespace Mission.Api.Controllers;

[ApiController]
[Route("api/missions")]
public sealed class MissionsController : ControllerBase
{
    [HttpGet]
    public Task<object> Get([FromServices] GetMissionsHandler handler, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] MissionStatus? status = null, CancellationToken ct = default)
        => GetResult(handler, new GetMissionsQuery(page, pageSize, status), ct);

    private static async Task<object> GetResult(GetMissionsHandler handler, GetMissionsQuery query, CancellationToken ct)
        => await handler.Handle(query, ct);

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, [FromServices] GetMissionByIdHandler handler, CancellationToken ct)
        => (await handler.Handle(new GetMissionByIdQuery(id), ct)) is { } mission ? Ok(mission) : NotFound();

    [HttpPost]
    public async Task<IActionResult> Create(CreateMissionCommand command, [FromServices] CreateMissionHandler handler, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(command.Title) || string.IsNullOrWhiteSpace(command.Destination)) return BadRequest(new { error = "Title and destination are required." });
        var result = await handler.Handle(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateMissionRequest request, [FromServices] UpdateMissionHandler handler, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Destination)) return BadRequest(new { error = "Title and destination are required." });
        return Ok(await handler.Handle(new UpdateMissionCommand(id, request.Title, request.Description, request.Destination, request.StartDate, request.EndDate), ct));
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, ChangeStatusRequest request, [FromServices] ChangeMissionStatusHandler handler, CancellationToken ct)
        => Ok(await handler.Handle(new ChangeMissionStatusCommand(id, request.Status), ct));

    public sealed record UpdateMissionRequest(string Title, string? Description, string Destination, DateTimeOffset StartDate, DateTimeOffset EndDate);
    public sealed record ChangeStatusRequest(MissionStatus Status);
}
