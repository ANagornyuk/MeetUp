using MeetUp.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeetUp.Infrastructure;

public class ProductContext : DbContext
{
    public ProductContext(DbContextOptions<ProductContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; } = null!;
}