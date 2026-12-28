using SecureAiHelpdesk.Api.Models;

namespace SecureAiHelpdesk.Api.Services;

/*
    Every method now knows who is asking, so the service can 
    enforce ownership
*/

public interface ITicketService
{
    Task<IEnumerable<Ticket>> GetAllAsync(int userId, bool isAdmin, CancellationToken ct = default);
    Task<Ticket?> GetByIdAsync(int id, int userId, bool isAdmin, CancellationToken ct = default);
    Task<Ticket> CreateAsync(Ticket ticket, int userId, CancellationToken ct = default);
    Task<Ticket?> UpdateAsync(int id, Ticket changes, int userId, bool isAdmin, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, int userId, bool isAdmin, CancellationToken ct = default);
}