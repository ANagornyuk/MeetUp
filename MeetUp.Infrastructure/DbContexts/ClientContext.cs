using MeetUp.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeetUp.Infrastructure;

public class ClientContext : DbContext
{
    public ClientContext(DbContextOptions<ClientContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients { get; set; } = null!;
}