namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public DbSet<Elektrodistribucija> Elektrodistribucija { get; set; }
    public DbSet<DistributivnoPodrucje> DP { get; set; }
    public DbSet<Potrosac> Potrosac { get; set; }
    public DbSet<PotrosacNaPodrucju> PnP { get; set; }

    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
