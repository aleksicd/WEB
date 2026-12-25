namespace WebTemplate.Models;

public class Riba
{
    [Key]
    public int ID { get; set; }
    public required string Vrsta { get; set; }
    public int Masa { get; set; }
    public int Starost { get; set; }
    [JsonIgnore]
    public RibaURezervoaru? RUR { get; set; }
}