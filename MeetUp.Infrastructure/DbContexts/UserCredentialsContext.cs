using MeetUp.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeetUp.Infrastructure;

public class UserCredentialsContext : DbContext
{
    public UserCredentialsContext(DbContextOptions<UserCredentialsContext> options)
        : base(options)
    {
    }

    public DbSet<UserCredentials> UserCredentials { get; set; } = null!;
}