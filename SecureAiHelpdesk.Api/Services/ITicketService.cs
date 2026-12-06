using SecureAiHelpdesk.Api.Models;

namespace SecureAiHelpdesk.Api.Services;

public interface ITicketService
{
    IEnumerable<Ticket> GetAll();
    Ticket? GetById(int id);
    Ticket Create(Ticket ticket);
    bool Delete(int id);
}