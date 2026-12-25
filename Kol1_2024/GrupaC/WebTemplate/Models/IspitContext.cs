namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public DbSet<Rezervoar> Rezervoar { get; set; }
    public DbSet<Riba> Riba {get; set; }
    public DbSet<RibaURezervoaru> RUR { get; set; }
    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
