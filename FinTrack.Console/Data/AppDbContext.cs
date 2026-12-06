using Microsoft.EntityFrameworkCore;

namespace Fintrack.Console.Data;

public class AppDbContext : DbContext
{
    // constructor which will recieve the connection string
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {   
    }

    // This represent our database table
    public DbSet<Transaction> Transactions {get; set;}
}