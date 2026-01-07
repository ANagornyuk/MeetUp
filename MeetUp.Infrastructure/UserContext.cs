using MeetUp.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeetUp.Infrastructure;

public class UserContext : DbContext
{
    public UserContext(DbContextOptions<UserContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
}