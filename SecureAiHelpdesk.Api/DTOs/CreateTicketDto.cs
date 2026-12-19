using System.ComponentModel.DataAnnotations;
namespace SecureAiHelpdesk.Api.DTOs;

public class CreateTicketDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title {get; set; } = string.Empty;

    [Required]
    [StringLength (2000)]
    public string Description {get; set;} = string.Empty;
}