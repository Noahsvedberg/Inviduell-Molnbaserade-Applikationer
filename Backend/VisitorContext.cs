using Microsoft.EntityFrameworkCore;

public class VisitorContext : DbContext
{
    public VisitorContext() { } 

    public VisitorContext(DbContextOptions<VisitorContext> options) : base(options) { }

    public DbSet<Visitor> Visitors { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=tcp:noahsql.database.windows.net,1433;Initial Catalog=noahdb;User ID=noahsvedberg;Password=Laddare654;Encrypt=True;TrustServerCertificate=False;");
        }
    }
}
