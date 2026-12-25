namespace WebTemplate.Models;

public class IspitContext : DbContext
{
    // DbSet kolekcije!
    public DbSet<Korisnik> K { get; set; }
    public DbSet<Aplikacija> A { get; set; }
    public DbSet<Pretplata> P { get; set; }
    public IspitContext(DbContextOptions options) : base(options)
    {
        
    }
}
