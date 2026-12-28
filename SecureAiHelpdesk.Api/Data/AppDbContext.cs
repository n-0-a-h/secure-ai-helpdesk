// Entity Framework Core is a translator between the
//  C# classes and database tables

using Microsoft.EntityFrameworkCore;
using SecureAiHelpdesk.Api.Data;
using SecureAiHelpdesk.Api.Models;

namespace SecureAiHelpdesk.Api.Data;

/* 
    DbContext is the session with the database 
    Each DbSet<T> is a table: Tickets and Users
    onModelCreating add the rules: 
        - emails are unique
        - text have max length
        - and roles are stored in words, "User" or "Admin" not 0 or 1
 
*/
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets => Set<Ticket>(); // Ticket table
    public DbSet<User> Users => Set<User>(); // The Users table

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
           e.HasIndex(u => u.Email).IsUnique();
           e.Property(u => u.Email).HasMaxLength(256); 
           e.Property(u => u.Role).HasConversion<string>(); 
        });

        modelBuilder.Entity<Ticket>(e =>
        {
            e.Property(t => t.Title).HasMaxLength(100);
            e.Property(t => t.Description).HasMaxLength(2000);
        });
    }
}