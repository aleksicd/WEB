namespace WebTemplate.Models;

public class DistributivnoPodrucje
{
    [Key]
    public int ID { get; set; }
    [JsonIgnore]
    public List<PotrosacNaPodrucju>? Potrosaci { get; set; }
    [JsonIgnore]
    public Elektrodistribucija? Ed { get; set; }
}