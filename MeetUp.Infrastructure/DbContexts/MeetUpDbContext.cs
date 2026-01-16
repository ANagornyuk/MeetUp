using MeetUp.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeetUp.Infrastructure.DbContexts;

public class MeetUpDbContext : DbContext
{
    public MeetUpDbContext(DbContextOptions<MeetUpDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<UserCredentials> UserCredentials { get; set; }
    public DbSet<Product> Products { get; set; }
    
}