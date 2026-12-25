using System.ComponentModel;
using SecureAiHelpdesk.Api.Models;
using SecureAiHelpdesk.Api.Services;
using Xunit;

namespace SecureAiHelpdesk.Tests;

public class TicketServiceTests
{
    private static Ticket NewTicket(string title = "VPN down") =>
        new() { Title = title, Description = "Cannot connect"};

    [Fact]
    public async Task CreateAsync_AssignsIdStartingAtOne()
    {
        var service = new InMemoryTicketService();
        var created = await service.CreateAsync(NewTicket());

        Assert.Equal(1, created.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenTicketDoesNotExist()
    {
        var service = new InMemoryTicketService();

        var result = await service.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEveryCreatedTicket()
    {
        var service = new InMemoryTicketService();
        await service.CreateAsync(NewTicket("First"));
        await service.CreateAsync(NewTicket("Second"));

        var all = await service.GetAllAsync();

        Assert.Equal(2, all.Count());
    }

    [Fact]
    public async Task UpdateAsync_ChangesTheTicket()
    {
        var service = new InMemoryTicketService();
        var created = await service.CreateAsync(NewTicket());
        var changes = new Ticket
        {
            Title = "VPN fixed",
            Description = "Reset the client",
            Status = TicketStatus.Resolved,
            Urgency = Urgency.High
        };

        var updated = await service.UpdateAsync(created.Id, changes);

        Assert.NotNull(updated);
        Assert.Equal("VPN fixed", updated!.Title);
        Assert.Equal(TicketStatus.Resolved, updated.Status);
    }

    [Fact]
    public async Task DeleteAsync_RemovesTheTicket_AndReturnsFalseWhenMissing()
    {
        var service = new InMemoryTicketService();
        var created = await service.CreateAsync(NewTicket());

        var deleted = await service.DeleteAsync(created.Id);
        var deletedAgain = await service.DeleteAsync(created.Id);

        Assert.True(deleted);
        Assert.False(deletedAgain);
        Assert.Null(await service.GetByIdAsync(created.Id));
    }
}