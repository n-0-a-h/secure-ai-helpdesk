using System.Dynamic;

namespace SecureAiHelpdesk.Api.Models;

public class Ticket
{
    // Ticket properties (details of the ticket)
    public int Id{get; set;}
    public string Title{get; set;} = string.Empty;
    public string Description{get; set;} = string.Empty;
    public string? Category {get; set;}
    public Urgency Urgency{get; set;} = Urgency.Medium; 
    public TicketStatus Status{get; set;} = TicketStatus.open;
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow; 

    // User properties (who created the ticket)
    public int CreatedByUserId {get; set; } // get the owner's ID
    public User? CreatedBy {get; set; } // Let the entity framework (EF) link
                                        //a ticket to its owner
    
}