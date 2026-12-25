namespace WebTemplate.Models;

public class RibaURezervoaru
{
    [Key]
    public int ID { get; set; }
    public DateTime DatDodavanja { get; set; }
    public int BrJedinki { get; set; }
    [ForeignKey("RezervoarFK")]
    public Rezervoar? Rezervoar { get; set; }
    [ForeignKey("RibaFK")]
    public Riba? Riba { get; set; }
}