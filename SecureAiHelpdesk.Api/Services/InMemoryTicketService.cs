using SecureAiHelpdesk.Api.Models;

namespace SecureAiHelpdesk.Api.Services;

public class InMemoryTicketService : ITicketService
{
    private readonly List<Ticket> _tickets = new();
    private int _nextId = 1;

    public Task<IEnumerable<Ticket>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult<IEnumerable<Ticket>>(_tickets.ToList());

    public Task<Ticket?> GetByIdAsync(int id, CancellationToken ct = default)
        => Task.FromResult(_tickets.FirstOrDefault(t => t.Id == id));

    public Task<Ticket> CreateAsync(Ticket ticket, CancellationToken ct = default)
    {
        ticket.Id = _nextId++;
        ticket.CreatedAt = DateTime.UtcNow;
        _tickets.Add(ticket);
        return Task.FromResult(ticket);
    }

    public Task<Ticket?> UpdateAsync(int id, Ticket changes, CancellationToken ct = default)
    {
        var existing = _tickets.FirstOrDefault(t => t.Id == id);
        if (existing is null) return Task.FromResult<Ticket?>(null);

        existing.Title = changes.Title;
        existing.Description = changes.Description;
        existing.Status = changes.Status;
        existing.Urgency = changes.Urgency;
        return Task.FromResult<Ticket?>(existing);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var existing = _tickets.FirstOrDefault(t => t.Id == id);
        if (existing is null) return Task.FromResult(false);

        _tickets.Remove(existing);
        return Task.FromResult(true);
    }
}