namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public DbSet<Biblioteka> B { get; set; }
    public DbSet<Knjiga> K { get; set; }
    public DbSet<IzdavanjeKnjiga> IK { get; set; }
    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
