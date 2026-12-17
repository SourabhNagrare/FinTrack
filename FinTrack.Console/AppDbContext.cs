using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Transaction> Transactions {get; set;}
    public DbSet<Category> Categories {get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=FinTrackDB;User Id=sa;Password=Fintrack@123;TrustServerCertificate=True;");
    }
}