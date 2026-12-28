using Microsoft.EntityFrameworkCore;
using SecureAiHelpdesk.Api.Data;
using SecureAiHelpdesk.Api.Models;

namespace SecureAiHelpdesk.Api.Services;

public class EfTicketService : ITicketService
{
    private readonly AppDbContext _db;

    public EfTicketService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Ticket>> GetAllAsync(int userId, bool isAdmin, CancellationToken ct = default)
    {
        var query = _db.Tickets.AsNoTracking();
        if (!isAdmin)
            query = query.Where(t => t.CreatedByUserId == userId);

        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync(ct);
    }

    public async Task<Ticket?> GetByIdAsync(int id, int userId, bool isAdmin, CancellationToken ct = default)
    {
        var ticket = await _db.Tickets.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);
        return CanAccess(ticket, userId, isAdmin) ? ticket : null;
    }

    public async Task<Ticket> CreateAsync(Ticket ticket, int userId, CancellationToken ct = default)
    {
        ticket.CreatedByUserId = userId;
        ticket.CreatedAt = DateTime.UtcNow;
        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync(ct);
        return ticket;
    }

    public async Task<Ticket?> UpdateAsync(int id, Ticket changes, int userId, bool isAdmin, CancellationToken ct = default)
    {
        var existing = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (!CanAccess(existing, userId, isAdmin)) return null;

        existing!.Title = changes.Title;
        existing.Description = changes.Description;
        existing.Status = changes.Status;
        existing.Urgency = changes.Urgency;
        await _db.SaveChangesAsync(ct);
        return existing;
    }

    public async Task<bool> DeleteAsync(int id, int userId, bool isAdmin, CancellationToken ct = default)
    {
        var existing = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id, ct);
        if (!CanAccess(existing, userId, isAdmin)) return false;

        _db.Tickets.Remove(existing!);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static bool CanAccess(Ticket? ticket, int userId, bool isAdmin)
        => ticket is not null && (isAdmin || ticket.CreatedByUserId == userId);
}