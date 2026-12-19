using Microsoft.AspNetCore.Mvc;
using SecureAiHelpdesk.Api.DTOs;
using SecureAiHelpdesk.Api.Models;
using SecureAiHelpdesk.Api.Services;

namespace SecureAiHelpdesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _service;

    public TicketsController(ITicketService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TicketResponseDto>>> GetAll(CancellationToken ct)
    {
        var tickets = await _service.GetAllAsync(ct);
        return Ok(tickets.Select(t => ToResponse(t)));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketResponseDto>> GetById(int id, CancellationToken ct)
    {
        var ticket = await _service.GetByIdAsync(id, ct);
        return ticket is null ? NotFound() : Ok(ToResponse(ticket));
    }

    [HttpPost]
    public async Task<ActionResult<TicketResponseDto>> Create(CreateTicketDto dto, CancellationToken ct)
    {
        var ticket = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description
        };

        var created = await _service.CreateAsync(ticket, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, ToResponse(created));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TicketResponseDto>> Update(int id, UpdateTicketDto dto, CancellationToken ct)
    {
        var changes = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            Status = dto.Status!.Value,
            Urgency = dto.Urgency!.Value
        };

        var updated = await _service.UpdateAsync(id, changes, ct);
        return updated is null ? NotFound() : Ok(ToResponse(updated));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _service.DeleteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }

    private static TicketResponseDto ToResponse(Ticket ticket) => new()
    {
        Id = ticket.Id,
        Title = ticket.Title,
        Description = ticket.Description,
        Category = ticket.Category,
        Urgency = ticket.Urgency,
        Status = ticket.Status,
        CreatedAt = ticket.CreatedAt
    };
}