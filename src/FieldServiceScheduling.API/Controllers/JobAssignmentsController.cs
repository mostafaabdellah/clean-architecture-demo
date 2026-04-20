using FieldServiceScheduling.Application.Commands.AssignTechnician;
using FieldServiceScheduling.Application.Commands.CompleteJob;
using FieldServiceScheduling.Application.Queries.GetAllJobs;
using FieldServiceScheduling.Application.Queries.GetJobAssignment;
using FieldServiceScheduling.Domain.Aggregates;
using FieldServiceScheduling.Domain.Exceptions;
using FieldServiceScheduling.Domain.Ports;
using FieldServiceScheduling.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FieldServiceScheduling.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class JobAssignmentsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<JobAssignmentDto>>> GetAll(
        CancellationToken ct)
    {
        var result = await mediator.Send(new GetAllJobsQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<JobAssignmentDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetJobAssignmentQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<JobAssignmentDto>> Create(
        [FromBody] CreateJobRequest request,
        [FromServices] IJobAssignmentRepository repository,
        CancellationToken ct)
    {
        var slot = new TimeSlot(request.SlotStart, request.SlotEnd);
        var address = new Address(
            request.Street,
            request.City,
            request.State,
            request.PostalCode);

        var job = JobAssignment.Create(request.Description, address, slot);
        await repository.AddAsync(job, ct);

        var dto = await mediator.Send(new GetJobAssignmentQuery(job.Id.Value), ct);
        return CreatedAtAction(nameof(GetById), new { id = job.Id.Value }, dto);
    }

    [HttpPost("{id:guid}/assign")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AssignTechnicianResult>> AssignTechnician(
        Guid id,
        [FromBody] AssignTechnicianRequest request,
        CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(
                new AssignTechnicianCommand(id, request.TechnicianId), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (TechnicianNotAvailableException ex)
        {
            return Conflict(ex.Message);
        }
        catch (InvalidJobStateException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("{id:guid}/complete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CompleteJobResult>> CompleteJob(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await mediator.Send(new CompleteJobCommand(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidJobStateException ex)
        {
            return Conflict(ex.Message);
        }
    }
}

public sealed record CreateJobRequest(
    string Description,
    string Street,
    string City,
    string State,
    string PostalCode,
    DateTimeOffset SlotStart,
    DateTimeOffset SlotEnd);

public sealed record AssignTechnicianRequest(Guid TechnicianId);
