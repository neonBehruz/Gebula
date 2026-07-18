using Gebula.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gebula.Data.Context;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
}
