using Microsoft.EntityFrameworkCore;

public class GroceryDbContext : DbContext
{
    public DbSet<CategoryT> CategoryT { get; set; }
    public DbSet<UsersT> UsersT { get; set; }
    public DbSet<GroceryItemT> GroceryItemT { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseMySQL("server=localhost;database=GroceryDb;user=root;password=;");
    }
}