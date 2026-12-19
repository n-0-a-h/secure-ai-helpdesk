using System.ComponentModel.DataAnnotations;
using SecureAiHelpdesk.Api.Models;

namespace SecureAiHelpdesk.Api.DTOs;

public class UpdateTicketDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [EnumDataType(typeof(TicketStatus))]
    public TicketStatus? Status { get; set; }

    [Required]
    [EnumDataType(typeof(Urgency))]
    public Urgency? Urgency { get; set; }
}