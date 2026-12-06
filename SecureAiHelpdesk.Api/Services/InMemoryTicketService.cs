using SecureAiHelpdesk.Api.Models;

namespace SecureAIHelpdesk.Api.Services;

/*the real work, using a plain list for now. 
In Week 3 you replace it with the database.*/

public class InMemoryTicketService : ITicketService
{
    private readonly List<Ticket> _tickets = new();
    private int _nextId = 1;

    public IEnumerable<Ticket> GetAll() => _tickets;
    public Ticket? GetById(int id) => _tickets.FirstOrDefault(t=> t.Id == id);
    public Ticket Create(Ticket ticket)
    {
        ticket.Id = _nextId++;
        ticket.CreatedAt = DateTime.UtcNow;
        _tickets.Add(ticket);
        return ticket;
    }

    public bool Delete(int id)
    {
        var ticket = GetById(id);
        if (ticket is null) return false;
        _tickets.Remove(ticket);
        return true;
    }
}