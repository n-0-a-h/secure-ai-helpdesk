using SecureAiHelpdesk.Api.Models;

namespace SecureAiHelpdesk.Api.DTOs;

public class TicketResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Category { get; set; }
    public Urgency Urgency { get; set; }
    public TicketStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}