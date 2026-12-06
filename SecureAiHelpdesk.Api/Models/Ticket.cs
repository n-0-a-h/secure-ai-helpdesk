using System.Dynamic;

namespace SecureAiHelpdesk.Api.Models;

public class Ticket
{
    public int Id{get; set;}
    public string Title{get; set;} = string.Empty;
    public string Description{get; set;} = string.Empty;
    public string? Category {get; set;}
    public Urgency Urgency{get; set;} = Urgency.Medium; 
    public TicketStatus Status{get; set;} = TicketStatus.open;
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow; 
}