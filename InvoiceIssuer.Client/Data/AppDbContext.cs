using Microsoft.EntityFrameworkCore;

namespace InvoiceIssuer.Client.Data;

public class AppDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=InvoiceIssuer.db");
    }
}
