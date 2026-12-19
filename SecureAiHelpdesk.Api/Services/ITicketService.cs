using SecureAiHelpdesk.Api.Models;

namespace SecureAiHelpdesk.Api.Services;

public interface ITicketService
{
    Task<IEnumerable<Ticket>> GetAllAsync(CancellationToken ct = default);
    Task<Ticket?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Ticket> CreateAsync(Ticket ticket, CancellationToken ct = default);
    Task<Ticket?> UpdateAsync(int id, Ticket changes, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}