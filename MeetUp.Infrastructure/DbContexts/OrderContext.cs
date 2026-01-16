using MeetUp.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeetUp.Infrastructure;

public class OrderContext : DbContext
{
    public OrderContext(DbContextOptions<OrderContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders { get; set; } = null!;
}