namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public DbSet<Stovariste> S { get; set; }
    public DbSet<Materijal> M { get; set; }
    public DbSet<IsporucenMaterijal> IM { get; set; }
    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
