namespace WebTemplate.Models;

public class Elektrodistribucija
{
    [Key]
    public int ID { get; set; }
    public required string Naziv { get; set; }
    public required string Grad { get; set; }
    public required string Email { get; set; }
    public int BrRadnika { get; set; }
    public List<DistributivnoPodrucje>? DistributivnaPodrucja { get; set; }
}