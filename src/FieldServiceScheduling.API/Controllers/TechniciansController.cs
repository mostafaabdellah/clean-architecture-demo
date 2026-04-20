using FieldServiceScheduling.Domain.Aggregates;
using FieldServiceScheduling.Domain.Ports;
using Microsoft.AspNetCore.Mvc;

namespace FieldServiceScheduling.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TechniciansController(ITechnicianRepository repository) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TechnicianDto>>> GetAll(CancellationToken ct)
    {
        var technicians = await repository.GetAllAsync(ct);
        return Ok(technicians.Select(TechnicianDto.From));
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<ActionResult<TechnicianDto>> Create(
        [FromBody] CreateTechnicianRequest request,
        CancellationToken ct)
    {
        var technician = Technician.Create(request.FullName, request.Email, request.Skills);
        await repository.AddAsync(technician, ct);
        return CreatedAtAction(
            nameof(GetAll),
            TechnicianDto.From(technician));
    }
}

public sealed record CreateTechnicianRequest(
    string FullName,
    string Email,
    IEnumerable<string> Skills);

public sealed record TechnicianDto(
    Guid Id,
    string FullName,
    string Email,
    IReadOnlyList<string> Skills,
    string Status)
{
    public static TechnicianDto From(Technician t) =>
        new(t.Id.Value, t.FullName, t.Email, t.Skills, t.Status.ToString());
}
