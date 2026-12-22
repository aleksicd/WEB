namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public DbSet<Bolnica> Bolnica { get; set; }
    public DbSet<Lekar> Lekar { get; set; }
    public DbSet<Zaposlenje> Zaposlenje { get; set; }
    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
